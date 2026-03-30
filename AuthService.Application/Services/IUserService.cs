using System;
using System.Collections.Generic;
using System.Text;
using AuthService.Application.DTO;

namespace AuthService.Application.Services
{
	public interface IUserService
	{
		Task<bool> RegisterAsync(RegisterDTO dto);
	}
}
