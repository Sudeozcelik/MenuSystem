using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System; // Exception için gerekli
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace SignalR.WebUI.Controllers
{
    public class QrCodeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string value)
        {
            try
            {
                
                if (string.IsNullOrEmpty(value))
                {
                    ViewBag.QrCodeImage = null;
                    ViewBag.Error = "Lütfen bir metin veya link giriniz.";
                    return View();
                }

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    QRCodeGenerator createQrCode = new QRCodeGenerator();

                  
                    QRCodeData createQrCodeData = createQrCode.CreateQrCode(value, QRCodeGenerator.ECCLevel.M);

                    PngByteQRCode pngByteQRCode = new PngByteQRCode(createQrCodeData);

                    
                    byte[] bytes = pngByteQRCode.GetGraphic(10);

                    ViewBag.QrCodeImage = "data:image/png;base64," + Convert.ToBase64String(bytes);
                }
            }
            catch (Exception ex)
            {
              
                ViewBag.Error = "Hata Oluştu: " + ex.Message;
                ViewBag.QrCodeImage = null;
            }

            return View();
        }
    }
}