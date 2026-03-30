using AuthService.Application.Services;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Identity;
using AuthService.Infrastructure.Persistance;
using AuthService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AuthService
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddControllers()
			.AddJsonOptions(options =>
			{
				options.JsonSerializerOptions.PropertyNamingPolicy = null;
			});
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			builder.Services.AddDbContext<UserDbContext>(options =>
				options.UseSqlServer(builder.Configuration.GetConnectionString("UserDbConnection")));

			builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
				.AddEntityFrameworkStores<UserDbContext>();
				//.AddDefaultTokenProviders();

			builder.Services.AddScoped<IUserRepository, UserRepository>();
			builder.Services.AddScoped<IUserService, AuthService.Application.Services.UserService>();

			var app = builder.Build();

			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}
			app.UseHttpsRedirection();
			app.UseAuthentication();
			app.UseAuthorization();
			app.MapControllers();
			app.Run();
		}
	}
}
