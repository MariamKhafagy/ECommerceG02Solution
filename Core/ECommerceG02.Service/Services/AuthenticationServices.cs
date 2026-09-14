using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Domain.Exceptions;
using ECommerceG02.Domain.Models.Identity;
using ECommerceG02.Shared.Dtos.IdentityDto_s;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Service.Services
{
    public class AuthenticationServices(UserManager <ApplicationUser> userManager) : IAuthenticationServices
    {
        public async Task<UserDto> LoginAsync(LoginDto dto)
        {
           var User=await userManager.FindByEmailAsync(dto.Email) ?? throw new UserNotFoundException(dto.Email);

            var IsPasswordValid = await userManager.CheckPasswordAsync(User, dto.Password);
            if (IsPasswordValid)
            {
                return new UserDto()
                {
                    Email = User.Email,
                    DisplayName = User.DisplayName,
                    Token = "Token -TODO"
                };
            }
            else
            {
                throw new UnAuthorizedException();
            }
        }


        public async Task<UserDto> RegisterAsync(RegisterDto dto)
        {
            var User = new ApplicationUser()
            { 
              DisplayName=dto.DispalyName,
              Email = dto.Email,
              PhoneNumber = dto.PhoneNumber,
              UserName= dto.UserName,
            };
            var Result = await userManager.CreateAsync(User, dto.Password);
            if (Result.Succeeded)
            {
                return new UserDto()
                {
                    Email = User.Email,
                    DisplayName = User.DisplayName,
                    Token = "Token -TODO"

                };
            }
            else
            { 
              //Validation
              var Errors=Result.Errors.Select(E=>E.Description).ToList();
            }
        }
    }
}
