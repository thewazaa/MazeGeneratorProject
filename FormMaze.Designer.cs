namespace MazeGeneratorProject
{
    partial class FormMaze
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            grpConfig2D = new GroupBox();
            btn2DPreview = new Button();
            pnl2DColorWall = new Panel();
            btn2DColorWall = new Button();
            lbl2DColorWall = new Label();
            pnl2DColorBackground = new Panel();
            btn2DColorBackground = new Button();
            lbl2DColorBackground = new Label();
            grpConfigGeneral = new GroupBox();
            pnlOnePath = new Panel();
            nudOnePath = new NumericUpDown();
            lblOnePathUnit = new Label();
            lblOnePath = new Label();
            pnlWallWidth = new Panel();
            nudWallWidth = new NumericUpDown();
            lblWallWidthUnit = new Label();
            lblWallWidth = new Label();
            pnlPassageWidth = new Panel();
            nudPassageWidth = new NumericUpDown();
            lblPassageWidthUnit = new Label();
            lblPassageWidth = new Label();
            pnlRings = new Panel();
            nudRings = new NumericUpDown();
            lblRings = new Label();
            pnlConfigGeneralSeparator1 = new Panel();
            pnlSeed = new Panel();
            nudSeed = new NumericUpDown();
            lblSeed = new Label();
            colorDialog = new ColorDialog();
            bgwMazeGenerator = new System.ComponentModel.BackgroundWorker();
            panel1 = new Panel();
            pbx2DPreview = new PictureBox();
            pnlLeft.SuspendLayout();
            grpConfig2D.SuspendLayout();
            pnl2DColorWall.SuspendLayout();
            pnl2DColorBackground.SuspendLayout();
            grpConfigGeneral.SuspendLayout();
            pnlOnePath.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudOnePath).BeginInit();
            pnlWallWidth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWallWidth).BeginInit();
            pnlPassageWidth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPassageWidth).BeginInit();
            pnlRings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRings).BeginInit();
            pnlSeed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSeed).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbx2DPreview).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.AutoScroll = true;
            pnlLeft.Controls.Add(grpConfig2D);
            pnlLeft.Controls.Add(grpConfigGeneral);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(276, 562);
            pnlLeft.TabIndex = 0;
            // 
            // grpConfig2D
            // 
            grpConfig2D.AutoSize = true;
            grpConfig2D.Controls.Add(btn2DPreview);
            grpConfig2D.Controls.Add(pnl2DColorWall);
            grpConfig2D.Controls.Add(pnl2DColorBackground);
            grpConfig2D.Dock = DockStyle.Top;
            grpConfig2D.Location = new Point(0, 175);
            grpConfig2D.Margin = new Padding(3, 4, 3, 4);
            grpConfig2D.Name = "grpConfig2D";
            grpConfig2D.Padding = new Padding(3, 4, 3, 4);
            grpConfig2D.Size = new Size(276, 129);
            grpConfig2D.TabIndex = 1;
            grpConfig2D.TabStop = false;
            grpConfig2D.Text = "2D";
            // 
            // btn2DPreview
            // 
            btn2DPreview.Dock = DockStyle.Top;
            btn2DPreview.Location = new Point(3, 96);
            btn2DPreview.Margin = new Padding(3, 4, 3, 4);
            btn2DPreview.Name = "btn2DPreview";
            btn2DPreview.Size = new Size(270, 29);
            btn2DPreview.TabIndex = 5;
            btn2DPreview.Text = "Preview";
            btn2DPreview.UseVisualStyleBackColor = true;
            btn2DPreview.Click += Btn2DPreview_Click;
            // 
            // pnl2DColorWall
            // 
            pnl2DColorWall.Controls.Add(btn2DColorWall);
            pnl2DColorWall.Controls.Add(lbl2DColorWall);
            pnl2DColorWall.Dock = DockStyle.Top;
            pnl2DColorWall.Location = new Point(3, 60);
            pnl2DColorWall.Margin = new Padding(3, 4, 3, 4);
            pnl2DColorWall.Name = "pnl2DColorWall";
            pnl2DColorWall.Size = new Size(270, 36);
            pnl2DColorWall.TabIndex = 3;
            // 
            // btn2DColorWall
            // 
            btn2DColorWall.BackColor = Color.Black;
            btn2DColorWall.Dock = DockStyle.Fill;
            btn2DColorWall.Location = new Point(120, 0);
            btn2DColorWall.Margin = new Padding(3, 4, 3, 4);
            btn2DColorWall.Name = "btn2DColorWall";
            btn2DColorWall.Size = new Size(150, 36);
            btn2DColorWall.TabIndex = 2;
            btn2DColorWall.UseVisualStyleBackColor = false;
            btn2DColorWall.Click += Btn2DColorWall_Click;
            // 
            // lbl2DColorWall
            // 
            lbl2DColorWall.Dock = DockStyle.Left;
            lbl2DColorWall.Location = new Point(0, 0);
            lbl2DColorWall.Name = "lbl2DColorWall";
            lbl2DColorWall.Size = new Size(120, 36);
            lbl2DColorWall.TabIndex = 1;
            lbl2DColorWall.Text = "Walls";
            lbl2DColorWall.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnl2DColorBackground
            // 
            pnl2DColorBackground.Controls.Add(btn2DColorBackground);
            pnl2DColorBackground.Controls.Add(lbl2DColorBackground);
            pnl2DColorBackground.Dock = DockStyle.Top;
            pnl2DColorBackground.Location = new Point(3, 24);
            pnl2DColorBackground.Margin = new Padding(3, 4, 3, 4);
            pnl2DColorBackground.Name = "pnl2DColorBackground";
            pnl2DColorBackground.Size = new Size(270, 36);
            pnl2DColorBackground.TabIndex = 2;
            // 
            // btn2DColorBackground
            // 
            btn2DColorBackground.BackColor = Color.White;
            btn2DColorBackground.Dock = DockStyle.Fill;
            btn2DColorBackground.Location = new Point(120, 0);
            btn2DColorBackground.Margin = new Padding(3, 4, 3, 4);
            btn2DColorBackground.Name = "btn2DColorBackground";
            btn2DColorBackground.Size = new Size(150, 36);
            btn2DColorBackground.TabIndex = 2;
            btn2DColorBackground.UseVisualStyleBackColor = false;
            btn2DColorBackground.Click += Btn2DColorBackground_Click;
            // 
            // lbl2DColorBackground
            // 
            lbl2DColorBackground.Dock = DockStyle.Left;
            lbl2DColorBackground.Location = new Point(0, 0);
            lbl2DColorBackground.Name = "lbl2DColorBackground";
            lbl2DColorBackground.Size = new Size(120, 36);
            lbl2DColorBackground.TabIndex = 1;
            lbl2DColorBackground.Text = "Background";
            lbl2DColorBackground.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpConfigGeneral
            // 
            grpConfigGeneral.AutoSize = true;
            grpConfigGeneral.Controls.Add(pnlOnePath);
            grpConfigGeneral.Controls.Add(pnlWallWidth);
            grpConfigGeneral.Controls.Add(pnlPassageWidth);
            grpConfigGeneral.Controls.Add(pnlRings);
            grpConfigGeneral.Controls.Add(pnlConfigGeneralSeparator1);
            grpConfigGeneral.Controls.Add(pnlSeed);
            grpConfigGeneral.Dock = DockStyle.Top;
            grpConfigGeneral.Location = new Point(0, 0);
            grpConfigGeneral.Margin = new Padding(3, 4, 3, 4);
            grpConfigGeneral.Name = "grpConfigGeneral";
            grpConfigGeneral.Padding = new Padding(3, 4, 3, 4);
            grpConfigGeneral.Size = new Size(276, 175);
            grpConfigGeneral.TabIndex = 0;
            grpConfigGeneral.TabStop = false;
            grpConfigGeneral.Text = "General";
            // 
            // pnlOnePath
            // 
            pnlOnePath.Controls.Add(nudOnePath);
            pnlOnePath.Controls.Add(lblOnePathUnit);
            pnlOnePath.Controls.Add(lblOnePath);
            pnlOnePath.Dock = DockStyle.Top;
            pnlOnePath.Location = new Point(3, 144);
            pnlOnePath.Margin = new Padding(3, 4, 3, 4);
            pnlOnePath.Name = "pnlOnePath";
            pnlOnePath.Size = new Size(270, 27);
            pnlOnePath.TabIndex = 4;
            // 
            // nudOnePath
            // 
            nudOnePath.DecimalPlaces = 2;
            nudOnePath.Dock = DockStyle.Fill;
            nudOnePath.Location = new Point(120, 0);
            nudOnePath.Margin = new Padding(3, 4, 3, 4);
            nudOnePath.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudOnePath.Name = "nudOnePath";
            nudOnePath.Size = new Size(129, 27);
            nudOnePath.TabIndex = 0;
            nudOnePath.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblOnePathUnit
            // 
            lblOnePathUnit.Dock = DockStyle.Right;
            lblOnePathUnit.Location = new Point(249, 0);
            lblOnePathUnit.Name = "lblOnePathUnit";
            lblOnePathUnit.Size = new Size(21, 27);
            lblOnePathUnit.TabIndex = 2;
            lblOnePathUnit.Text = "%";
            lblOnePathUnit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOnePath
            // 
            lblOnePath.Dock = DockStyle.Left;
            lblOnePath.Location = new Point(0, 0);
            lblOnePath.Name = "lblOnePath";
            lblOnePath.Size = new Size(120, 27);
            lblOnePath.TabIndex = 1;
            lblOnePath.Text = "One path?";
            lblOnePath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlWallWidth
            // 
            pnlWallWidth.Controls.Add(nudWallWidth);
            pnlWallWidth.Controls.Add(lblWallWidthUnit);
            pnlWallWidth.Controls.Add(lblWallWidth);
            pnlWallWidth.Dock = DockStyle.Top;
            pnlWallWidth.Location = new Point(3, 117);
            pnlWallWidth.Margin = new Padding(3, 4, 3, 4);
            pnlWallWidth.Name = "pnlWallWidth";
            pnlWallWidth.Size = new Size(270, 27);
            pnlWallWidth.TabIndex = 3;
            // 
            // nudWallWidth
            // 
            nudWallWidth.DecimalPlaces = 2;
            nudWallWidth.Dock = DockStyle.Fill;
            nudWallWidth.Location = new Point(120, 0);
            nudWallWidth.Margin = new Padding(3, 4, 3, 4);
            nudWallWidth.Minimum = new decimal(new int[] { 3, 0, 0, 65536 });
            nudWallWidth.Name = "nudWallWidth";
            nudWallWidth.Size = new Size(128, 27);
            nudWallWidth.TabIndex = 0;
            nudWallWidth.Value = new decimal(new int[] { 3, 0, 0, 65536 });
            // 
            // lblWallWidthUnit
            // 
            lblWallWidthUnit.Dock = DockStyle.Right;
            lblWallWidthUnit.Location = new Point(248, 0);
            lblWallWidthUnit.Name = "lblWallWidthUnit";
            lblWallWidthUnit.Size = new Size(22, 27);
            lblWallWidthUnit.TabIndex = 2;
            lblWallWidthUnit.Text = "m";
            lblWallWidthUnit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblWallWidth
            // 
            lblWallWidth.Dock = DockStyle.Left;
            lblWallWidth.Location = new Point(0, 0);
            lblWallWidth.Name = "lblWallWidth";
            lblWallWidth.Size = new Size(120, 27);
            lblWallWidth.TabIndex = 1;
            lblWallWidth.Text = "Wall Width";
            lblWallWidth.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPassageWidth
            // 
            pnlPassageWidth.Controls.Add(nudPassageWidth);
            pnlPassageWidth.Controls.Add(lblPassageWidthUnit);
            pnlPassageWidth.Controls.Add(lblPassageWidth);
            pnlPassageWidth.Dock = DockStyle.Top;
            pnlPassageWidth.Location = new Point(3, 90);
            pnlPassageWidth.Margin = new Padding(3, 4, 3, 4);
            pnlPassageWidth.Name = "pnlPassageWidth";
            pnlPassageWidth.Size = new Size(270, 27);
            pnlPassageWidth.TabIndex = 2;
            // 
            // nudPassageWidth
            // 
            nudPassageWidth.DecimalPlaces = 2;
            nudPassageWidth.Dock = DockStyle.Fill;
            nudPassageWidth.Location = new Point(120, 0);
            nudPassageWidth.Margin = new Padding(3, 4, 3, 4);
            nudPassageWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPassageWidth.Name = "nudPassageWidth";
            nudPassageWidth.Size = new Size(128, 27);
            nudPassageWidth.TabIndex = 0;
            nudPassageWidth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPassageWidthUnit
            // 
            lblPassageWidthUnit.Dock = DockStyle.Right;
            lblPassageWidthUnit.Location = new Point(248, 0);
            lblPassageWidthUnit.Name = "lblPassageWidthUnit";
            lblPassageWidthUnit.Size = new Size(22, 27);
            lblPassageWidthUnit.TabIndex = 2;
            lblPassageWidthUnit.Text = "m";
            lblPassageWidthUnit.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPassageWidth
            // 
            lblPassageWidth.Dock = DockStyle.Left;
            lblPassageWidth.Location = new Point(0, 0);
            lblPassageWidth.Name = "lblPassageWidth";
            lblPassageWidth.Size = new Size(120, 27);
            lblPassageWidth.TabIndex = 1;
            lblPassageWidth.Text = "Passage Width";
            lblPassageWidth.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRings
            // 
            pnlRings.Controls.Add(nudRings);
            pnlRings.Controls.Add(lblRings);
            pnlRings.Dock = DockStyle.Top;
            pnlRings.Location = new Point(3, 63);
            pnlRings.Margin = new Padding(3, 4, 3, 4);
            pnlRings.Name = "pnlRings";
            pnlRings.Size = new Size(270, 27);
            pnlRings.TabIndex = 1;
            // 
            // nudRings
            // 
            nudRings.Dock = DockStyle.Fill;
            nudRings.Location = new Point(120, 0);
            nudRings.Margin = new Padding(3, 4, 3, 4);
            nudRings.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRings.Name = "nudRings";
            nudRings.Size = new Size(150, 27);
            nudRings.TabIndex = 0;
            nudRings.UseWaitCursor = true;
            nudRings.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblRings
            // 
            lblRings.Dock = DockStyle.Left;
            lblRings.Location = new Point(0, 0);
            lblRings.Name = "lblRings";
            lblRings.Size = new Size(120, 27);
            lblRings.TabIndex = 1;
            lblRings.Text = "Rings";
            lblRings.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlConfigGeneralSeparator1
            // 
            pnlConfigGeneralSeparator1.Dock = DockStyle.Top;
            pnlConfigGeneralSeparator1.Location = new Point(3, 51);
            pnlConfigGeneralSeparator1.Margin = new Padding(3, 4, 3, 4);
            pnlConfigGeneralSeparator1.Name = "pnlConfigGeneralSeparator1";
            pnlConfigGeneralSeparator1.Size = new Size(270, 12);
            pnlConfigGeneralSeparator1.TabIndex = 6;
            // 
            // pnlSeed
            // 
            pnlSeed.Controls.Add(nudSeed);
            pnlSeed.Controls.Add(lblSeed);
            pnlSeed.Dock = DockStyle.Top;
            pnlSeed.Location = new Point(3, 24);
            pnlSeed.Margin = new Padding(3, 4, 3, 4);
            pnlSeed.Name = "pnlSeed";
            pnlSeed.Size = new Size(270, 27);
            pnlSeed.TabIndex = 5;
            // 
            // nudSeed
            // 
            nudSeed.Dock = DockStyle.Fill;
            nudSeed.Location = new Point(120, 0);
            nudSeed.Margin = new Padding(3, 4, 3, 4);
            nudSeed.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudSeed.Minimum = new decimal(new int[] { int.MinValue, 0, 0, int.MinValue });
            nudSeed.Name = "nudSeed";
            nudSeed.Size = new Size(150, 27);
            nudSeed.TabIndex = 0;
            nudSeed.UseWaitCursor = true;
            nudSeed.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSeed
            // 
            lblSeed.Dock = DockStyle.Left;
            lblSeed.Location = new Point(0, 0);
            lblSeed.MinimumSize = new Size(0, 27);
            lblSeed.Name = "lblSeed";
            lblSeed.Size = new Size(120, 27);
            lblSeed.TabIndex = 1;
            lblSeed.Text = "Seed";
            lblSeed.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Controls.Add(pbx2DPreview);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(276, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(524, 562);
            panel1.TabIndex = 2;
            // 
            // pbx2DPreview
            // 
            pbx2DPreview.Location = new Point(8, 8);
            pbx2DPreview.Margin = new Padding(3, 4, 3, 4);
            pbx2DPreview.Name = "pbx2DPreview";
            pbx2DPreview.Size = new Size(524, 562);
            pbx2DPreview.SizeMode = PictureBoxSizeMode.AutoSize;
            pbx2DPreview.TabIndex = 2;
            pbx2DPreview.TabStop = false;
            // 
            // FormMaze
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 562);
            Controls.Add(panel1);
            Controls.Add(pnlLeft);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormMaze";
            Text = "Maze Generator";
            WindowState = FormWindowState.Maximized;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            grpConfig2D.ResumeLayout(false);
            pnl2DColorWall.ResumeLayout(false);
            pnl2DColorBackground.ResumeLayout(false);
            grpConfigGeneral.ResumeLayout(false);
            pnlOnePath.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudOnePath).EndInit();
            pnlWallWidth.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudWallWidth).EndInit();
            pnlPassageWidth.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudPassageWidth).EndInit();
            pnlRings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudRings).EndInit();
            pnlSeed.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudSeed).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbx2DPreview).EndInit();
            ResumeLayout(false);
            //this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox grpConfigGeneral;
        private System.Windows.Forms.GroupBox grpConfig2D;
        private System.Windows.Forms.NumericUpDown nudRings;
        private System.Windows.Forms.Panel pnlRings;
        private System.Windows.Forms.Label lblRings;
        private System.Windows.Forms.Panel pnlPassageWidth;
        private System.Windows.Forms.Label lblPassageWidth;
        private System.Windows.Forms.NumericUpDown nudPassageWidth;
        private System.Windows.Forms.Label lblPassageWidthUnit;
        private System.Windows.Forms.Panel pnlOnePath;
        private System.Windows.Forms.Label lblOnePathUnit;
        private System.Windows.Forms.Label lblOnePath;
        private System.Windows.Forms.NumericUpDown nudOnePath;
        private System.Windows.Forms.Panel pnlWallWidth;
        private System.Windows.Forms.Label lblWallWidthUnit;
        private System.Windows.Forms.Label lblWallWidth;
        private System.Windows.Forms.NumericUpDown nudWallWidth;
        private System.Windows.Forms.Panel pnl2DColorBackground;
        private System.Windows.Forms.Label lbl2DColorBackground;
        private System.Windows.Forms.ColorDialog colorDialog;
        private System.Windows.Forms.Button btn2DColorBackground;
        private System.Windows.Forms.Panel pnl2DColorWall;
        private System.Windows.Forms.Button btn2DColorWall;
        private System.Windows.Forms.Label lbl2DColorWall;
        private System.Windows.Forms.Panel pnlSeed;
        private System.Windows.Forms.Label lblSeed;
        private System.Windows.Forms.NumericUpDown nudSeed;
        private System.Windows.Forms.Panel pnlConfigGeneralSeparator1;
        private System.Windows.Forms.Button btn2DPreview;
        private System.ComponentModel.BackgroundWorker bgwMazeGenerator;
        private Panel panel1;
        private PictureBox pbx2DPreview;
    }
}
