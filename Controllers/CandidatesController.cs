using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VotingSystem.Data;
using VotingSystem.Models;
using VotingSystem.Services;

namespace VotingSystem.Controllers;

[Authorize]
public class CandidatesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JsonDataService _jsonService;

    public CandidatesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        JsonDataService jsonService)
    {
        _context = context;
        _userManager = userManager;
        _jsonService = jsonService;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? category)
    {
        var candidates = await _context.Candidates.ToListAsync();

        var voteCounts = await _context.Votes
            .GroupBy(v => v.CandidateId)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

        var categories = candidates
            .Select(c => c.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        if (!string.IsNullOrEmpty(category))
            candidates = candidates.Where(c => c.Category == category).ToList();

        var viewModel = new CandidatesViewModel
        {
            Candidates = candidates,
            VoteCounts = voteCounts,
            SelectedCategory = category,
            Categories = categories
        };

        return View(viewModel);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null)
            return NotFound();

        var voteCount = await _context.Votes.CountAsync(v => v.CandidateId == id);

        var userVote = false;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _userManager.GetUserId(User);
            userVote = await _context.Votes.AnyAsync(v => v.CandidateId == id && v.UserId == userId);
        }

        ViewBag.VoteCount = voteCount;
        ViewBag.UserVote = userVote;

        return View(candidate);
    }

    [HttpPost]
    public async Task<IActionResult> Vote(int candidateId, string? comment)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();

        var candidate = await _context.Candidates.FindAsync(candidateId);
        if (candidate == null)
            return NotFound();

        var existingVote = await _context.Votes
            .FirstOrDefaultAsync(v => v.UserId == userId && v.CandidateId == candidateId);

        if (existingVote != null)
        {
            TempData["Error"] = "Вы уже голосовали за этого кандидата";
            return RedirectToAction(nameof(Details), new { id = candidateId });
        }

        var vote = new Vote
        {
            CandidateId = candidateId,
            UserId = userId,
            VoteDate = DateTime.UtcNow,
            Comment = comment
        };

        _context.Votes.Add(vote);
        await _context.SaveChangesAsync();

        await ExportToJson();

        TempData["Success"] = "Ваш голос учтён";
        return RedirectToAction(nameof(Details), new { id = candidateId });
    }

    [Authorize]
    public async Task<IActionResult> MyVotes()
    {
        var userId = _userManager.GetUserId(User);
        var votes = await _context.Votes
            .Include(v => v.Candidate)
            .Where(v => v.UserId == userId)
            .OrderByDescending(v => v.VoteDate)
            .ToListAsync();

        return View(votes);
    }

    private async Task ExportToJson()
    {
        var candidates = await _context.Candidates.ToListAsync();
        var votes = await _context.Votes.ToListAsync();

        await _jsonService.SaveCandidatesAsync(candidates);
        await _jsonService.SaveVotesAsync(votes);
    }
}
