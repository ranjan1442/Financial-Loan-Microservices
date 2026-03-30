using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Infrastructure.Identity
{
	public class ApplicationRole : IdentityRole<Guid>
	{
		public string? Description { get; set; }
	}
}
