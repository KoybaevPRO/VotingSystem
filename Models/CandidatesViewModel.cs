namespace VotingSystem.Models;

public class CandidatesViewModel
{
    public List<Candidate> Candidates { get; set; } = new();
    public Dictionary<int, int> VoteCounts { get; set; } = new();
    public string? SelectedCategory { get; set; }
    public List<string> Categories { get; set; } = new();
}
