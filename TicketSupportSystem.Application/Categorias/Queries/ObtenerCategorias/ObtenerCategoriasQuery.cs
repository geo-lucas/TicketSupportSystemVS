using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Application.Categorias.DTOs;

namespace TicketSupportSystem.Application.Categorias.Queries.ObtenerCategorias
{
	public class ObtenerCategoriasQuery : IRequest<List<CategoriaDto>>
	{
	}
}
