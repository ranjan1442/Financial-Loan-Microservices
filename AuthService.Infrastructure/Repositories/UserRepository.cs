using System;
using System.Collections.Generic;
using System.Text;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Identity;
using AuthService.Infrastructure.Persistance;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Infrastructure.Repositories
{
	public class UserRepository:IUserRepository
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly UserDbContext _dbContext;

		public UserRepository(UserManager<ApplicationUser> userManager, UserDbContext dbContext)
		{
			_userManager = userManager;
			_dbContext = dbContext;

		}

		private User MapToDomain(ApplicationUser appUser)
		{
			if (appUser == null) return null!;
			return new User
			{
				Id = appUser.Id,
				Email = appUser.Email,
				FullName = appUser.FullName,
				PhoneNumber = appUser.PhoneNumber,
				ProfilePhotoUrl = appUser.ProfilePhotoUrl,
				IsActive = appUser.IsActive,
				CreatedAt = appUser.CreatedAt,
				IsEmailConfirmed = appUser.EmailConfirmed
			};
		}
		private ApplicationUser MapToApplicationUser(User user)
		{
			return new ApplicationUser
			{
				Id = user.Id,
				UserName = user.UserName,
				Email = user.Email,
				FullName = user.FullName,
				PhoneNumber = user.PhoneNumber,
				ProfilePhotoUrl = user.ProfilePhotoUrl,
				IsActive = user.IsActive,
				CreatedAt = user.CreatedAt,
				EmailConfirmed = user.IsEmailConfirmed
			};
		}

		public async Task<User> FindByEmailAsync(string email)
		{
			var appUser = await _userManager.FindByEmailAsync(email);
			if (appUser == null)
				return null;
			return MapToDomain(appUser);
		}

		public async Task<User?> FindByIdAsync(Guid id)
		{
			var appUser = await _userManager.FindByIdAsync(id.ToString());
			if (appUser == null)
				return null;
			return MapToDomain(appUser);
		}

		public async Task<bool> CreateUserAsync(User user, string password)
		{
			var appUser = MapToApplicationUser(user);
			var result = await _userManager.CreateAsync(appUser, password);
			return result.Succeeded;

		}

		public async Task<bool> CheckPasswordAsync(User user, string password)
		{
			var appUser = await _userManager.FindByIdAsync(user.Id.ToString());
			if (appUser == null)
				return false;
			return await _userManager.CheckPasswordAsync(appUser, password);
		}

		public async Task<bool> UpdateUserAsync(User user)
		{
			var appUser = await _userManager.FindByIdAsync(user.Id.ToString());
			if (appUser == null)
				return false;
			
			var result = await _userManager.UpdateAsync(appUser);
			return result.Succeeded;
		}


		public async Task<IList<string>> GetUserRolesAsync(User user)
		{
			var appUser = await _userManager.FindByIdAsync(user.Id.ToString());
			if (appUser == null)
				return new List<string>();


			return await _userManager.GetRolesAsync(appUser);
		}

		public async Task<bool> AddUserToRoleAsync(User user, string role)
		{
			var appUser = await _userManager.FindByIdAsync(user.Id.ToString());
			if (appUser == null)
				return false;

			var result = await _userManager.AddToRoleAsync(appUser, role);
			return result.Succeeded;
		}

		public async Task<bool> ChangePasswordAsync(User user, string currentPassword, string newPassword)
		{
			var appUser = await _userManager.FindByIdAsync(user.Id.ToString());
			if (appUser == null)
				return false;
			var result = await _userManager.ChangePasswordAsync(appUser, currentPassword, newPassword);
			return result.Succeeded;
		}
	}
}
