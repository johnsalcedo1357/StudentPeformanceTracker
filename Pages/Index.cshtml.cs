using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentPeformanceTracker.Data;
using StudentPeformanceTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentPeformanceTracker.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<Student> Students { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Students = await _context.Students
            .Include(s => s.StudentSubjects)          // load StudentSubjects
                .ThenInclude(ss => ss.Subject)        // load each Subject
            .Include(s => s.Course)                   // optionally include Course
            .ToListAsync();
    }
}
