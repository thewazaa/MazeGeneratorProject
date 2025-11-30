using System.Numerics;

namespace MazeGeneratorProject
{
    /// <summary>
    /// Data structure that defines the maze
    /// </summary>
    /// <param name="Rings">Number of rings</param>
    /// <param name="PassageWidth">Width of the passage, in meters</param>
    /// <param name="WallWidth">Wall width</param>
    /// <param name="RingWalls">Definition of the walls based on each ring</param>
    public record MazeData(int Rings, double PassageWidth, double WallWidth, MazeRingWalls[] RingWalls)
    {
        public MazeData(int rings, double passageWidth, double wallWidth) : this(rings, passageWidth, wallWidth, new MazeRingWalls[rings + 1])
        {
            for (int r = 0; r <= Rings; r++)
            {
                int sectors = CalculateSectorsForRing(r);
                RingWalls[r] = new(sectors);
            }
        }

        private int CalculateSectorsForRing(int ringIndex)
        {
            if (ringIndex == 0)
                return 1;

            double perimeter = 2 * MathF.PI * (ringIndex + 1) * PassageWidth;
            int total = (int)Math.Floor(perimeter / (PassageWidth + WallWidth));

            return ClosestPowerOfTwo(total);
        }

        private static int ClosestPowerOfTwo(int n) => 1 << (31 - BitOperations.LeadingZeroCount((uint)n));
    }
}