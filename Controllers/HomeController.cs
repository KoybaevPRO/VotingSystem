using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VotingSystem.Data;

namespace VotingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalCandidates = await _context.Candidates.CountAsync();
            var totalVotes = await _context.Votes.CountAsync();
            var totalUsers = await _context.Users.CountAsync();

            ViewBag.TotalCandidates = totalCandidates;
            ViewBag.TotalVotes = totalVotes;
            ViewBag.TotalUsers = totalUsers;

            // Топ-3 кандидата по голосам
            var topCandidates = await _context.Candidates
                .Select(c => new
                {
                    c.FullName,
                    c.Party,
                    c.District,
                    VoteCount = c.Votes.Count
                })
                .OrderByDescending(c => c.VoteCount)
                .Take(3)
                .ToListAsync();

            ViewBag.TopCandidates = topCandidates;

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
