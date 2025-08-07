using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Infrastructure.Data;

namespace TicketSupportSystem.Application.Auth.Commands.CambiarRolUsuario
{
	public class CambiarRolUsuarioCommandHandler : IRequestHandler<CambiarRolUsuarioCommand, Unit>
	{
		private readonly AppDbContext _context;

		public CambiarRolUsuarioCommandHandler(AppDbContext context)
		{
			_context = context;
		}

		public async Task<Unit> Handle(CambiarRolUsuarioCommand request, CancellationToken cancellationToken)
		{

			var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == request.UsuarioId);

			if (usuario == null)
				throw new Exception("Usuario no encontrado");


			if (usuario.Rol != request.NuevoRol)
			{ 
				usuario.Rol = request.NuevoRol;
				await _context.SaveChangesAsync(cancellationToken);
			}

			return Unit.Value;
		}
	}
}
