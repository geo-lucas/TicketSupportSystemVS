using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Application.Categorias.DTOs;

namespace TicketSupportSystem.Application.Categorias.Commands.CrearCategoria
{
	public class CrearCategoriaCommand : IRequest<CategoriaDto>
	{
		//public string Nombre { get; set; }
		public CrearCategoriaDto Categoria { get; set; }
	}
}
