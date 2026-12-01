using DNCS.Application.Interfaces.Repositories;
using DNCS.Domain.Entities;
using DNCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DNCS.Infrastructure.Repositories;

public class NoteRepository : GenericRepository<Note>, INoteRepository
{
    public NoteRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Note>> GetByCreatorsAsync(Guid employeeId)
    {
        return await _context.Notes
            .AsNoTracking()   // read-only list: no need for EF to track changes
            .Where(n => EF.Property<Guid>(n, "CreatedById") == employeeId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<Note?> GetWithDetailsAsync(Guid id)
    {
        return await _context.Notes
            .Include(n => n.CreatedBy)   // NEW: needed for the ownership check
            .Include(n => n.Versions)
            .Include(n => n.Approvals)
            .FirstOrDefaultAsync(n => n.Id == id);
    }
}
