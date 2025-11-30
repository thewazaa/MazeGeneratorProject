namespace MazeGeneratorProject
{
    public record MazeParameters(int Seed, int Rings, double PassageWidth, double WallWidth, double OnePathPercentage, 
        Color BackgroundColor, Color WallColor);
}
