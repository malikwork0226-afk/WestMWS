using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using QRCoder;

namespace WestMWS.Helpers
{
    /// <summary>
    /// مساعد توليد رموز QR
    /// </summary>
    public class QRCodeHelper
    {
        /// <summary>
        /// توليد QR Code كـ Base64 String
        /// </summary>
        public static string GenerateQRCodeBase64(string text, int pixelsPerModule = 20)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                    throw new ArgumentException("النص فارغ");

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        using (Bitmap qrCodeImage = qrCode.GetGraphic(pixelsPerModule))
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                qrCodeImage.Save(ms, ImageFormat.Png);
                                byte[] byteImage = ms.ToArray();
                                return "data:image/png;base64," + Convert.ToBase64String(byteImage);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في توليد QR Code: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// توليد QR Code كـ Bitmap
        /// </summary>
        public static Bitmap GenerateQRCodeBitmap(string text, int pixelsPerModule = 20)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                    throw new ArgumentException("النص فارغ");

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                    using (QRCode qrCode = new QRCode(qrCodeData))
                    {
                        return qrCode.GetGraphic(pixelsPerModule);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في توليد QR Code: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// حفظ QR Code كصورة
        /// </summary>
        public static string SaveQRCodeImage(string text, string filePath, int pixelsPerModule = 20)
        {
            try
            {
                Bitmap qrCodeImage = GenerateQRCodeBitmap(text, pixelsPerModule);
                qrCodeImage.Save(filePath, ImageFormat.Png);
                qrCodeImage.Dispose();
                return filePath;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في حفظ QR Code: {ex.Message}", ex);
            }
        }
    }
}
