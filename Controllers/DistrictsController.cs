using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VotingSystem.Data;
using VotingSystem.Models;

namespace VotingSystem.Controllers;

[Authorize]
public class DistrictsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DistrictsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var districts = await _context.Districts
            .Include(d => d.Projects)
            .ToListAsync();

        return View(districts);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var district = await _context.Districts
            .Include(d => d.Projects)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (district == null)
            return NotFound();

        var projectVoteCounts = await _context.ImprovementVotes
            .Where(v => v.Project!.DistrictId == id)
            .GroupBy(v => v.ProjectId)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

        var votedProjectIds = new HashSet<int>();
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _userManager.GetUserId(User);
            var userVotes = await _context.ImprovementVotes
                .Where(v => v.UserId == userId && v.Project!.DistrictId == id)
                .Select(v => v.ProjectId)
                .ToListAsync();
            votedProjectIds = new HashSet<int>(userVotes);
        }

        var viewModel = new DistrictDetailsViewModel
        {
            District = district,
            ProjectVoteCounts = projectVoteCounts,
            VotedProjectIds = votedProjectIds
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> VoteProject(int projectId)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();

        var project = await _context.ImprovementProjects.FindAsync(projectId);
        if (project == null)
            return NotFound();

        var existing = await _context.ImprovementVotes
            .FirstOrDefaultAsync(v => v.UserId == userId && v.ProjectId == projectId);

        if (existing != null)
        {
            TempData["Error"] = "Вы уже голосовали за этот проект";
            return RedirectToAction(nameof(Details), new { id = project.DistrictId });
        }

        var vote = new ImprovementVote
        {
            ProjectId = projectId,
            UserId = userId,
            VoteDate = DateTime.UtcNow
        };

        _context.ImprovementVotes.Add(vote);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Ваш голос за проект учтён";
        return RedirectToAction(nameof(Details), new { id = project.DistrictId });
    }

    [Authorize]
    public async Task<IActionResult> MyVotes()
    {
        var userId = _userManager.GetUserId(User);
        var votes = await _context.ImprovementVotes
            .Include(v => v.Project)
            .ThenInclude(p => p!.District)
            .Where(v => v.UserId == userId)
            .OrderByDescending(v => v.VoteDate)
            .ToListAsync();

        return View(votes);
    }
}
