using Books.Application.Queries.Country;
using Books.Infrastructure.Commands.Country;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Books.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountryController(IMediator _mediatr):ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCountryById([FromRoute] int id)
    {
        return Ok(await _mediatr.Send(new GetCountryByIdQuery(id)));
    }
    [HttpPost]
    public async Task<IActionResult> AddCountry([FromBody] string name)
    {
        return Ok(await _mediatr.Send(new CreateCountryCommand(name)));
    }

}
