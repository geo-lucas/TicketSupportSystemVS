using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Application.Categorias.DTOs;
using TicketSupportSystem.Domain.Entities;
using TicketSupportSystem.Infrastructure.Data;

namespace TicketSupportSystem.Application.Categorias.Commands.CrearCategoria
{
	public class CrearCategoriaCommandHandler : IRequestHandler<CrearCategoriaCommand, CategoriaDto>
	{
		private readonly AppDbContext _context;
		private readonly IMapper _mapper;

		public CrearCategoriaCommandHandler(AppDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<CategoriaDto> Handle(CrearCategoriaCommand request, CancellationToken cancellationToken)
		{

			if (await _context.Categorias.AnyAsync(c => c.Nombre == request.Categoria.Nombre, cancellationToken))
			{
				throw new Exception("Ya existe registro con ese nombre");
			}

			var categoria = _mapper.Map<CategoriaTicket>(request.Categoria);
			
			await _context.Categorias.AddAsync(categoria, cancellationToken);	

			await _context.SaveChangesAsync(cancellationToken);

			return _mapper.Map<CategoriaDto>(categoria);
		}
	}
}
