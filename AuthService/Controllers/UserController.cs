using System.Net;
using AuthService.Application.DTO;
using AuthService.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AuthService.Api.DTOs;

namespace AuthService.Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserController : ControllerBase
	{
		private readonly IUserService _userService;
		public UserController(IUserService userService)
		{
			_userService = userService;
		}



		[HttpPost("register")]
		[ProducesResponseType(typeof(ApiResponse<string>), (int)HttpStatusCode.OK)]
		[ProducesResponseType(typeof(ApiResponse<string>), (int)HttpStatusCode.BadRequest)]
		public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
		{
			try
			{
				var result = await _userService.RegisterAsync(dto);
				if (!result)
					return BadRequest(ApiResponse<string>.FailResponse("Registration failed. Email or username might already exist."));
				return Ok(ApiResponse<string>.SuccessResponse("User registered successfully."));
			}
			catch (Exception ex)
			{
				return StatusCode(500, ApiResponse<string>.FailResponse("Error during registration.", new List<string> { ex.Message }));
			}
		}


	}
}
