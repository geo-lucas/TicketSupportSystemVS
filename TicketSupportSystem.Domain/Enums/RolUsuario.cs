using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSupportSystem.Domain.Enums
{
	public enum RolUsuario
	{
		Usuario = 0,
		Soporte = 1,
		Admin = 2
	}

	public static class RolesConfig
	{
		public const string Admin = "Admin";
	}



}
