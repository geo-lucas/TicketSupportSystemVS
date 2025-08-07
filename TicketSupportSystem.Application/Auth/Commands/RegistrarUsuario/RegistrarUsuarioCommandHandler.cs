using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Domain.Entities;
using TicketSupportSystem.Infrastructure.Data;

namespace TicketSupportSystem.Application.Auth.Commands.RegistrarUsuario
{
	public class RegistrarUsuarioCommandHandler: IRequestHandler<RegistrarUsuarioCommand, int>
	{
		private readonly AppDbContext _context;

		public RegistrarUsuarioCommandHandler(AppDbContext context)
		{
			_context = context;
		}

		public async Task<int> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken)
		{
			if (await _context.Usuarios.AnyAsync(x => x.Email == request.Email, cancellationToken))
				throw new Exception("Ya existe el usuario con ese email");

			string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

			var usuario = new Usuario
			{ 
				Nombre = request.Nombre,
				Email = request.Email,
				ContrasenaHash = hashedPassword,
				Rol = Domain.Enums.RolUsuario.Usuario,
				Activo = true
			};

			await _context.Usuarios.AddAsync(usuario, cancellationToken);
			await _context.SaveChangesAsync(cancellationToken);

			return usuario.Id;
		}
	}
}
