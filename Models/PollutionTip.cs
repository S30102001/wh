using Microsoft.EntityFrameworkCore;

namespace CleanSky.Api.Models
{
    public class PollutionTip
    {
        public int Id { get; set; }
        public string PollutantType { get; set; }
        public string AQIRange { get; set; }
        public string CauseAr { get; set; }
        public string CauseEn { get; set; }
        public string AdviceAr { get; set; }
        public string AdviceEn { get; set; }
        public string PreventionAr { get; set; }
        public string PreventionEn { get; set; }
    }


}