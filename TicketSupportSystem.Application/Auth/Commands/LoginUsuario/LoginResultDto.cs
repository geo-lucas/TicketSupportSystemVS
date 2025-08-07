using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSupportSystem.Application.Auth.Commands.LoginUsuario
{
	public class LoginResultDto
	{
		public string Token { get; set; }
		public string Nombre { get; set; }
		public string Rol { get; set; }
	}
}
