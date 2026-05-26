using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VotingSystem.Data;
using VotingSystem.Models;

namespace VotingSystem.Controllers
{
    public class CandidatesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CandidatesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Список всех кандидатов
        public async Task<IActionResult> Index()
        {
            var candidates = await _context.Candidates
                .Select(c => new
                {
                    c.Id,
                    c.FullName,
                    c.Party,
                    c.District,
                    c.Biography,
                    VoteCount = c.Votes.Count
                })
                .OrderByDescending(c => c.VoteCount)
                .ToListAsync();

            // Проверяем, голосовал ли текущий пользователь
            string? userVotedForId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var vote = await _context.Votes
                        .FirstOrDefaultAsync(v => v.UserId == user.Id);
                    if (vote != null)
                        userVotedForId = vote.CandidateId.ToString();
                }
            }

            ViewBag.Candidates = candidates;
            ViewBag.UserVotedForId = userVotedForId;
            return View();
        }

        // Подробности о кандидате
        public async Task<IActionResult> Details(int id)
        {
            var candidate = await _context.Candidates
                .Include(c => c.Votes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null) return NotFound();

            bool hasVoted = false;
            bool votedForThis = false;

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    hasVoted = await _context.Votes.AnyAsync(v => v.UserId == user.Id);
                    votedForThis = await _context.Votes
                        .AnyAsync(v => v.UserId == user.Id && v.CandidateId == id);
                }
            }

            ViewBag.HasVoted = hasVoted;
            ViewBag.VotedForThis = votedForThis;
            ViewBag.VoteCount = candidate.Votes.Count;

            return View(candidate);
        }

        // Проголосовать
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(int candidateId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // Проверка: уже голосовал?
            bool alreadyVoted = await _context.Votes.AnyAsync(v => v.UserId == user.Id);
            if (alreadyVoted)
            {
                TempData["Error"] = "Вы уже проголосовали. Повторное голосование невозможно.";
                return RedirectToAction("Details", new { id = candidateId });
            }

            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null) return NotFound();

            var vote = new Vote
            {
                UserId = user.Id,
                CandidateId = candidateId,
                VotedAt = DateTime.UtcNow
            };

            _context.Votes.Add(vote);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Вы успешно проголосовали за {candidate.FullName}!";
            return RedirectToAction("Details", new { id = candidateId });
        }

        // Мой голос (личный кабинет)
        [Authorize]
        public async Task<IActionResult> MyVote()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var vote = await _context.Votes
                .Include(v => v.Candidate)
                .FirstOrDefaultAsync(v => v.UserId == user.Id);

            ViewBag.User = user;
            ViewBag.Vote = vote;
            return View();
        }
    }
}
