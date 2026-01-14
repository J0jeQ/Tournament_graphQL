using HotChocolate.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Tournament_graphQL.Data;
using Tournament_graphQL.Models;

namespace Tournament_graphQL.GraphQL;

public class Mutation
{
    public async Task<AuthPayload> Register(
        RegisterInput input,
        [Service] UserManager<User> userManager,
        [Service] IConfiguration configuration)
    {
        var user = new User
        {
            UserName = input.Email,
            Email = input.Email,
            FirstName = input.FirstName,
            LastName = input.LastName
        };

        var result = await userManager.CreateAsync(user, input.Password);

        if (!result.Succeeded)
        {
            throw new GraphQLException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        var token = GenerateJwtToken(user, configuration);

        return new AuthPayload
        {
            Token = token,
            User = user
        };
    }

    public async Task<AuthPayload> Login(
        LoginInput input,
        [Service] UserManager<User> userManager,
        [Service] SignInManager<User> signInManager,
        [Service] IConfiguration configuration)
    {
        var user = await userManager.FindByEmailAsync(input.Email);
        if (user == null)
        {
            throw new GraphQLException("Invalid email or password");
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, input.Password, false);
        if (!result.Succeeded)
        {
            throw new GraphQLException("Invalid email or password");
        }

        var token = GenerateJwtToken(user, configuration);

        return new AuthPayload
        {
            Token = token,
            User = user
        };
    }

    public async Task<Tournament> CreateTournament(
        CreateTournamentInput input,
        ClaimsPrincipal claimsPrincipal,
        [Service] ApplicationDbContext context)
    {
        var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            throw new GraphQLException("User not authenticated");
        }

        var tournament = new Tournament
        {
            Name = input.Name,
            StartDate = input.StartDate,
            Status = TournamentStatus.Planned
        };

        context.Tournaments.Add(tournament);
        await context.SaveChangesAsync();

        return tournament;
    }

    public async Task<bool> AddParticipant(
        AddParticipantInput input,
        ClaimsPrincipal claimsPrincipal,
        [Service] ApplicationDbContext context)
    {
        var tournament = await context.Tournaments
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == input.TournamentId);

        if (tournament == null)
        {
            throw new GraphQLException("Tournament not found");
        }

        if (tournament.Status != TournamentStatus.Planned)
        {
            throw new GraphQLException("Cannot add participants to a tournament that has already started");
        }

        var user = await context.Users.FindAsync(input.UserId);
        if (user == null)
        {
            throw new GraphQLException("User not found");
        }

        var existingParticipant = await context.TournamentParticipants
            .FirstOrDefaultAsync(tp => tp.TournamentId == input.TournamentId && tp.UserId == input.UserId);

        if (existingParticipant != null)
        {
            throw new GraphQLException("User is already a participant in this tournament");
        }

        var participant = new TournamentParticipant
        {
            TournamentId = input.TournamentId,
            UserId = input.UserId
        };

        context.TournamentParticipants.Add(participant);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> StartTournament(
        int tournamentId,
        ClaimsPrincipal claimsPrincipal,
        [Service] ApplicationDbContext context)
    {
        var tournament = await context.Tournaments
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == tournamentId);

        if (tournament == null)
        {
            throw new GraphQLException("Tournament not found");
        }

        if (tournament.Status != TournamentStatus.Planned)
        {
            throw new GraphQLException("Tournament has already been started or finished");
        }

        if (tournament.Participants.Count < 2)
        {
            throw new GraphQLException("Tournament must have at least 2 participants");
        }

        tournament.Status = TournamentStatus.InProgress;
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> GenerateBracket(
        int tournamentId,
        ClaimsPrincipal claimsPrincipal,
        [Service] ApplicationDbContext context)
    {
        var tournament = await context.Tournaments
            .Include(t => t.Participants)
                .ThenInclude(tp => tp.User)
            .Include(t => t.Bracket)
            .FirstOrDefaultAsync(t => t.Id == tournamentId);

        if (tournament == null)
        {
            throw new GraphQLException("Tournament not found");
        }

        if (tournament.Status != TournamentStatus.InProgress)
        {
            throw new GraphQLException("Tournament must be in progress to generate bracket");
        }

        if (tournament.Bracket != null)
        {
            throw new GraphQLException("Bracket already exists for this tournament");
        }

        var participants = tournament.Participants.Select(tp => tp.User).ToList();
        if (participants.Count < 2)
        {
            throw new GraphQLException("Tournament must have at least 2 participants");
        }

        var bracket = new Bracket
        {
            TournamentId = tournamentId
        };

        context.Brackets.Add(bracket);
        await context.SaveChangesAsync();

        var matches = GenerateTournamentMatches(participants, bracket.Id);
        context.Matches.AddRange(matches);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> PlayMatch(
        PlayMatchInput input,
        ClaimsPrincipal claimsPrincipal,
        [Service] ApplicationDbContext context)
    {
        var match = await context.Matches
            .Include(m => m.Player1)
            .Include(m => m.Player2)
            .Include(m => m.Bracket)
                .ThenInclude(b => b.Tournament)
            .FirstOrDefaultAsync(m => m.Id == input.MatchId);

        if (match == null)
        {
            throw new GraphQLException("Match not found");
        }

        if (match.WinnerId != null)
        {
            throw new GraphQLException("Match has already been played");
        }

        if (input.WinnerId != match.Player1Id && input.WinnerId != match.Player2Id)
        {
            throw new GraphQLException("Winner must be one of the players in this match");
        }

        match.WinnerId = input.WinnerId;
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> FinishTournament(
        int tournamentId,
        ClaimsPrincipal claimsPrincipal,
        [Service] ApplicationDbContext context)
    {
        var tournament = await context.Tournaments
            .Include(t => t.Bracket)
                .ThenInclude(b => b.Matches)
            .FirstOrDefaultAsync(t => t.Id == tournamentId);

        if (tournament == null)
        {
            throw new GraphQLException("Tournament not found");
        }

        if (tournament.Status != TournamentStatus.InProgress)
        {
            throw new GraphQLException("Tournament must be in progress to finish");
        }

        tournament.Status = TournamentStatus.Finished;
        await context.SaveChangesAsync();

        return true;
    }

    private string GenerateJwtToken(User user, IConfiguration configuration)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private List<Match> GenerateTournamentMatches(List<User> participants, int bracketId)
    {
        var matches = new List<Match>();
        var shuffledParticipants = participants.OrderBy(p => Guid.NewGuid()).ToList();

        int round = 1;

        for (int i = 0; i < shuffledParticipants.Count; i += 2)
        {
            if (i + 1 < shuffledParticipants.Count)
            {
                var match = new Match
                {
                    Round = round,
                    Player1Id = shuffledParticipants[i].Id,
                    Player2Id = shuffledParticipants[i + 1].Id,
                    BracketId = bracketId
                };
                matches.Add(match);
            }
        }

        return matches;
    }
}