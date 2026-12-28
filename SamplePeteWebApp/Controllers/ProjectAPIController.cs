using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SamplePeteService.EntityModels;
using SamplePeteService.Interfaces;
using SamplePeteWeb.Helpers;

namespace SamplePeteWeb.Controllers
{
    [Route("api/CurrentProjects")]
    [ApiController]
    public class ProjectAPIController(IProjectService projectService) : Controller
    {
        private readonly IProjectService _projectService = projectService;

        [Route("Project")]
        [HttpPost]
        public async Task CreateProjectAsync(TblProject tblProject)
        {
            DateHelper.NormalizeProjectDates(tblProject);

            await _projectService.CreateProjectAsync(tblProject).ConfigureAwait(false);
        }

        [Route("Projects")]
        [HttpGet]
        [ValidateAntiForgeryToken]
        public async Task<List<TblProject>> ProjectsAsync()
        {
            return await _projectService.GetProjectsAsync().ConfigureAwait(false);
        }

        [Route("Project")]
        [HttpPatch]
        [ValidateAntiForgeryToken]
        public async Task UpdateProjectAsync(TblProject tblProject)
        {
            DateHelper.NormalizeProjectDates(tblProject);

            await _projectService.UpdateProjectAsync(tblProject).ConfigureAwait(false);
        }

        [Route("Project")]
        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task DeleteProjectAsync(TblProject tblProject)
        {
            await _projectService.DeleteProjectAsync(tblProject).ConfigureAwait(false);
        }
    }
}