using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LearningRoadmap.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace LearningRoadmap.API.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _config;
        public JwtHelper (IConfiguration config)
        {
            _config = config;
        }

        public string GenerateAccesToken(User user, string roleName)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var secretKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));

            return null;
        }

    }
}
