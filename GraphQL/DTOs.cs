using Tournament_graphQL.Models;

namespace Tournament_graphQL.GraphQL;

public class AuthPayload
{
    public string Token { get; set; } = string.Empty;
    public User User { get; set; } = null!;
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class TournamentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public TournamentStatus Status { get; set; }
    public int ParticipantCount { get; set; }
    public BracketDto? Bracket { get; set; }
}

public class BracketDto
{
    public int Id { get; set; }
    public List<MatchDto> Matches { get; set; } = new List<MatchDto>();
}

public class MatchDto
{
    public int Id { get; set; }
    public int Round { get; set; }
    public UserDto Player1 { get; set; } = null!;
    public UserDto Player2 { get; set; } = null!;
    public UserDto? Winner { get; set; }
    public int BracketId { get; set; }
}