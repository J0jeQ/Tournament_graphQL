using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Tournament_graphQL.Models;

public class User : IdentityUser
{
    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    public virtual ICollection<TournamentParticipant> TournamentParticipants { get; set; } = new List<TournamentParticipant>();
    public virtual ICollection<Match> Player1Matches { get; set; } = new List<Match>();
    public virtual ICollection<Match> Player2Matches { get; set; } = new List<Match>();
    public virtual ICollection<Match> WonMatches { get; set; } = new List<Match>();
}