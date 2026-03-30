using System;
using System.Collections.Generic;
using System.Text;

namespace AuthService.Domain.Entities
{
	public class User
	{
		public Guid Id { get; set; }
		public string? UserName { get; set; }
		public bool IsActive { get; set; }
		public DateTime CreatedAt { get; set; }
		public string? FullName { get; set; }
		public string? Email { get; set; } = null!;
		public string? PhoneNumber { get; set; }
		public string? ProfilePhotoUrl { get; set; }
		public bool IsEmailConfirmed { get; set; }

	}
}
