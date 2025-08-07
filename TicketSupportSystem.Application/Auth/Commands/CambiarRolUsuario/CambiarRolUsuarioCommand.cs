using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Domain.Enums;

namespace TicketSupportSystem.Application.Auth.Commands.CambiarRolUsuario
{
	public class CambiarRolUsuarioCommand : IRequest<Unit>
	{
		public int UsuarioId { get; set; }
		public RolUsuario NuevoRol { get; set; }

	}
}
