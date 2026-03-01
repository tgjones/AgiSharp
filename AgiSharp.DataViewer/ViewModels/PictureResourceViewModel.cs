using System.Runtime.InteropServices;
using System.Text;
using AgiSharp.Picture;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace AgiSharp.DataViewer.ViewModels;

public sealed class PictureResourceViewModel : ResourceViewModel
{
    private readonly DirectoryEntry _entry;
    private WriteableBitmap? _pictureBitmap;
    private WriteableBitmap? _priorityBitmap;

    public override string Name => _entry.Name;

    public Bitmap VisualBitmap
    {
        get
        {
            EnsureBitmaps();
            return _pictureBitmap!;
        }
    }

    public Bitmap PriorityBitmap
    {
        get
        {
            EnsureBitmaps();
            return _priorityBitmap!;
        }
    }

    public PictureResourceViewModel(in DirectoryEntry entry)
    {
        _entry = entry;
    }

    private void EnsureBitmaps()
    {
        if (_pictureBitmap != null)
        {
            return;
        }

        using var reader = _entry.CreateReader();

        var pictureResource = new PictureResource(reader);

        var graphics = new GraphicsMemory();

        pictureResource.Draw(graphics);

        _pictureBitmap = CreateBitmap(graphics.PictureScreen);
        _priorityBitmap = CreateBitmap(graphics.PriorityScreen);
    }

    private static WriteableBitmap CreateBitmap(GraphicsScreen screen)
    {
        var bitmap = new WriteableBitmap(
            new PixelSize(GraphicsScreen.Width, GraphicsScreen.Height),
            new Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Opaque);

        using var fb = bitmap.Lock();

        var data = new int[fb.Size.Width * fb.Size.Height];

        for (int y = 0; y < fb.Size.Height; y++)
        {
            for (int x = 0; x < fb.Size.Width; x++)
            {
                var colorIndex = screen.Pixels[(y * GraphicsScreen.Width) + x];

                var color = Colors.Palette[colorIndex];

                data[(y * fb.Size.Width) + x] = (int)color.ToUint32();
            }
        }

        Marshal.Copy(data, 0, fb.Address, fb.Size.Width * fb.Size.Height);

        return bitmap;
    }
}