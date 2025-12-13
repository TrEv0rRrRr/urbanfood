using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.Mime;
using urbanfood.API.Logistics.Domain.Model.Queries;
using urbanfood.API.Logistics.Domain.Services;
using urbanfood.API.Logistics.Interfaces.REST.Resources;
using urbanfood.API.Logistics.Interfaces.REST.Transform;

namespace urbanfood.API.Logistics.Interfaces.REST
{
    /// <summary>
    /// The riders controller
    /// </summary>
    /// <remarks>Author: Valentino Solis</remarks>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerTag("Available Rider endpoints")]
    public class RidersController(IRiderCommandService cService, IRiderQueryService qService) : ControllerBase
    {
        /// <summary>
        /// Get rider by id
        /// </summary>
        /// <param name="riderId">The rider's id</param>
        /// <returns>The <see cref="RiderResource"/></returns>
        [HttpGet("{riderId:int}")]
        [SwaggerOperation("Get a rider", "Get a rider by its id", OperationId = "GetRiderById")]
        [SwaggerResponse(200, "The rider was found", typeof(RiderResource))]
        [SwaggerResponse(404, "Rider not found")]
        public async Task<IActionResult> GetRiderById([FromRoute] int riderId)
        {
            var getRiderById = new GetRiderByIdQuery(riderId);
            var rider = await qService.Handle(getRiderById);
            if (rider is null) return NotFound();
            var resource = RiderResourceFromEntityAssembler.ToResourceFromEntity(rider);
            return Ok(resource);
        }

        /// <summary>
        /// Create a new rider
        /// </summary>
        /// <param name="resource">The <see cref="CreateRiderResource"/></param>
        /// <returns>The <see cref="RiderResource"/> created, or a bad request if the rider could not be created</returns>
        [HttpPost]
        [SwaggerOperation("Create a rider", "Create a new rider", OperationId = "CreateRider")]
        [SwaggerResponse(201, "The rider was created!", typeof(RiderResource))]
        [SwaggerResponse(400, "Bad request")]
        public async Task<IActionResult> CreateRider([FromBody] CreateRiderResource resource)
        {
            var createRiderCommand = CreateRiderCommandFromResourceAssembler.ToCommandFromResource(resource);

            var rider = await cService.Handle(createRiderCommand);

            if (rider is null) return BadRequest();

            var riderResource = RiderResourceFromEntityAssembler.ToResourceFromEntity(rider);
            return StatusCode(StatusCodes.Status201Created, riderResource);
        }
    }
}