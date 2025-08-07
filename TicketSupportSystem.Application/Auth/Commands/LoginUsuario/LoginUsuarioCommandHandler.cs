using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Application.Services;
using TicketSupportSystem.Infrastructure.Data;

namespace TicketSupportSystem.Application.Auth.Commands.LoginUsuario
{
	public class LoginUsuarioCommandHandler : IRequestHandler<LoginUsuarioCommand, LoginResultDto>
	{
		private readonly AppDbContext _context;
		private readonly IJwtTokenService _jwtToken;

		public LoginUsuarioCommandHandler(AppDbContext context, IJwtTokenService jwtToken)
		{
			_context = context;
			_jwtToken = jwtToken;
		}
		public async Task<LoginResultDto> Handle(LoginUsuarioCommand request, CancellationToken cancellationToken)
		{
			var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

			if (usuario == null || !usuario.Activo) {
				throw new Exception("Usuario no existe o inactivo");
			}

			if(!BCrypt.Net.BCrypt.Verify(request.Password, usuario.ContrasenaHash))
				throw new Exception("Contrasena incorrecta");

			var token = _jwtToken.GenerateToken(usuario.Id, usuario.Email, usuario.Nombre, usuario.Rol.ToString());

			return new LoginResultDto { 
				Token = token,
				Nombre = usuario.Nombre,
				Rol = usuario.Rol.ToString()
			};
			

		}
	}
}
