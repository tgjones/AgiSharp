using System;
using System.Runtime.InteropServices;
using AgiSharp.View;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ReactiveUI;

namespace AgiSharp.DataViewer.ViewModels;

public sealed class ViewResourceViewModel : ResourceViewModel
{
    private readonly DirectoryEntry _entry;
    private ViewResource? _viewResource;
    private WriteableBitmap? _bitmap;
    private byte _loop;
    private byte _cel;

    public override string Name => _entry.Name;

    public Bitmap Bitmap
    {
        get
        {
            EnsureViewLoaded();
            return _bitmap!;
        }
    }

    public byte Loop
    {
        get => _loop;
        set
        {
            this.RaiseAndSetIfChanged(ref _loop, value);
            Cel = 0;
            this.RaisePropertyChanged(nameof(CelMax));
            RefreshBitmap();
        }
    }

    public byte LoopMax
    {
        get
        {
            EnsureViewLoaded();
            return (byte)(_viewResource!.LoopCount - 1);
        }
    }

    public byte Cel
    {
        get => _cel;
        set
        {
            this.RaiseAndSetIfChanged(ref _cel, value);
            RefreshBitmap();
        }
    }

    public byte CelMax
    {
        get
        {
            EnsureViewLoaded();
            return (byte)(_viewResource!.GetCelCount(_loop) - 1);
        }
    }

    public ViewResourceViewModel(in DirectoryEntry entry)
    {
        _entry = entry;
    }

    private void EnsureViewLoaded()
    {
        if (_viewResource != null)
        {
            return;
        }

        using var reader = _entry.CreateReader();

        _viewResource = new ViewResource(reader);

        RefreshBitmap();
    }

    private void RefreshBitmap()
    {
        var (celWidth, celHeight) = _viewResource!.GetCelDimensions(_loop, _cel);

        var celData = new byte[celWidth * celHeight];

        _viewResource.Draw(_loop, _cel, celData);

        _bitmap = new WriteableBitmap(
            new PixelSize(320, 200),
            new Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Opaque);

        using var fb = _bitmap.Lock();

        var data = new int[fb.Size.Width * fb.Size.Height];

        for (int y = 0; y < celHeight; y++)
        {
            for (int x = 0; x < celWidth; x++)
            {
                var colorIndex = celData[(y * celWidth) + x];

                var color = Colors.Palette[colorIndex];

                data[(y * fb.Size.Width) + x] = (int)color.ToUint32();
            }
        }

        Marshal.Copy(data, 0, fb.Address, fb.Size.Width * fb.Size.Height);

        this.RaisePropertyChanged(nameof(Bitmap));
    }
}