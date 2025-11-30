namespace MazeGeneratorProject
{
    /// <summary>
    /// Definition of it is there a wall in each sector of the ring
    /// </summary>
    /// <param name="Sectors">Number of sectors of the ring</param>
    /// <param name="Walls"> 
    /// Index 0 : Radial walls
    /// Index 1 : Circular walls 
    /// </param>
    public record MazeRingWalls(int Sectors, bool[,] Walls)
    {
        public MazeRingWalls(int sectors, bool value = true) : this(sectors, new bool[sectors, 2])
        {
            for (int s = 0; s < sectors; s++)
            {
                Walls[s, 0] = value;
                Walls[s, 1] = value;
            }
        }
    }
}
