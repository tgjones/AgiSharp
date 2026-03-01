using AgiSharp.Logic;
using AgiSharp.Picture;

namespace AgiSharp.Tests;

[SingleThreaded]
public class Tests
{
    private const string RootGameDirectoryPath = @"C:\Program Files (x86)\GOG Galaxy\Games\Kings Quest 3";

    [Test]
    public void CanParseDirectoryFiles()
    {
        static void DoTest(DirectoryEntry[] entries)
        {
            Assert.That(entries.Length, Is.GreaterThan(0));

            foreach (var entry in entries)
            {
                if (entry.IsInvalid)
                {
                    continue;
                }

                using var volFileReader = entry.CreateReader();

                var resourceHeader = new ResourceFileHeader(volFileReader);

                Assert.Greater(resourceHeader.Length, 0);
            }
        }

        var directory = new Directory(RootGameDirectoryPath);

        DoTest(directory.LogicEntries);
        DoTest(directory.PictureEntries);
        DoTest(directory.SoundEntries);
        DoTest(directory.ViewEntries);
    }

    [Test]
    public void CanParseLogicResources()
    {
        var wordTokens = new WordTokensFile(RootGameDirectoryPath);
        var objects = new ObjectsFile(RootGameDirectoryPath);

        var directory = new Directory(RootGameDirectoryPath);

        foreach (var entry in directory.LogicEntries)
        {
            if (entry.IsInvalid)
            {
                continue;
            }

            using var volFileReader = entry.CreateReader();

            var logicResource = new LogicResource(volFileReader);

            var disassembly = logicResource.Disassemble(wordTokens, objects);

            Assert.Greater(disassembly.Length, 0);
        }
    }

    [Test]
    public void CanParsePictureResources()
    {
        var directory = new Directory(RootGameDirectoryPath);

        foreach (var entry in directory.PictureEntries)
        {
            if (entry.IsInvalid)
            {
                continue;
            }

            using var volFileReader = entry.CreateReader();

            var pictureResource = new PictureResource(volFileReader);

            var graphics = new GraphicsMemory();

            pictureResource.Draw(graphics);
        }
    }

    [Test]
    public void CanParseWordTokens()
    {
        var wordTokens = new WordTokensFile(RootGameDirectoryPath);

        Assert.Greater(wordTokens.Words.Count, 0);
    }

    [Test]
    public void CanParseObjectsFile()
    {
        var objects = new ObjectsFile(RootGameDirectoryPath);

        Assert.Greater(objects.MaxAnimatedObjects, 0);
    }
}
