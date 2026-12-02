using BowlingApi.DTO;
using BowlingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BowlingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly IGameService _gameService;

    public GamesController(IGameService gameService)
    {
        _gameService = gameService;
    }

    [HttpPost("start")]
    [ProducesResponseType(typeof(StartGameResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StartGameResponse>> StartGame(
        [FromBody] RegisterPlayersRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _gameService.StartGameAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetScoreboard), new { gameId = result.GameId }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid start game request",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpPost("{gameId:guid}/turns")]
    [ProducesResponseType(typeof(ScoreboardResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ScoreboardResponseDto>> RecordTurn(
        [FromRoute] Guid gameId,
        [FromBody] RecordTurnRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var scoreboard = await _gameService.RecordTurnAsync(gameId, request, cancellationToken);
            return Ok(scoreboard);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Resource not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid turn input",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Invalid game state",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }

    [HttpGet("{gameId:guid}/scoreboard")]
    [ProducesResponseType(typeof(ScoreboardResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ScoreboardResponseDto>> GetScoreboard(
        [FromRoute] Guid gameId,
        CancellationToken cancellationToken)
    {
        try
        {
            var scoreboard = await _gameService.GetScoreboardAsync(gameId, cancellationToken);
            return Ok(scoreboard);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Game not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }
}