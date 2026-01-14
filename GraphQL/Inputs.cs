using System.ComponentModel.DataAnnotations;

namespace Tournament_graphQL.GraphQL;

public class RegisterInput
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public class LoginInput
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class CreateTournamentInput
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }
}

public class AddParticipantInput
{
    [Required]
    public int TournamentId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
}

public class PlayMatchInput
{
    [Required]
    public int MatchId { get; set; }

    [Required]
    public string WinnerId { get; set; } = string.Empty;
}