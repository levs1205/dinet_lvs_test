using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using Dinet.Orders.Application.Orders.Commands.CreateOrder;
using Dinet.Orders.Application.Orders.Commands.UpdateOrder;
using Dinet.Orders.Application.Orders.Commands.DeleteOrder;
using Dinet.Orders.Application.Orders.Queries.GetOrderById;
using Dinet.Orders.Application.Orders.Queries.GetOrdersPaged;
using Dinet.Orders.Application.Orders.DTOs;
using Dinet.Orders.Application.Common.Models;

namespace Dinet.Orders.Web.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Obtiene una orden por su ID
        /// </summary>
        /// <param name="id">ID de la orden</param>
        /// <returns>Orden encontrada</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OrderDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetOrderByIdQuery(id));

            if (!result.IsSuccess)
            {
                return NotFound(new { message = result.Errors?.FirstOrDefault() });
            }

            return Ok(result.Value);
        }

        /// <summary>
        /// Obtiene una lista paginada de órdenes con filtros opcionales
        /// </summary>
        /// <param name="pageNumber">Número de página (por defecto 1)</param>
        /// <param name="pageSize">Tamaño de página (por defecto 10)</param>
        /// <param name="customer">Filtro por cliente (opcional)</param>
        /// <param name="startDate">Fecha de inicio para filtro (opcional)</param>
        /// <param name="endDate">Fecha de fin para filtro (opcional)</param>
        /// <returns>Lista paginada de órdenes</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<OrderListDto>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? customer = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            var result = await _mediator.Send(new GetOrdersPagedQuery(pageNumber, pageSize, customer, startDate, endDate));

            if (!result.IsSuccess)
            {
                return StatusCode(500, new { message = result.Errors?.FirstOrDefault() });
            }

            return Ok(result.Value);
        }

        /// <summary>
        /// Crea una nueva orden
        /// </summary>
        /// <param name="createOrdenDto">Datos de la orden a crear</param>
        /// <returns>Orden creada</returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Vendedor")]
        [ProducesResponseType(typeof(OrderDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto createOrderDto)
        {
            var result = await _mediator.Send(new CreateOrderCommand(createOrderDto));

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.Errors?.FirstOrDefault() });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        /// <summary>
        /// Actualiza una orden existente
        /// </summary>
        /// <param name="id">ID de la orden a actualizar</param>
        /// <param name="updateOrdenDto">Datos actualizados de la orden</param>
        /// <returns>Orden actualizada</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(OrderDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto updateOrderDto)
        {
            var result = await _mediator.Send(new UpdateOrderCommand(id, updateOrderDto));

            if (!result.IsSuccess)
            {
                var error = result.Errors?.FirstOrDefault();
                if (error?.Contains("no encontrada") == true)
                {
                    return NotFound(new { message = error });
                }
                return BadRequest(new { message = error });
            }

            return Ok(result.Value);
        }

        /// <summary>
        /// Elimina una orden
        /// </summary>
        /// <param name="id">ID de la orden a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteOrderCommand(id));

            if (!result.IsSuccess)
            {
                var error = result.Errors?.FirstOrDefault();
                if (error?.Contains("no encontrada") == true)
                {
                    return NotFound(new { message = error });
                }
                return StatusCode(500, new { message = error });
            }

            return NoContent();
        }
    }
}