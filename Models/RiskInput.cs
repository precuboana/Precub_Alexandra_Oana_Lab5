using System.Text.Json.Serialization;
namespace Precub_Alexandra_Oana_Lab5.Models
{
    public class RiskInput
    {
        // serializeaza ca "inspectionType" nu "InspectionType"
        [JsonPropertyName("inspectionType")]
        public string InspectionType { get; set; }

        [JsonPropertyName("violationDescription")]
        public string ViolationDescription { get; set; }
    }
}
