using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSupportSystem.Domain.Entities
{
	public class CategoriaTicket
	{
		public int Id { get; set; }
		public string Nombre { get; set; } = string.Empty;

		public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
	}
}
