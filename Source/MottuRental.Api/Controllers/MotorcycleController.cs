using MediatR;
using Microsoft.AspNetCore.Mvc;
using MottuRental.Application.Commands.Motorcycles;
using MottuRental.Application.Queries.Motorcycles;

namespace MottuRental.Api.Controllers
{
    [ApiController]
    [Route("api/motorcycles")]
    public class MotorcycleController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMotorcycleCommand command)
        {
            var result = await mediator.Send(command);
            return CreatedAtAction(nameof(GetByPlate), new { plate = command.LicensePlate }, result);
        }

        [HttpGet("{plate}")]
        public async Task<IActionResult> GetByPlate(string plate)
        {
            var result = await mediator.Send(new GetMotorcycleByPlateQuery(plate));
            return result != null ? Ok(result) : NotFound();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlate(Guid id, [FromBody] UpdateMotorcyclePlateCommand command)
        {
            if (id != command.Id) return BadRequest("ID mismatch");

            await mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await mediator.Send(new DeleteMotorcycleCommand(id));
            return NoContent();
        }
    }
}