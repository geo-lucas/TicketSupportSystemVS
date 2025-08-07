using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketSupportSystem.Application.Categorias.Commands.CrearCategoria;
using TicketSupportSystem.Application.Categorias.Queries.ObtenerCategorias;
using TicketSupportSystem.Domain.Enums;

namespace TicketSupportSystem.WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class CategoriasController : ControllerBase
	{
		private readonly IMediator _mediator;

		public CategoriasController(IMediator mediator)
		{
			_mediator = mediator;
		}
		[HttpPost]
		public async Task<IActionResult> Crear([FromBody] CrearCategoriaCommand command)
		{
			try
			{
				var categoria = await _mediator.Send(command);
				return Ok();
			}
			catch (Exception ex)
			{
				if (ex.Message.Contains("Ya existe registro con ese nombre"))
				{
					return Conflict(new { mensaje = ex.Message });
				
				}
				
				return BadRequest(new { mensaje = ex.Message });

			}
		}
		[HttpGet]
		[AllowAnonymous]
		public async Task<IActionResult> GetAll()
		{
			try
			{
				var categorias = await _mediator.Send(new ObtenerCategoriasQuery());
				return Ok(categorias);
			}
			catch (Exception ex)
			{
				return BadRequest(new { mensaje = ex.Message });
			}
		}

	}
}
