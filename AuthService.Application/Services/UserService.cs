using System;
using System.Collections.Generic;
using System.Text;
using AuthService.Application.DTO;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using Microsoft.Extensions.Configuration;

namespace AuthService.Application.Services
{
	public class UserService:IUserService
	{
		private readonly IUserRepository _userRepository;
		private readonly IConfiguration _configuration;
		public UserService(IUserRepository userRepository, IConfiguration configuration)
		{
			_userRepository = userRepository;
			_configuration = configuration;
		}

		public async Task<bool> RegisterAsync(RegisterDTO dto)
		{
			if (await _userRepository.FindByEmailAsync(dto.Email) != null)
				return false;
			var user = new User
			{
				Id = Guid.NewGuid(),
				UserName = dto.UserName,
				Email = dto.Email,
				PhoneNumber = dto.PhoneNumber,
				FullName = dto.FullName,
				CreatedAt = DateTime.UtcNow,
				IsActive = true,
				IsEmailConfirmed = false
			};
			var created = await _userRepository.CreateUserAsync(user, dto.Password);
			if (!created)
				return false;
			await _userRepository.AddUserToRoleAsync(user, "Customer");
			return true;
		}
	}
}
