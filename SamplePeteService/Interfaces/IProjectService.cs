using SamplePeteService.EntityModels;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SamplePeteService.Interfaces
{
    public interface IProjectService
    {
        Task CreateProjectAsync(TblProject tblProject);        
        Task<List<TblProject>> GetProjectsAsync();
        Task UpdateProjectAsync(TblProject tblProject);
        Task DeleteProjectAsync(TblProject tblProject, CancellationToken cancellationToken = default);
    }
}
