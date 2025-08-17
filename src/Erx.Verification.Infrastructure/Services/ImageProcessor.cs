using Erx.Verification.Application.Interfaces;
using SkiaSharp;
using System;
using System.Drawing;
using System.IO;

namespace Erx.Verification.Infrastructure.Services
{
    internal class ImageProcessor : IImageProcessor
    {
        public byte[] CensorImage(Stream stream, Point topLeft, float width, float height)
        {
            using var bitmap = FixImageOrientation(stream);
            using var surface = SKSurface.Create(new SKImageInfo(bitmap.Width, bitmap.Height));
            using var canvas = surface.Canvas;

            canvas.DrawBitmap(bitmap, 0, 0);

            using var paint = new SKPaint();
            paint.Color = new SKColor(0, 0, 0);
            paint.Style = SKPaintStyle.Fill;
            canvas.DrawRect(new SKRect
            {
                Location = new SKPoint(topLeft.X, topLeft.Y),
                Size = new SKSize(width, height)
            }, paint);

            using var image = surface.Snapshot();
            using var data = image.Encode();

            return data.ToArray();
        }

        private static SKBitmap FixImageOrientation(Stream stream)
        {
            try { stream.Position = 0; } catch (NotSupportedException) { }
            using var inputStream = new SKManagedStream(stream);
            using var codec = SKCodec.Create(inputStream);
            using var original = SKBitmap.Decode(codec);
            var useWidth = original.Width;
            var useHeight = original.Height;
            Action<SKCanvas> transform = canvas => { };
            switch (codec.EncodedOrigin)
            {
                case SKEncodedOrigin.TopLeft:
                    break;
                case SKEncodedOrigin.TopRight:
                    // flip along the x-axis
                    transform = canvas => canvas.Scale(-1, 1, useWidth / 2f, useHeight / 2f);
                    break;
                case SKEncodedOrigin.BottomRight:
                    transform = canvas => canvas.RotateDegrees(180, useWidth / 2f, useHeight / 2f);
                    break;
                case SKEncodedOrigin.BottomLeft:
                    // flip along the y-axis
                    transform = canvas => canvas.Scale(1, -1, useWidth / 2f, useHeight / 2f);
                    break;
                case SKEncodedOrigin.LeftTop:
                    useWidth = original.Height;
                    useHeight = original.Width;
                    transform = canvas =>
                    {
                        // Rotate 90
                        canvas.RotateDegrees(90, useWidth / 2f, useHeight / 2f);
                        canvas.Scale(useHeight * 1.0f / useWidth, -useWidth * 1f / useHeight, useWidth / 2f, useHeight / 2f);
                    };
                    break;
                case SKEncodedOrigin.RightTop:
                    useWidth = original.Height;
                    useHeight = original.Width;
                    transform = canvas =>
                    {
                        // Rotate 90
                        canvas.RotateDegrees(90, useWidth / 2f, useHeight / 2f);
                        canvas.Scale(useHeight * 1.0f / useWidth, useWidth * 1f / useHeight, useWidth / 2f, useHeight / 2f);
                    };
                    break;
                case SKEncodedOrigin.RightBottom:
                    useWidth = original.Height;
                    useHeight = original.Width;
                    transform = canvas =>
                    {
                        // Rotate 90
                        canvas.RotateDegrees(90, useWidth / 2f, useHeight / 2f);
                        canvas.Scale(-useHeight * 1.0f / useWidth, useWidth * 1f / useHeight, useWidth / 2f, useHeight / 2f);
                    };
                    break;
                case SKEncodedOrigin.LeftBottom:
                    useWidth = original.Height;
                    useHeight = original.Width;
                    transform = canvas =>
                    {
                        // Rotate 90
                        canvas.RotateDegrees(90, useWidth / 2f, useHeight / 2f);
                        canvas.Scale(-useHeight * 1.0f / useWidth, -useWidth * 1f / useHeight, useWidth / 2f, useHeight / 2f);
                    };
                    break;
                default:
                    break;
            }
            var info = new SKImageInfo(useWidth, useHeight);
            using var surface = SKSurface.Create(info);
            using var paint = new SKPaint();
            // high quality with anti-aliasing
            paint.IsAntialias = true;
            paint.FilterQuality = SKFilterQuality.Medium;

            // rotate according to origin
            transform.Invoke(surface.Canvas);

            // draw the bitmap to fill the surface
            surface.Canvas.DrawBitmap(original, info.Rect, paint);
            surface.Canvas.Flush();

            using var image = surface.Snapshot();
            return SKBitmap.FromImage(image);
        }
    }
}
