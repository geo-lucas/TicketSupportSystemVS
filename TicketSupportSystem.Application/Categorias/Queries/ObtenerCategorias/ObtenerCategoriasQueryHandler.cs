using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Application.Categorias.DTOs;
using TicketSupportSystem.Infrastructure.Data;

namespace TicketSupportSystem.Application.Categorias.Queries.ObtenerCategorias
{
	public class ObtenerCategoriasQueryHandler : IRequestHandler<ObtenerCategoriasQuery, List<CategoriaDto>>
	{
		private readonly AppDbContext _context;
		private readonly IMapper _mapper;

		public ObtenerCategoriasQueryHandler(AppDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<List<CategoriaDto>> Handle(ObtenerCategoriasQuery request, CancellationToken cancellationToken)
		{
			var categorias = await _context.Categorias.ToListAsync(cancellationToken);

			return _mapper.Map<List<CategoriaDto>>(categorias);
		}
	}
}
