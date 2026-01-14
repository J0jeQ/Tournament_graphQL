using System.ComponentModel.DataAnnotations;

namespace Tournament_graphQL.Models;

public enum TournamentStatus
{
    Planned,
    InProgress,
    Finished
}

public class Tournament
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }

    public TournamentStatus Status { get; set; } = TournamentStatus.Planned;

    public virtual Bracket? Bracket { get; set; }
    public virtual ICollection<TournamentParticipant> Participants { get; set; } = new List<TournamentParticipant>();
}