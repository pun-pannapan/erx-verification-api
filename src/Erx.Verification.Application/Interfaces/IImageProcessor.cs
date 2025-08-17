using System.Drawing;
using System.IO;

namespace Erx.Verification.Application.Interfaces
{
    public interface IImageProcessor
    {
        public byte[] CensorImage(Stream stream, Point topLeft, float width, float height);
    }
}
