namespace AgiSharp;

public sealed class GraphicsMemory
{
    public readonly GraphicsScreen PictureScreen = new GraphicsScreen(15); // Default white
    public readonly GraphicsScreen PriorityScreen = new GraphicsScreen(4); // Default red

    public void Reset()
    {
        PictureScreen.Clear();
        PriorityScreen.Clear();
    }
}
