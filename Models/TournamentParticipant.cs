namespace Tournament_graphQL.Models;

public class TournamentParticipant
{
    public int Id { get; set; }

    public int TournamentId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public virtual Tournament Tournament { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}