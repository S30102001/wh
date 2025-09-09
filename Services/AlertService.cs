using CleanSky.Api.DTOs;
using CleanSky.Api.Models;

namespace CleanSky.Api.Services
{
    public class AlertService
    {
        public AlertDto BuildAlert(int aqi)
        {
            var (level, msg, tips) = aqi switch
            {
                <= 50 => ("info", "جودة الهواء جيدة.", new[] { "نشاط خارجي طبيعي" }),
                <= 100 => ("info", "جودة الهواء متوسطة.", new[] { "قلّل النشاط العنيف" }),
                <= 150 => ("warn", "⚠ جودة الهواء غير صحية للفئات الحساسة.", new[] { "ارتدِ كمامة", "قلّل الجهد" }),
                <= 200 => ("warn", "⚠ جودة الهواء غير صحية.", new[] { "تجنّب النشاط الخارجي", "كمامة N95" }),
                _ => ("danger", "⚠⚠ جودة الهواء سيئة جدًا.", new[] { "ابْقَ بالمنزل", "استخدم مُنقّي هواء" })
            };
            return new AlertDto { Alert = new AlertMessage { Level = level, Message = msg, Tips = tips } };
        }
    }
}
