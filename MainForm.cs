using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HeadScanWinForms
{
    /// <summary>
    /// A head scan in one Pe3do and three Pesgo charts. CT, MRI and tissue photos of the same head share one position.
    ///
    /// Scrollbars            move the slices
    /// Click or drag         in a slice moves the other two
    /// Mouse wheel           over a slice steps through it, over the head zooms
    /// Drag                  on the head rotates it
    /// </summary>
    public partial class MainForm : Form
    {
        // CT values where skin and bone begin in this scan.
        const float SkinLevel = -300, BoneLevel = 300;

        // The vertebrae and the lower jaw are separate bones. Smaller pieces are left out.
        const int SmallestBone = 2000;

        // Cell size of the flat slices in mm, the same as one photo pixel.
        const float CellSize = 0.6f;

        static readonly Color AxialColor = Color.FromArgb(0x40, 0xE0, 0x70);
        static readonly Color CoronalColor = Color.FromArgb(0x50, 0xB0, 0xFF);
        static readonly Color SagittalColor = Color.FromArgb(0xFF, 0xC0, 0x40);

        Volume ct;
        SurfaceMesh skin, skull;
        SliceColors colors;
        SolidView solid;
        SliceView axial, coronal, sagittal;
        bool ready;

        public MainForm()
        {
            InitializeComponent();
        }

        void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadScans();
            }
            catch (Exception error) when (error is IOException or InvalidDataException)
            {
                MessageBox.Show(error.Message, Text);
                Close();
                return;
            }
            SetUpCharts();
            paletteBox.SelectedIndex = 0;
            ready = true;
            ResetButton_Click(null, null);
        }

        void LoadScans()
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "data");
            Volume scan = Volume.Load(Path.Combine(folder, "head-ct.raw"), 198, 246, 233, VoxelFormat.UInt8, scale: 8, offset: -500);
            Volume mri = Volume.Load(Path.Combine(folder, "head-mri.raw"), 198, 246, 233, VoxelFormat.UInt8);
            PhotoStack photos = PhotoStack.Load(Path.Combine(folder, "head-photos.zip"), CellSize);

            Volume bone = null;
            Parallel.Invoke(() => ct = scan.Isolate(SkinLevel), () => bone = scan.Isolate(BoneLevel, SmallestBone));
            skin = SurfaceMesh.Build(ct, SkinLevel, Color.FromArgb(222, 184, 150));
            skull = SurfaceMesh.Build(bone, BoneLevel, Color.FromArgb(232, 224, 200));
            colors = new SliceColors(ct, mri, photos, SkinLevel);
        }

        void SetUpCharts()
        {
            float width = (ct.Width - 1) * ct.SpacingX, depth = (ct.Height - 1) * ct.SpacingY, height = (ct.Depth - 1) * ct.SpacingZ;
            axial = new SliceView(axialChart, "Axial, seen from below", width, depth, CellSize, true, SagittalColor, CoronalColor);
            coronal = new SliceView(coronalChart, "Coronal, seen from the front", width, height, CellSize, false, SagittalColor, AxialColor);
            sagittal = new SliceView(sagittalChart, "Sagittal, seen from the left", depth, height, CellSize, false, CoronalColor, AxialColor);

            axial.Picked += (x, y) => { MoveTo(sagittalBar, x / ct.SpacingX); MoveTo(coronalBar, y / ct.SpacingY); };
            coronal.Picked += (x, z) => { MoveTo(sagittalBar, x / ct.SpacingX); MoveTo(axialBar, z / ct.SpacingZ); };
            sagittal.Picked += (y, z) => { MoveTo(coronalBar, y / ct.SpacingY); MoveTo(axialBar, z / ct.SpacingZ); };

            solid = new SolidView(headChart, ct);
            solid.SetMesh(skin);

            SetSliceCount(axialBar, ct.Depth);
            SetSliceCount(coronalBar, ct.Height);
            SetSliceCount(sagittalBar, ct.Width);
        }

        // The highest value a user can scroll to is Maximum - LargeChange + 1.
        static void SetSliceCount(HScrollBar bar, int count) => bar.Maximum = count - 1 + bar.LargeChange - 1;

        static void MoveTo(HScrollBar bar, double slice) =>
            bar.Value = Math.Clamp((int)Math.Round(slice), 0, bar.Maximum - bar.LargeChange + 1);

        void DrawAll()
        {
            if (!ready) return;
            DrawAxial();
            DrawCoronal();
            DrawSagittal();
            MarkPositions();
        }

        // The axial slice also cuts the head.
        void DrawAxial()
        {
            int slice = axialBar.Value;
            float z = slice * ct.SpacingZ;
            axial.SetColors((x, y) => colors.At(x, y, z));

            solid.Slice.Clear();
            SliceMesh.Build(ct, SkinLevel, slice, (x, y) => colors.At(x * ct.SpacingX, y * ct.SpacingY, z), solid.Slice);
            solid.Cut(slice);
        }

        void DrawCoronal()
        {
            float y = coronalBar.Value * ct.SpacingY;
            coronal.SetColors((x, z) => colors.At(x, y, z));
        }

        void DrawSagittal()
        {
            float x = sagittalBar.Value * ct.SpacingX;
            sagittal.SetColors((y, z) => colors.At(x, y, z));
        }

        void MarkPositions()
        {
            float x = sagittalBar.Value * ct.SpacingX, y = coronalBar.Value * ct.SpacingY, z = axialBar.Value * ct.SpacingZ;
            axial.SetLines(x, y);
            coronal.SetLines(x, z);
            sagittal.SetLines(y, z);
            solid.SetFrames(sagittalBar.Value, coronalBar.Value, axialBar.Value, SagittalColor, CoronalColor, AxialColor);

            axialText.Text = $"{z:0} mm";
            coronalText.Text = $"{y:0} mm";
            sagittalText.Text = $"{x:0} mm";

            axial.Redraw();
            coronal.Redraw();
            sagittal.Redraw();
            solid.Redraw();
        }

        void AxialBar_ValueChanged(object sender, EventArgs e)
        {
            if (!ready) return;
            DrawAxial();
            MarkPositions();
        }

        void SideBar_ValueChanged(object sender, EventArgs e)
        {
            if (!ready) return;
            if (sender == coronalBar) DrawCoronal(); else DrawSagittal();
            MarkPositions();
        }

        void Slice_MouseWheel(object sender, MouseEventArgs e)
        {
            HScrollBar bar = sender == axialChart ? axialBar : sender == coronalChart ? coronalBar : sagittalBar;
            MoveTo(bar, bar.Value + Math.Sign(e.Delta));
        }

        void Surface_CheckedChanged(object sender, EventArgs e)
        {
            // Both buttons of a pair raise the event. The one that was switched on counts.
            if (!ready || !((RadioButton)sender).Checked) return;
            solid.SetMesh(skullButton.Checked ? skull : skin);
            solid.Cut(axialBar.Value);
            solid.Redraw();
        }

        void Source_CheckedChanged(object sender, EventArgs e)
        {
            if (!ready || !((RadioButton)sender).Checked) return;
            SelectSource();
            DrawAll();
        }

        void SelectSource()
        {
            colors.SetSource(ctButton.Checked ? SliceSource.Ct : mriButton.Checked ? SliceSource.Mri : SliceSource.Photo);
            paletteBox.Enabled = levelSlider.Enabled = widthSlider.Enabled = colors.Source != SliceSource.Photo;
            valueNote.Text = colors.Source == SliceSource.Photo
                ? "The photos show the real tissue colors. Palette, level and width are for CT and MRI."
                : "Level is the value in the middle of the palette. A smaller width gives more contrast.";

            bool wasReady = ready;
            ready = false;
            bool isMri = colors.Source == SliceSource.Mri;
            levelSlider.SetRange(isMri ? 0 : -500, isMri ? 255 : 1500);
            widthSlider.SetRange(isMri ? 10 : 50, isMri ? 510 : 2000);
            levelSlider.Value = (int)colors.Level;
            widthSlider.Value = (int)colors.Window;
            ready = wasReady;
        }

        void PaletteBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!ready) return;
            colors.SetPalette((Palette)paletteBox.SelectedIndex);
            DrawAll();
        }

        void Window_ValueChanged(object sender, EventArgs e)
        {
            if (!ready) return;
            colors.Level = levelSlider.Value;
            colors.Window = widthSlider.Value;
            DrawAll();
        }

        void ResetButton_Click(object sender, EventArgs e)
        {
            ready = false;
            MoveTo(axialBar, ct.Depth * 0.64);
            MoveTo(coronalBar, ct.Height / 2);
            MoveTo(sagittalBar, ct.Width / 2);
            SelectSource();
            solid.ResetCamera();
            ready = true;

            axial.FitToChart();
            coronal.FitToChart();
            sagittal.FitToChart();
            DrawAll();
        }

        void HelpButton_Click(object sender, EventArgs e)
        {
            string help = """
                3D CT - MRI Medical Image Viewer

                One head as CT, MRI and tissue photos, cut open in 3D. The 3D head and the slices always show the same position.

                Slices
                1. Scrollbars move the axial, coronal and sagittal slice. The axial slice cuts the head.
                2. Click or drag in a slice moves the other two.
                3. Mouse Wheel over a slice steps through it.

                3D Head
                1. Left button and drag to rotate.
                2. Shift + Left button drag to translate.
                3. Mouse Wheel zooms in and out.

                Palette, Window level and Window width work with CT and MRI. They are disabled for the tissue photos, which have their own colors.
                Window level is the scan value in the middle of the palette.
                Window width is the range of values the palette covers. A smaller width gives more contrast.

                Grey parts in the photo slices, such as the ears, are CT. The photos do not reach there.

                This demo reads raw CT and MRI values, not DICOM files. To view DICOM medical data, read the files with a DICOM library and pass the values to the Volume class.

                Reset view returns to the first position and view.

                Scans courtesy of the U.S. National Library of Medicine. Not for diagnostic use.
                """;
            MessageBox.Show(this, help, "3D CT - MRI Medical Image Viewer Help");
        }
    }
}
