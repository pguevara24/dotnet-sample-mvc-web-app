using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SamplePeteService.EntityModels;
using SamplePeteService.Interfaces;
using SamplePeteService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SamplePeteService
{
    /// <summary>
    /// CRUD functions for TblProject table
    /// </summary>
    public class ProjectService(Context context) : IProjectService
    {
        private readonly Context _context = context;

        public async Task CreateProjectAsync(TblProject tblProject)
        {
            tblProject.ProjectID = Guid.NewGuid().ToString();

            await _context.AddAsync(tblProject).ConfigureAwait(false);
            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task<List<TblProject>> GetProjectsAsync()
        {
            return await _context.TblProjects.AsNoTracking()
                                             .OrderBy(tblProject => tblProject.ProjectName)
                                             .ToListAsync()
                                             .ConfigureAwait(false);
        }

        public async Task UpdateProjectAsync(TblProject tblProject)
        {
            TblProject entity = await _context.TblProjects.FindAsync(tblProject.ProjectID).ConfigureAwait(false);

            _context.Entry(entity).CurrentValues.SetValues(tblProject);

            _context.Update(entity);

            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task DeleteProjectAsync(TblProject tblProject, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(tblProject);

            if (_context.Database.IsInMemory())
            {
                TblProject project = await _context.TblProjects.FindAsync([tblProject.ProjectID], cancellationToken).ConfigureAwait(false);
                
                if (project == null)
                {
                    return;
                }

                List<JncProjectEmployee> projectEmployees = await _context.JncProjectEmployees.Where(j => j.FkProjectID == tblProject.ProjectID)
                                                                                              .ToListAsync(cancellationToken)
                                                                                              .ConfigureAwait(false);

                _context.JncProjectEmployees.RemoveRange(projectEmployees);
                _context.TblProjects.Remove(project);

                await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

                return;
            }

            IExecutionStrategy strategy = _context.Database.CreateExecutionStrategy();

            _ = await strategy.ExecuteAsync(async () =>
            {
                IDbContextTransaction dbContextTransaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

                await using IDbContextTransaction transaction = dbContextTransaction;

                try
                {
                    await _context.JncProjectEmployees.Where(j => j.FkProjectID == tblProject.ProjectID)
                                                      .ExecuteDeleteAsync(cancellationToken)
                                                      .ConfigureAwait(false);

                    int deletedProjects = await _context.TblProjects.Where(p => p.ProjectID == tblProject.ProjectID)
                                                                    .ExecuteDeleteAsync(cancellationToken)
                                                                    .ConfigureAwait(false);

                    if (deletedProjects == 0)
                    {
                        await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);

                        return false;
                    }

                    await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

                    return true;
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);

                    throw;
                }
            }).ConfigureAwait(false);
        }
    }
}
