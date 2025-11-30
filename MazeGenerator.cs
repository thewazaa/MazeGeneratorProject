namespace MazeGeneratorProject
{
    public partial class MazeGenerator
    {

        private readonly double _onePathPercentage;
        private readonly Random _random;

        private readonly Dictionary<MazeCell, double> _visited = [];

        private int Rings => Data.Rings;
        private MazeRingWalls[] RingWalls => Data.RingWalls;

        public MazeData Data { get; private set; }

        public MazeGenerator(int seed, int rings, double passageWidth, double wallWidth, double onePathPercentage)
        {
            if (rings < 1) 
                throw new ArgumentOutOfRangeException(nameof(rings), "At least 1 ring");
            if (passageWidth <1)
                throw new ArgumentOutOfRangeException(nameof(passageWidth), "Passage width must be at least 1");
            if (wallWidth < .03f)
                throw new ArgumentOutOfRangeException(nameof(wallWidth), "Wall width must be at least 0.03");

            _random = new Random(seed);
            _onePathPercentage = Math.Clamp(onePathPercentage, 0.0, 1.0);

            Data = new(rings, passageWidth, wallWidth);

            Generate();
        }

        private void Generate()
        {
            // Remove center walls 
            for (int s = 0; s < Data.RingWalls[0].Sectors; s++)
            {
                RingWalls[0].Walls[s, 0] = false;
                RingWalls[0].Walls[s, 1] = false;
            }

            // Outer ring only needd the circular walls
            for (int s = 0; s < RingWalls[Rings].Sectors; s++)
            {
                RingWalls[Rings].Walls[s, 0] = false;
                RingWalls[Rings].Walls[s, 1] = true;
            }

            int startRing = Rings;
            int startSector = _random.Next(RingWalls[startRing].Sectors);

            RingWalls[startRing].Walls[startSector, 1] = false;

            GenerateFromCell(new MazeCell(startRing, startSector));
        }
        
        private void GenerateFromCell(MazeCell current)
        {
            bool visited = _visited.TryGetValue(current, out double value);
            _visited[current] = visited ? value + _onePathPercentage : _onePathPercentage;
            if (visited)
                return;

            if (current.Ring == 0)
                return;

            List<MazeCell> neighbors = GetShuffledNeighbors(current);

            foreach (MazeCell next in neighbors)
            {
                bool visitedNext = _visited.ContainsKey(next);
                if (!visitedNext || _random.NextDouble() > _visited[next])
                {
                    BreakWall(current, next);
                    GenerateFromCell(next);
                }
            }
        }

        private List<MazeCell> GetShuffledNeighbors(MazeCell cell)
        {
            List<MazeCell> neighbors = [];
            int r = cell.Ring;
            int s = cell.Sector;

            // Radial neighbours (these would be 2 or 0)
            if (r < Rings)
            {
                neighbors.Add(new MazeCell(r, (s + 1) % RingWalls[r].Sectors));
                neighbors.Add(new MazeCell(r, (s - 1 + RingWalls[r].Sectors) % RingWalls[r].Sectors));
            }

            // Interior neighbour (it would be 1 or 0)
            if (r > 0)
            {
                int s2 = s;
                if (RingWalls[r - 1].Sectors < RingWalls[r].Sectors)
                    s2 = s / 2;
                if (r - 1 == 0)
                    s2 = 0;
                neighbors.Add(new MazeCell(r - 1, s2));
            }

            // Exterior neighbour (it would be 2 or 1 or 0)
            if (r < Rings - 1)
            {
                int s2 = s;
                if (RingWalls[r + 1].Sectors > RingWalls[r].Sectors)
                {
                    s2 = s * 2;
                    neighbors.Add(new MazeCell(r + 1, s2 + 1));
                }
                neighbors.Add(new MazeCell(r + 1, s2));
            }

            Shuffle(neighbors);
            return neighbors;
        }

        private void BreakWall(MazeCell c1, MazeCell c2)
        {
            if (c1.Ring == c2.Ring)
            {
                int biggerS = Math.Max(c1.Sector, c2.Sector);

                if (Math.Abs(c1.Sector - c2.Sector) > 1)
                    RingWalls[c1.Ring].Walls[0, 0] = false;
                else
                    RingWalls[c1.Ring].Walls[biggerS, 0] = false;
            }
            else if (c2.Ring < c1.Ring)
                RingWalls[c1.Ring].Walls[c1.Sector, 1] = false;
            else
                RingWalls[c2.Ring].Walls[c2.Sector, 1] = false;
        }

        #region Utils
        private void Shuffle(List<MazeCell> list)
        {
            ArgumentNullException.ThrowIfNull(list);
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                (list[n], list[k]) = (list[k], list[n]);
            }
        }
        #endregion
    }
}
