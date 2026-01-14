using HotChocolate.AspNetCore.Authorization;
using HotChocolate.Data;
using HotChocolate.Resolvers;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Tournament_graphQL.Data;

namespace Tournament_graphQL.GraphQL;

public class Query
{
    public async Task<IEnumerable<MatchDto>> MyMatches(
        ClaimsPrincipal claimsPrincipal,
        [Service] ApplicationDbContext context)
    {
        var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return new List<MatchDto>();
        }

        var matches = await context.Matches
            .Include(m => m.Player1)
            .Include(m => m.Player2)
            .Include(m => m.Winner)
            .Where(m => m.Player1Id == userId || m.Player2Id == userId)
            .OrderByDescending(m => m.Bracket.Tournament.StartDate)
            .ThenBy(m => m.Round)
            .Select(m => new MatchDto
            {
                Id = m.Id,
                Round = m.Round,
                Player1 = new UserDto
                {
                    Id = m.Player1.Id,
                    FirstName = m.Player1.FirstName,
                    LastName = m.Player1.LastName,
                    Email = m.Player1.Email!
                },
                Player2 = new UserDto
                {
                    Id = m.Player2.Id,
                    FirstName = m.Player2.FirstName,
                    LastName = m.Player2.LastName,
                    Email = m.Player2.Email!
                },
                Winner = m.Winner != null ? new UserDto
                {
                    Id = m.Winner.Id,
                    FirstName = m.Winner.FirstName,
                    LastName = m.Winner.LastName,
                    Email = m.Winner.Email!
                } : null,
                BracketId = m.BracketId
            })
            .ToListAsync();

        return matches;
    }

    public async Task<IEnumerable<TournamentDto>> Tournaments([Service] ApplicationDbContext context)
    {
        var tournaments = await context.Tournaments
            .Include(t => t.Participants)
            .Include(t => t.Bracket)
                .ThenInclude(b => b.Matches)
                    .ThenInclude(m => m.Player1)
            .Include(t => t.Bracket)
                .ThenInclude(b => b.Matches)
                    .ThenInclude(m => m.Player2)
            .Include(t => t.Bracket)
                .ThenInclude(b => b.Matches)
                    .ThenInclude(m => m.Winner)
            .OrderByDescending(t => t.StartDate)
            .Select(t => new TournamentDto
            {
                Id = t.Id,
                Name = t.Name,
                StartDate = t.StartDate,
                Status = t.Status,
                ParticipantCount = t.Participants.Count,
                Bracket = t.Bracket != null ? new BracketDto
                {
                    Id = t.Bracket.Id,
                    Matches = t.Bracket.Matches.Select(m => new MatchDto
                    {
                        Id = m.Id,
                        Round = m.Round,
                        Player1 = new UserDto
                        {
                            Id = m.Player1.Id,
                            FirstName = m.Player1.FirstName,
                            LastName = m.Player1.LastName,
                            Email = m.Player1.Email!
                        },
                        Player2 = new UserDto
                        {
                            Id = m.Player2.Id,
                            FirstName = m.Player2.FirstName,
                            LastName = m.Player2.LastName,
                            Email = m.Player2.Email!
                        },
                        Winner = m.Winner != null ? new UserDto
                        {
                            Id = m.Winner.Id,
                            FirstName = m.Winner.FirstName,
                            LastName = m.Winner.LastName,
                            Email = m.Winner.Email!
                        } : null,
                        BracketId = m.BracketId
                    }).ToList()
                } : null
            })
            .ToListAsync();

        return tournaments;
    }

    public async Task<MatchDto?> MatchDetails(int id, [Service] ApplicationDbContext context)
    {
        var match = await context.Matches
            .Include(m => m.Player1)
            .Include(m => m.Player2)
            .Include(m => m.Winner)
            .Include(m => m.Bracket)
                .ThenInclude(b => b.Tournament)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (match == null)
        {
            return null;
        }

        return new MatchDto
        {
            Id = match.Id,
            Round = match.Round,
            Player1 = new UserDto
            {
                Id = match.Player1.Id,
                FirstName = match.Player1.FirstName,
                LastName = match.Player1.LastName,
                Email = match.Player1.Email!
            },
            Player2 = new UserDto
            {
                Id = match.Player2.Id,
                FirstName = match.Player2.FirstName,
                LastName = match.Player2.LastName,
                Email = match.Player2.Email!
            },
            Winner = match.Winner != null ? new UserDto
            {
                Id = match.Winner.Id,
                FirstName = match.Winner.FirstName,
                LastName = match.Winner.LastName,
                Email = match.Winner.Email!
            } : null,
            BracketId = match.BracketId
        };
    }
}