using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSupportSystem.Domain.Entities
{
	public class Comentario
	{
		public int Id { get; set; }
		public int TicketId { get; set; }
		public Ticket Ticket { get; set; }
		public int UsuarioId { get; set; }
		public Usuario Usuario { get; set; }
		public string Mensaje { get; set; } = string.Empty;
		public DateTime Fecha { get; set; } = DateTime.UtcNow;
	}
}
