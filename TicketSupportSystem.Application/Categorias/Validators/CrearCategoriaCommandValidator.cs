using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Application.Categorias.Commands.CrearCategoria;

namespace TicketSupportSystem.Application.Categorias.Validators
{
	public class CrearCategoriaCommandValidator : AbstractValidator<CrearCategoriaCommand>
	{
		public CrearCategoriaCommandValidator()
		{
			RuleFor(x => x.Categoria.Nombre).NotEmpty().MaximumLength(100);
		}
	}
}
