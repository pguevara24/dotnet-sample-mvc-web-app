using SamplePeteService.EntityModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SamplePeteService.Interfaces
{
    public interface IPositionService
    {
        Task CreatePositionAsync(LutPosition lutPosition);
        Task DeletePositionAsync(LutPosition lutPosition);
        Task<List<LutPosition>> GetPositionsAsync();
        Task UpdatePositionAsync(LutPosition lutPosition);
    }
}