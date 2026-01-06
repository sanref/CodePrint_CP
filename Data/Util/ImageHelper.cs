using System;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Volartec.Framework.Common.Util
{
    public class ImageHelper
    {
        private const int H = 0;
        private const int V = 1;

        /// <summary>
        /// Combine the images horizontally
        /// </summary>
        /// <param name="images"></param>
        /// <returns></returns>
        public static Image CombineH(params Image[] images)
        {
            return Combine(H, images);
        }

        public static Image CombineV(params Image[] images)
        {
            return Combine(V, images);
        }

        public static Image ImageFromStream(Stream stream)
        {
            return Image.FromStream(stream);
        }

        public static Stream StreamFromImage(Image image, ImageFormat format)
        {
            Stream stream = new MemoryStream();
            image.Save(stream,format);
            return stream;
        }

        public static Image ImageFromControlScreenShot(Control control)
        {
            return ImageFromControlScreenShot(control, new Rectangle(0, 0, control.Width, control.Height));
            
        }
        public static Image ImageFromControlScreenShot(Control control, Rectangle rec)
        {
            Graphics g = control.CreateGraphics();            
            //new bitmap object to save the image        
            Bitmap bmp = new Bitmap(control.Width, control.Height);
            //Drawing control to the bitmap        
            control.DrawToBitmap(bmp, new Rectangle(0, 0, control.Width, control.Height));
            Bitmap bmp2 = bmp.Clone(rec, bmp.PixelFormat);
            bmp.Dispose();
            return bmp2;
        }

        private static Image Combine(int direction, Image[] images)
        {
            int width = 0;
            int height = 0;

            foreach (Image img in images)
            {
                if (direction == H)
                {
                    height = Math.Max(height, img.Height);
                    width += img.Width;
                }
                else
                {
                    height += img.Height;
                    width = Math.Max(width, img.Width);
                }
            }

            Bitmap finalImage = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(finalImage))
            {
                g.Clear(Color.Transparent);

                int offsetX = 0;
                int offsetY = 0;

                foreach (Image img in images)
                {
                    g.DrawImage(img, new Rectangle(offsetX, offsetY, img.Width, img.Height));
                    offsetX += (direction == H) ? img.Width : 0;
                    offsetY += (direction == V) ? img.Height : 0;
                }
            }

            return finalImage;


        }

        

    }
}
