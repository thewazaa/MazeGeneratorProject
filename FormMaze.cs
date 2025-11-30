using System.ComponentModel;

namespace MazeGeneratorProject
{
    public partial class FormMaze : Form
    {
        private const int IMAGE_SIZE_PIXELS = 1200; 
        private const string TEMP_IMAGE_PATH = "temp_file.png";

        public FormMaze()
        {
            InitializeComponent();

            bgwMazeGenerator.DoWork += BgwLabyrinthGenerator_DoWork;
            bgwMazeGenerator.RunWorkerCompleted += BgwLabyrinthGenerator_RunWorkerCompleted;
        }

        #region UI Event Handlers
        private void Btn2DPreview_Click(object sender, EventArgs e)
        {
            if (bgwMazeGenerator.IsBusy)
                return;

            ToggleFormState(true);

            MazeParameters parameters = new(
                (int)nudSeed.Value,
                (int)nudRings.Value,
                (double)nudPassageWidth.Value,
                (double)nudWallWidth.Value,
                (double)nudOnePath.Value / 100.0,
                btn2DColorBackground.BackColor,
                btn2DColorWall.BackColor
            );

            bgwMazeGenerator.RunWorkerAsync(parameters);
        }

        private void Btn2DColorBackground_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() != DialogResult.OK)
                return;
            Color color = colorDialog.Color;
            btn2DColorBackground.BackColor = color;
        }

        private void Btn2DColorWall_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() != DialogResult.OK)
                return;
            Color color = colorDialog.Color;
            btn2DColorWall.BackColor = color;
        }
        #endregion

        #region Auxiliary Methods
        private void ToggleFormState(bool isProcessing)
        {
            Text = "Maze Generator" + (isProcessing ? ": Working..." : "");

            btn2DPreview.Enabled = !isProcessing;
        }
        #endregion

        #region Background Worker Handlers
        private void BgwLabyrinthGenerator_DoWork(object? sender, DoWorkEventArgs e)
        {
            if (e.Argument == null)
                return;

            try
            {
                MazeParameters p = (MazeParameters)e.Argument;

                MazeGenerator generator = new(p.Seed, p.Rings, p.PassageWidth, p.WallWidth, p.OnePathPercentage);
                MazeRenderer renderer = new(generator.Data, p.BackgroundColor, p.WallColor, IMAGE_SIZE_PIXELS);

                pbx2DPreview.Image?.Dispose(); // Avoid problems if the previous image is still loaded
                renderer.RenderAndSave(TEMP_IMAGE_PATH);

                e.Result = TEMP_IMAGE_PATH;
            }
            catch (Exception ex)
            {
                e.Result = ex;
            }
        }

        private void BgwLabyrinthGenerator_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                ToggleFormState(false);

                if (e.Error != null)
                    throw new Exception($"Something went wrong: {e.Error.Message}");
                else if (e.Result is Exception ex)
                    throw new Exception($"Something went wrong: {ex.Message}");
                else if (e.Result is not string imagePath)
                    throw new Exception("Unexpected result from background worker.");

                pbx2DPreview.Image?.Dispose();
                pbx2DPreview.Image = Image.FromFile(TEMP_IMAGE_PATH);                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
