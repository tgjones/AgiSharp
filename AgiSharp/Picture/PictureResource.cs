namespace AgiSharp.Picture;

public sealed class PictureResource
{
    private readonly ResourceFileHeader _header;
    private readonly byte[] _data;
    private readonly Queue<(byte, byte)> _fillQueue;

    public PictureResource(BinaryReader reader)
    {
        _header = new ResourceFileHeader(reader);

        _data = reader.ReadBytes(_header.Length);

        _fillQueue = new Queue<(byte, byte)>();
    }

    private struct PictureDrawer
    {
        private readonly byte[] _data;
        private readonly Queue<(byte, byte)> _fillQueue;
        private readonly GraphicsMemory _graphics;

        private byte _pictureColor;
        private byte _priorityColor;

        private bool _enablePictureDraw;
        private bool _enablePriorityDraw;

        private int _dataIndex;

        public PictureDrawer(byte[] data, Queue<(byte, byte)> fillQueue, GraphicsMemory graphics)
        {
            _data = data;
            _fillQueue = fillQueue;
            _graphics = graphics;
            _pictureColor = _priorityColor = 0;

            _graphics.Reset();
        }

        public void Draw()
        {
            _fillQueue.Clear();

            byte opcode;
            while ((opcode = _data[_dataIndex++]) != 0xFF)
            {
                switch (opcode)
                {
                    case 0xF0: // Change picture color and enable picture draw
                        _pictureColor = _data[_dataIndex++];
                        _enablePictureDraw = true;
                        break;

                    case 0xF1: // Disable picture draw
                        _enablePictureDraw = false;
                        break;

                    case 0xF2: // Change priority color and enable priority draw
                        _priorityColor = _data[_dataIndex++];
                        _enablePriorityDraw = true;
                        break;

                    case 0xF3: // Disable priority draw
                        _enablePriorityDraw = false;
                        break;

                    case 0xF4: // Draw a Y corner
                        DrawCorner(true);
                        break;

                    case 0xF5: // Draw an X corner
                        DrawCorner(false);
                        break;

                    case 0xF6: // Absolute line
                        DrawAbsoluteLine();
                        break;

                    case 0xF7: // Relative line
                        DrawRelativeLine();
                        break;

                    case 0xF8: // Fill
                        Fill();
                        break;

                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        private void DrawCorner(bool nextCoordinateIsY)
        {
            var x0 = _data[_dataIndex++];
            var y0 = _data[_dataIndex++];

            while (_data[_dataIndex] < 0xF0)
            {
                var coordinate = _data[_dataIndex++];

                if (nextCoordinateIsY)
                {
                    var yMin = Math.Min(y0, coordinate);
                    var yMax = Math.Max(y0, coordinate);

                    // Draw vertical line from (x0, yMin) to (x0, yMax)
                    for (var y = yMin; y <= yMax; y++)
                    {
                        SetPixel(x0, y);
                    }

                    y0 = coordinate;
                }
                else
                {
                    var xMin = Math.Min(x0, coordinate);
                    var xMax = Math.Max(x0, coordinate);

                    // Draw horizontal line from (xMin, y0) to (xMax, y0)
                    for (var x = xMin; x <= xMax; x++)
                    {
                        SetPixel(x, y0);
                    }

                    x0 = coordinate;
                }

                nextCoordinateIsY = !nextCoordinateIsY;
            }
        }

        private void DrawAbsoluteLine()
        {
            var x0 = _data[_dataIndex++];
            var y0 = _data[_dataIndex++];

            while (_data[_dataIndex] < 0xF0)
            {
                var x1 = _data[_dataIndex++];
                var y1 = _data[_dataIndex++];

                DrawLine(x0, y0, x1, y1);

                x0 = x1;
                y0 = y1;
            }
        }

        private void DrawRelativeLine()
        {
            var x0 = _data[_dataIndex++];
            var y0 = _data[_dataIndex++];

            while (_data[_dataIndex] < 0xF0)
            {
                var arg = _data[_dataIndex++];

                var signX = (arg >> 7) == 0 ? 1 : -1;
                var dispX = (arg >> 4) & 0b111;
                var signY = ((arg >> 3) & 0b1) == 0 ? 1 : -1;
                var dispY = arg & 0b111;

                var x1 = (byte)(x0 + (signX * dispX));
                var y1 = (byte)(y0 + (signY * dispY));

                DrawLine(x0, y0, x1, y1);

                x0 = x1;
                y0 = y1;
            }
        }

        private void Fill()
        {
            while (_data[_dataIndex] < 0xF0)
            {
                var x = _data[_dataIndex++];
                var y = _data[_dataIndex++];

                if (!_enablePictureDraw && !_enablePriorityDraw)
                {
                    continue;
                }

                if (_pictureColor == 15)
                {
                    continue;
                }

                _fillQueue.Enqueue((x, y));

                while (_fillQueue.Count > 0)
                {
                    var (currentX, currentY) = _fillQueue.Dequeue();

                    if (!CanFill(currentX, currentY))
                    {
                        continue;
                    }

                    SetPixel(currentX, currentY);

                    if (currentX != 0)
                    {
                        _fillQueue.Enqueue(((byte)(currentX - 1), currentY));
                    }

                    if (currentY != 0)
                    {
                        _fillQueue.Enqueue((currentX, (byte)(currentY - 1)));
                    }

                    if (currentX != 159)
                    {
                        _fillQueue.Enqueue(((byte)(currentX + 1), currentY));
                    }

                    if (currentY != 167)
                    {
                        _fillQueue.Enqueue((currentX, (byte)(currentY + 1)));
                    }
                }
            }
        }

        private bool CanFill(byte x, byte y)
        {
            if (_enablePriorityDraw && !_enablePictureDraw)
            {
                return _graphics.PriorityScreen[x, y] == 4;
            }

            return _graphics.PictureScreen[x, y] == 15;
        }

        // Based on line drawing code from http://www.agidev.com/articles/agispec/agispecs-7.html
        private void DrawLine(
            byte x0, byte y0, 
            byte x1, byte y1)
        {
            var height = y1 - y0;
            var width = x1 - x0;

            if (Math.Abs(width) > Math.Abs(height))
            {
                // Stepping in x
                var y = (float)y0;
                var addX = width == 0 ? 0 : ((float)width / Math.Abs(width));
                var addY = width == 0 ? width : (float)height / Math.Abs(width);
                for (var x = (float)x0; x != x1; x += addX)
                {
                    SetPixel(Round(x, addX), Round(y, addY));
                    y += addY;
                }
            }
            else
            {
                // Stepping in y
                var x = (float)x0;
                var addX = height == 0 ? height : (float)width / Math.Abs(height);
                var addY = height == 0 ? 0 : ((float)height / Math.Abs(height));
                for (var y = (float)y0; y != y1; y += addY)
                {
                    SetPixel(Round(x, addX), Round(y, addY));
                    x += addX;
                }
            }
            SetPixel(x1, y1);
        }

        private static byte Round(float number, float direction)
        {
            if (direction < 0)
                return (number - MathF.Floor(number) <= 0.501)
                    ? (byte)MathF.Floor(number) 
                    : (byte)MathF.Ceiling(number);

            return (number - MathF.Floor(number) < 0.499)
                ? (byte)MathF.Floor(number) 
                : (byte)MathF.Ceiling(number);
        }

        private void SetPixel(byte x, byte y)
        {
            if (_enablePictureDraw)
            {
                _graphics.PictureScreen[x, y] = _pictureColor;
            }

            if (_enablePriorityDraw)
            {
                _graphics.PriorityScreen[x, y] = _priorityColor;
            }
        }
    }

    public void Draw(GraphicsMemory graphics)
    {
        var drawer = new PictureDrawer(_data, _fillQueue, graphics);
        drawer.Draw();
    }
}
