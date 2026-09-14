using ECommerceG02.Shared.Dtos.IdentityDto_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceG02.Abstruction.IServices
{
    public interface IAuthenticationServices
    {
        //Login
        //Take email,Password Then Return Token ,Email,DisplayName
        Task<UserDto> LoginAsync(LoginDto dto);
        //Register
        //Take Email,Password,UserName, DisplayName,PhoneNumber
        //Return Token,Email,Display 
        Task<UserDto>RegisterAsync(RegisterDto dto);
    }
}
