namespace MazeGeneratorProject
{
    public class MazeRenderer
    {
        private readonly MazeData _data;
        private readonly Color _backgroundColor;
        private readonly Color _wallColor;

        private readonly double _totalDiameter;
        private readonly double _scaleFactor;

        public MazeRenderer(MazeData data, Color backgroundColor, Color wallColor, int imageSizePixels)
        {
            _data = data;
            _backgroundColor = backgroundColor;
            _wallColor = wallColor;
            _totalDiameter = (_data.Rings + 1) * (_data.PassageWidth + _data.WallWidth) * 2;
            _scaleFactor = imageSizePixels / _totalDiameter;
        }

        #region Draw
        public void RenderAndSave(string outputPath)
        {
            int size = (int)Math.Ceiling(_totalDiameter * _scaleFactor);

            using Bitmap bmp = new(size, size);
            using Graphics g = Graphics.FromImage(bmp);

            g.Clear(_backgroundColor);

            Pen wallPen = new(_wallColor, (float)(_data.WallWidth * _scaleFactor))
            {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };

            DrawWalls(g, wallPen);

            bmp.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
        }

        private void DrawWalls(Graphics g, Pen wallPen)
        {
            int size = g.VisibleClipBounds.Width > g.VisibleClipBounds.Height ? (int)g.VisibleClipBounds.Height : (int)g.VisibleClipBounds.Width;

            for (int r = 1; r <= _data.Rings; r++) // Center ring doesn't need to be drawn
            {
                int sectors = _data.RingWalls[r].Sectors;
                double angleStep = 2 * Math.PI / sectors;

                double outerRadius = (r + 1) * _data.PassageWidth + (r + 1) * _data.WallWidth;
                double innerRadius = r * _data.PassageWidth + r * _data.WallWidth;
                double passageRadians = CalculateAngleInRadians(_data.PassageWidth + _data.WallWidth, innerRadius);

                for (int s = 0; s < sectors; s++)
                {
                    DrawWallRadial(g, wallPen, size, r, outerRadius, innerRadius, s, angleStep);
                    DrawWallCircular(g, wallPen, size, r, innerRadius, s, angleStep, passageRadians);
                }
            }
        }

        private void DrawWallCircular(Graphics g, Pen wallPen, int size, int r, double innerRadius, int s, double angleStep, double passageRadians)
        {
            if (innerRadius == 0)
                return;

            double theta1 = s * angleStep;
            double theta2 = (s + 1) * angleStep;

            float rectSize = (float)(innerRadius * _scaleFactor * 2);

            float rectX = (size - rectSize) / 2f;
            float rectY = (size - rectSize) / 2f;

            if (!_data.RingWalls[r].Walls[s, 1]) // We will draw a correct passage
            {
                double theta1a = (s + .5f) * angleStep - passageRadians / 2;
                double theta2a = (s + .5f) * angleStep + passageRadians / 2;

                DrawWallCircularAuxiliar(g, wallPen, theta1, theta1a, rectSize, rectX, rectY);
                DrawWallCircularAuxiliar(g, wallPen, theta2a, theta2, rectSize, rectX, rectY);
            }
            else
                DrawWallCircularAuxiliar(g, wallPen, theta1, theta2, rectSize, rectX, rectY);
        }

        private static void DrawWallCircularAuxiliar(Graphics g, Pen wallPen, double theta1, double theta1a, float rectSize, float rectX, float rectY)
        {
            float startAngleDegrees = (float)(theta1 * 180 / Math.PI);
            float sweepAngleDegrees = (float)((theta1a - theta1) * 180 / Math.PI);

            g.DrawArc(wallPen, rectX, rectY, rectSize, rectSize, startAngleDegrees, sweepAngleDegrees);
        }

        private void DrawWallRadial(Graphics g, Pen wallPen, int size, int r, double outerRadius, double innerRadius, int s, double angleStep)
        {
            if (!_data.RingWalls[r].Walls[s, 0])
                return;

            double theta = s * angleStep;

            PointF pInner = PolarToCartesian(innerRadius, theta, size);
            PointF pOuter = PolarToCartesian(outerRadius, theta, size);
            g.DrawLine(wallPen, pInner, pOuter);
        }
        #endregion

        #region Auxiliar Methods
        private PointF PolarToCartesian(double r, double theta, int size)
        {
            float x = (float)(r * Math.Cos(theta) * _scaleFactor);
            float y = (float)(r * Math.Sin(theta) * _scaleFactor);

            float centerX = size / 2f;
            float centerY = size / 2f;

            return new PointF(centerX + x, centerY + y);
        }

        private static double CalculateAngleInRadians(double arcLength, double radius)
        {
            if (radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Radius needs to be positive");

            return arcLength / radius;
        }
        #endregion

    }
}