using System.Text;

namespace AgiSharp;

public sealed class WordTokensFile
{
    public readonly Dictionary<int, List<string>> Words;

    public WordTokensFile(string gameDirectory)
    {
        Words = new Dictionary<int, List<string>>();

        using var stream = File.OpenRead(Path.Combine(gameDirectory, "WORDS.TOK"));
        using var reader = new BinaryReader(stream);

        var letterIndices = new ushort[26];
        for (var i = 0; i < letterIndices.Length; i++)
        {
            letterIndices[i] = ReadUInt16BigEndian(reader);
        }

        var previousWord = "";
        while (reader.BaseStream.Position < reader.BaseStream.Length - 1)
        {
            var numberOfCharactersFromPreviousWord = reader.ReadByte();

            var sb = new StringBuilder();

            if (numberOfCharactersFromPreviousWord > 0)
            {
                sb.Append(previousWord.Substring(0, numberOfCharactersFromPreviousWord));
            }

            var end = false;
            while (!end)
            {
                var c = reader.ReadByte();

                if (c >= 0x80)
                {
                    c -= 0x80;
                    end = true;
                }

                sb.Append((char)(c ^ 0x7F));
            }

            var s = sb.ToString();

            var wordNumber = ReadUInt16BigEndian(reader);

            if (!Words.TryGetValue(wordNumber, out var words))
            {
                Words.Add(wordNumber, words = new List<string>());
            }

            words.Add(s);

            previousWord = s;
        }
    }

    private static ushort ReadUInt16BigEndian(BinaryReader reader)
    {
        var hi = reader.ReadByte();
        var lo = reader.ReadByte();
        return (ushort)((hi << 8) | lo);
    }
}
