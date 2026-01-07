using Precub_Alexandra_Oana_Lab5.Models;
using System.Threading.Tasks;
namespace Precub_Alexandra_Oana_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
