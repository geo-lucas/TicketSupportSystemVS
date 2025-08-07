using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketSupportSystem.Application.Categorias.DTOs;
using TicketSupportSystem.Domain.Entities;

namespace TicketSupportSystem.Application.Profiles
{
	public class MappingProfile : Profile
	{
		public MappingProfile() {

			CreateMap<CategoriaTicket, CategoriaDto>();

			CreateMap<CrearCategoriaDto, CategoriaTicket>();

		}
	}
}
