using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Domain.Entities;

namespace TicketSupportSystem.Infrastructure.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
			
		}

		public DbSet<Usuario> Usuarios { get; set; }
		public DbSet<Ticket> Tickets { get; set; }
		public DbSet<CategoriaTicket> Categorias { get; set; }
		public DbSet<Comentario> Comentarios { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			//Relaciones entre entidades

			//Usuario-tickets

			modelBuilder.Entity<Usuario>()
				.HasMany(u => u.TicketsCreados)
				.WithOne(t => t.UsuarioCreador)
				.HasForeignKey(t => t.UsuarioCreadorId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Usuario>()
				.HasMany(u => u.TicketsAsignados)
				.WithOne(t => t.AsignadoA)
				.HasForeignKey(t => t.AsignadoAId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Usuario>()
				.HasMany(u => u.Comentarios)
				.WithOne(t => t.Usuario)
				.HasForeignKey(t => t.UsuarioId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Ticket>()
				.HasMany(t=>t.Comentarios)
				.WithOne(t => t.Ticket)
				.HasForeignKey(c=>c.TicketId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<CategoriaTicket>()
				.HasMany(c => c.Tickets)
				.WithOne(t => t.Categoria)
				.HasForeignKey(t => t.CategoriaTicketId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Usuario>().Property(u => u.Rol).HasConversion<int>();
			modelBuilder.Entity<Ticket>().Property(u => u.Estado).HasConversion<int>();
			modelBuilder.Entity<Ticket>().Property(u => u.Prioridad).HasConversion<int>();


		}




	}
}
