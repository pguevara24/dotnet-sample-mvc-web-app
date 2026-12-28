using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SamplePeteService.EntityModels;
using SamplePeteService.Interfaces;

namespace SamplePeteWeb.Controllers
{
    [Route("api/PositionAPI")]
    [ApiController]
    public class PositionAPIController(IPositionService positionService) : ControllerBase
    {
        private readonly IPositionService _positionService = positionService;

        [Route("Positions")]
        [HttpGet]
        public async Task<List<LutPosition>> PositionsAsync()
        {
            return await _positionService.GetPositionsAsync().ConfigureAwait(false);
        }
    }
}
