namespace Tournament_graphQL.Models;

public class Bracket
{
    public int Id { get; set; }

    public int TournamentId { get; set; }
    public virtual Tournament Tournament { get; set; } = null!;
    public virtual ICollection<Match> Matches { get; set; } = new List<Match>();
}