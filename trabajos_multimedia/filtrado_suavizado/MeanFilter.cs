using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace filtrado_suavizado
{
    public static class MeanFilter
    {
        /// <summary>
        /// Aplica filtro de promedio 3×3 sin usar código unsafe.
        /// </summary>
        public static Bitmap Apply(Bitmap source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (source.PixelFormat != PixelFormat.Format24bppRgb)
                throw new ArgumentException("La imagen debe estar en formato 24bppRgb.");

            int width = source.Width;
            int height = source.Height;

            Bitmap result = new Bitmap(width, height, PixelFormat.Format24bppRgb);

            BitmapData srcData = source.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb);

            BitmapData dstData = result.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb);

            int stride = srcData.Stride;
            int bytesPerPixel = 3;
            int byteCount = Math.Abs(stride) * height;

            byte[] srcBuffer = new byte[byteCount];
            byte[] dstBuffer = new byte[byteCount];

            // Copiamos los píxeles de la imagen a los arrays
            Marshal.Copy(srcData.Scan0, srcBuffer, 0, byteCount);
            Marshal.Copy(dstData.Scan0, dstBuffer, 0, byteCount);

            // Procesamos el área central (evitando bordes de 1 píxel)
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    int sumB = 0, sumG = 0, sumR = 0;

                    // Ventana 3×3
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            int pos = ((y + ky) * stride) + ((x + kx) * bytesPerPixel);
                            sumB += srcBuffer[pos];
                            sumG += srcBuffer[pos + 1];
                            sumR += srcBuffer[pos + 2];
                        }
                    }

                    int targetPos = (y * stride) + (x * bytesPerPixel);
                    dstBuffer[targetPos] = (byte)(sumB / 9);
                    dstBuffer[targetPos + 1] = (byte)(sumG / 9);
                    dstBuffer[targetPos + 2] = (byte)(sumR / 9);
                }
            }

            // Copiamos los bordes exactamente iguales a la original
            for (int y = 0; y < height; y++)
            {
                // Borde izquierdo
                int left = y * stride;
                dstBuffer[left] = srcBuffer[left];
                dstBuffer[left + 1] = srcBuffer[left + 1];
                dstBuffer[left + 2] = srcBuffer[left + 2];

                // Borde derecho
                int right = (y * stride) + ((width - 1) * bytesPerPixel);
                dstBuffer[right] = srcBuffer[right];
                dstBuffer[right + 1] = srcBuffer[right + 1];
                dstBuffer[right + 2] = srcBuffer[right + 2];
            }

            for (int x = 0; x < width; x++)
            {
                // Borde superior
                int top = x * bytesPerPixel;
                dstBuffer[top] = srcBuffer[top];
                dstBuffer[top + 1] = srcBuffer[top + 1];
                dstBuffer[top + 2] = srcBuffer[top + 2];

                // Borde inferior
                int bottom = ((height - 1) * stride) + (x * bytesPerPixel);
                dstBuffer[bottom] = srcBuffer[bottom];
                dstBuffer[bottom + 1] = srcBuffer[bottom + 1];
                dstBuffer[bottom + 2] = srcBuffer[bottom + 2];
            }

            // Devolvemos los píxeles procesados al bitmap resultado
            Marshal.Copy(dstBuffer, 0, dstData.Scan0, byteCount);

            source.UnlockBits(srcData);
            result.UnlockBits(dstData);

            return result;
        }
    }
}