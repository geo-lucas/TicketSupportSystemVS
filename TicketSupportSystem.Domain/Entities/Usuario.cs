using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Domain.Enums;

namespace TicketSupportSystem.Domain.Entities
{
	public class Usuario
	{
		public int Id { get; set; }
		public string Nombre { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty ;
		public string ContrasenaHash { get; set; } = string.Empty;
		public bool Activo { get; set; } = true;

		public RolUsuario Rol { get; set; } = RolUsuario.Usuario;

		public ICollection<Ticket> TicketsCreados { get; set; } = new List<Ticket>();
		public ICollection<Ticket> TicketsAsignados { get; set; } = new List<Ticket>();
		public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
	}
}
