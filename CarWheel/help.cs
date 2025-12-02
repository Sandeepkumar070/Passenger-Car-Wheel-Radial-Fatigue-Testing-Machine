using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;

namespace CarWheel
{
    public partial class help : Form
    {
        public help()
        {
            InitializeComponent();
        }

        private void help_Load(object sender, EventArgs e)
        {
            string url = "https://www.pitechautomation.com/";
            GenerateQRCode(url);

        }
        private void GenerateQRCode(string text)
        {
            // Create a QR code generator
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                // Generate the QR code data
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);

                // Create a QR code object
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    // Create a bitmap image of the QR code
                    Bitmap qrCodeImage = qrCode.GetGraphic(20);

                    // Set the Image property of the PictureBox to display the QR code
                    pictureBox7.Image = qrCodeImage;
                }
            }
        }




    }
}
