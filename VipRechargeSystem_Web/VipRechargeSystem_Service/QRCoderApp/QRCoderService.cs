using QRCoder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using VipRechargeSystem_Service.CardApp.Dtos;
using VipRechargeSystem_Service.QRCoderApp.Dtos;
using VipRechargeSystem_Service.QRCoderApp.Interface;

namespace VipRechargeSystem_Service.QRCoderApp
{
    public class QRCoderService : IQRCoderService
    {
        private readonly QRCodeGenerator _qRCodeGenerator;

        public QRCoderService(QRCodeGenerator qRCodeGenerator)
        {
            _qRCodeGenerator = qRCodeGenerator;
        }
        public async Task<string> GetQRCode(CreateQRCodeDto createQRCodeDto, string foreUrl)
        {
            return await Task.Run(() =>
            {
                // 1. 构建跳转链接（包含设备ID参数）
                string baseUrl = foreUrl; // 前端页面地址
                string jsonString = JsonSerializer.Serialize(createQRCodeDto);
                string encodedJson = Uri.EscapeDataString(jsonString);
                string targetUrl = $"{baseUrl}?data={encodedJson}";

                // 2. 生成二维码
                using (var qrCodeData = _qRCodeGenerator.CreateQrCode(targetUrl, QRCodeGenerator.ECCLevel.L))
                using (var qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] qrCodeImage = qrCode.GetGraphic(20);

                    // 3. 转换为Base64字符串
                    string base64Image = "data:image/png;base64," + Convert.ToBase64String(qrCodeImage);

                    return base64Image;
                }
            });
        }
    }
}
