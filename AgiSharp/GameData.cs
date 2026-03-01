namespace AgiSharp;

public sealed class GameData
{
    public readonly Directory Directory;
    public readonly WordTokensFile WordTokens;
    public readonly ObjectsFile Objects;

    public GameData(string rootDirectory)
    {
        Directory = new Directory(rootDirectory);
        WordTokens = new WordTokensFile(rootDirectory);
        Objects = new ObjectsFile(rootDirectory);
    }
}