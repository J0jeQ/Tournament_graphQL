using System.ComponentModel.DataAnnotations;

namespace Tournament_graphQL.Models;

public class Match
{
    public int Id { get; set; }

    [Required]
    public int Round { get; set; }

    [Required]
    public string Player1Id { get; set; } = string.Empty;

    [Required]
    public string Player2Id { get; set; } = string.Empty;

    public string? WinnerId { get; set; }

    public int BracketId { get; set; }
    public virtual User Player1 { get; set; } = null!;
    public virtual User Player2 { get; set; } = null!;
    public virtual User? Winner { get; set; }
    public virtual Bracket Bracket { get; set; } = null!;
}