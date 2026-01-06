using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace Volartec.Framework.Data.Common
{
    [Serializable]
    public class Blob
    {
        #region Atributos

        private string _data;

        #endregion

        #region Constructores

        public Blob()
        {
        }

        public Blob(string data)
        {
            _data = data;
        }

        #endregion

        #region Propiedades

        public string Data
        {
            get { return _data; }
            set { _data = value; }
        }

        #endregion

        #region Public Functions

        public void LoadFromFile(string path)
        {
            using (FileStream file = File.Open(path, FileMode.Open))
            {
                //TODO: Controlar tamaño de archivo. Si es mayor a dos gigas lanzar una excepcion
                Byte[] fileContents = new byte[file.Length];
                file.Read(fileContents, 0, (int) file.Length);
                _data = Convert.ToBase64String(fileContents);
            }

        }

        public string SaveToTempFile(string fileName)
        {
            string path = Path.GetTempPath() + fileName;
            using (FileStream file = File.Open(path,FileMode.Create))
            {
                Byte[] fileContents = Convert.FromBase64String(_data);
                file.Write(fileContents,0,fileContents.Length);
            }
            return path;
        }

        public Image ToImage()
        {
            MemoryStream msPic;

            // Signature bytes of an OLE container header.
            const byte OLEbyte0 = 21;
            const byte OLEbyte1 = 28;

            // Number of bytes in an OLE container header.
            const int OLEheaderLength = 78;

            // Move binary picture data into the byte array
            byte[] abytPic = Convert.FromBase64String(_data);

            // Test for an OLE container header
            if ((abytPic[0] == OLEbyte0) && (abytPic[1] == OLEbyte1))
            {
                // Use a second array to strip off the header.
                // Make it big enough to hold the bytes after the header.
                byte[] abytStripped = new byte[abytPic.Length - OLEheaderLength];

                // Strip off the header by copying the bytes after the header.
                System.Buffer.BlockCopy(abytPic, OLEheaderLength, abytStripped, 0, abytPic.Length - OLEheaderLength);

                // Load the new byte array into a MemoryStream.
                msPic = new MemoryStream(abytStripped);
            }
            else
            {
                // Load the original byte array into a MemoryStream
                msPic = new MemoryStream(abytPic);
            }

            // Set the picture box image, using the stream.
            return Image.FromStream(msPic,true, false);
        }

        public static Blob FromImage(Image img)
        {
            Blob result = null;

            if (img != null)
            {
                result = new Blob();

                MemoryStream ms = new MemoryStream();
                img.Save(ms, ImageFormat.Gif);
                result.Data = Convert.ToBase64String(ms.ToArray());
            }

            return result;
        }

        #endregion   

    }
}
