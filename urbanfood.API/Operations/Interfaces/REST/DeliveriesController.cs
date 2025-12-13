using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.Mime;
using urbanfood.API.Operations.Domain.Services;
using urbanfood.API.Operations.Interfaces.REST.Resources;
using urbanfood.API.Operations.Interfaces.REST.Transform;

namespace urbanfood.API.Operations.Interfaces.REST
{
    [ApiController]
    [Route("api/v1/riders/{riderId}/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    [SwaggerTag("Available Delivery Endpoints")]
    public class DeliveriesController(IDeliveryCommandService service) : ControllerBase
    {
        [HttpPost]
        [SwaggerOperation("Create a Delivery", "Create a new delivery", OperationId = "CreateDelivery")]
        [SwaggerResponse(201, "The delivery was created", typeof(DeliveryResource))]
        [SwaggerResponse(400, "Bad request")]
        public async Task<IActionResult> CreateDelivery([FromRoute] int riderId, [FromBody] CreateDeliveryResource resource)
        {
            var createDeliveryCommand = CreateDeliveryCommandFromResourceAssembler.ToCommandFromResource(resource, riderId);
            var delivery = await service.Handle(createDeliveryCommand);
            if (delivery is null) return BadRequest();
            var deliveryResource = DeliveryResourceFromEntityAssembler.ToResourceFromEntity(delivery);
            return StatusCode(StatusCodes.Status201Created, deliveryResource);
        }
    }
}