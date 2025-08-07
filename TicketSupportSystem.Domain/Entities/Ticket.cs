using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Domain.Enums;

namespace TicketSupportSystem.Domain.Entities
{
	public class Ticket
	{
		public int Id { get; set; }
		public string Titulo { get; set; }
		public string Descripcion { get; set; }
		public DateTime FechaCreacion { get; set; }
		public DateTime? FechaCierre { get; set; }
		public int UsuarioCreadorId { get; set; }
		public Usuario UsuarioCreador { get; set; }
		public int? AsignadoAId { get; set; }
		public Usuario? AsignadoA { get; set; }

		public int CategoriaTicketId { get; set; }
		public CategoriaTicket Categoria { get; set; }

		public EstadoTicket	Estado{ get; set; } = EstadoTicket.Abierto;
		public PrioridadTicket Prioridad { get; set; } = PrioridadTicket.Normal;

		public ICollection<Comentario> Comentarios { get; set; }

	}
}
