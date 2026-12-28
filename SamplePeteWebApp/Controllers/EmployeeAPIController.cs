using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SamplePeteService.EntityModels;
using SamplePeteService.Interfaces;

namespace SamplePeteWeb.Controllers
{
    [Route("api/EmployeeAPI")]
    [ApiController]
    public class EmployeeAPIController(IEmployeeService employeeService, IPositionService positionService) : Controller
    {
        private readonly IEmployeeService _employeeService = employeeService;
        private readonly IPositionService _positionService = positionService;

        [Route("Employee")]
        [HttpPost]
        public async Task CreateEmployeeAsync(TblEmployeeInfo tblEmployeeInfo)
        {
            await _employeeService.CreateEmployeeAsync(tblEmployeeInfo).ConfigureAwait(false);
        }

        [Route("Employees")]
        [HttpGet]
        public async Task<IActionResult> EmployeesAsync()
        {
            List<TblEmployeeInfo> employees = await _employeeService.GetEmployeesAsync().ConfigureAwait(false);
            List<LutPosition> positions = await _positionService.GetPositionsAsync().ConfigureAwait(false);
            Dictionary<string, string> positionNames = positions.ToDictionary(position => position.PositionId, position => position.Position);
            List<object> employeeRows = new();

            foreach (TblEmployeeInfo employee in employees)
            {
                if (!positionNames.TryGetValue(employee.PositionID, out string positionTitle))
                {
                    throw new InvalidDataException($"Employee '{employee.EmployeeID}' references an unknown position ID '{employee.PositionID}'.");
                }

                employeeRows.Add(new
                {
                    employee.EmployeeID,
                    employee.FirstName,
                    employee.LastName,
                    employee.PositionID,
                    PositionTitle = positionTitle,
                    employee.DateHired
                });
            }

            return Ok(employeeRows);
        }

        [Route("Employee")]
        [HttpPatch]
        public async Task UpdateEmployeeAsync(TblEmployeeInfo tblEmployeeInfo)
        {
            await _employeeService.UpdateEmployeeAsync(tblEmployeeInfo).ConfigureAwait(false);
        }

        [Route("Employee")]
        [HttpDelete]
        public async Task DeleteEmployeeAsync(TblEmployeeInfo tblEmployeeInfo)
        {
            await _employeeService.DeleteEmployeeAsync(tblEmployeeInfo).ConfigureAwait(false);
        }
    }
}
