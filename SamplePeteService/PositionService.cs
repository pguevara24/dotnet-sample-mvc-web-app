using Microsoft.EntityFrameworkCore;
using SamplePeteService.EntityModels;
using SamplePeteService.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SamplePeteService
{
    /// <summary>
    /// CRUD functions for LutPositions table
    /// </summary>
    public class PositionService(Context context) : IPositionService
    {
        private readonly Context _context = context;

        public async Task CreatePositionAsync(LutPosition lutPosition)
        {
            lutPosition.PositionId = Guid.NewGuid().ToString();

            await _context.AddAsync(lutPosition).ConfigureAwait(false);
            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task<List<LutPosition>> GetPositionsAsync()
        {
            return await _context.LutPositions
                    .AsNoTracking()
                    .OrderBy(lutPosition => lutPosition.Position)
                    .ToListAsync()
                    .ConfigureAwait(false);
        }

        public async Task UpdatePositionAsync(LutPosition lutPosition)
        {
            LutPosition entity = await _context.LutPositions.FindAsync(lutPosition.PositionId).ConfigureAwait(false);

            _context.Entry(entity).CurrentValues.SetValues(lutPosition);

            _context.Update(entity);

            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task DeletePositionAsync(LutPosition lutPosition)
        {
            LutPosition entity = await _context.LutPositions.FindAsync(lutPosition.PositionId).ConfigureAwait(false);

            _context.Remove(entity);

            await _context.SaveChangesAsync().ConfigureAwait(false);
        }
    }
}
