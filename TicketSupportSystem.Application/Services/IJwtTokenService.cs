using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicketSupportSystem.Application.Services
{
	public interface IJwtTokenService
	{
		string GenerateToken(int userId, string email, string nombre, string rol);
	}
}
