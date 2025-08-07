using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSupportSystem.Application.Auth.Commands.LoginUsuario
{
	public class LoginUsuarioCommand : IRequest<LoginResultDto>
	{
		public string Email { get; set; }
		public string Password { get; set; }
	}
}
