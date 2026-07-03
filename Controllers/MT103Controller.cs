using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/mt103")]
public class MT103Controller : ControllerBase
{
    private readonly MT103Parser _parser;
    private readonly Repository _repository;
    private readonly ILogger<MT103Controller> _logger;

    public MT103Controller(MT103Parser parser, Repository repository, ILogger<MT103Controller> logger)
    {
        _parser = parser;
        _repository = repository;
        _logger = logger;
    }

    
    // Takes an uploaded MT103 file, parses it, and stores it — or explains what went wrong.
    [HttpPost("upload")]
    [RequestSizeLimit(5_000_000)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            _logger.LogWarning("Upload called with no file");
            return BadRequest("No file uploaded.");
        }

        using var reader = new StreamReader(file.OpenReadStream());
        var content = await reader.ReadToEndAsync();

        try
        {
            var message = _parser.Parse(content);
            var id = _repository.Insert(message);
            _logger.LogInformation("Stored MT103 message {Id} with reference {Ref}", id, message.SendersReference);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, "Failed to parse MT103 file {FileName}", file.FileName);
            return UnprocessableEntity(new { error = ex.Message });
        }
    }

    // Fetches one message by id, or a 404 if it's not there.
    [HttpGet("{id:long}")]
    public IActionResult GetById(long id)
    {
        var message = _repository.GetById(id);
        return message is null ? NotFound() : Ok(message);
    }

    // Returns every message we've stored so far.
    [HttpGet]
    public IActionResult GetAll() => Ok(_repository.GetAll());
}