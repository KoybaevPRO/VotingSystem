namespace VotingSystem.Models;

public class DistrictDetailsViewModel
{
    public District District { get; set; } = null!;
    public Dictionary<int, int> ProjectVoteCounts { get; set; } = new();
    public HashSet<int> VotedProjectIds { get; set; } = new();
}
