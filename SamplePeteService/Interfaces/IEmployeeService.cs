using SamplePeteService.EntityModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SamplePeteService.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateEmployeeAsync(TblEmployeeInfo tblEmployeeInfo);
        Task DeleteEmployeeAsync(TblEmployeeInfo tblEmployeeInfo);
        Task<List<TblEmployeeInfo>> GetEmployeesAsync();
        Task UpdateEmployeeAsync(TblEmployeeInfo tblEmployeeInfo);
    }
}
