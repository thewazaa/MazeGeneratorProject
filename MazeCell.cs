namespace MazeGeneratorProject
{
    public record MazeCell(int Ring, int Sector) : IComparable<MazeCell>
    {
        public int CompareTo(MazeCell? other)
        {
            if (other == null)
                return 1;

            int ringComparison = Ring.CompareTo(other.Ring);

            if (ringComparison != 0)
                return ringComparison;

            return Sector.CompareTo(other.Sector);
        }
    }
}
