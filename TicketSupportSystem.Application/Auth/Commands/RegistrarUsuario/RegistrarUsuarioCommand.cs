using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSupportSystem.Application.Auth.Commands.RegistrarUsuario
{
	public class RegistrarUsuarioCommand: IRequest<int>
	{
		public string Nombre { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }
	}
}
