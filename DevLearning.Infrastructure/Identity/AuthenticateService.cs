//using DevLearning.Domain.Account;
//using DevLearning.Infrastructure.Context;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Security.Cryptography;
//using System.Text;

//namespace DevLearning.Infrastructure.Identity
//{
//    public class AuthenticateService : IAuthenticate
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly IConfiguration _configuration;

//        public AuthenticateService(ApplicationDbContext context, IConfiguration configuration)
//        {
//            _context = context;
//            _configuration = configuration;
//        }


//        public async Task<bool> Authenticate(string email, string password)
//        {
//            var user = await _context.Users.Where(x => x.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();

//            if (user == null) return false;

//            var hmac = new HMACSHA256(user.PasswordSalt);
//            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

//            for (int x = 0; x < computedHash.Length; x++)
//            {
//                if (computedHash[x] != user.PasswordHash[x]) return false;
//            }

//            return true;
//        }

//        public async Task<bool> UserExists(string email)
//        {
//            var user = await _context.Users.Where(x => x.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();

//            if (user == null) return false;

//            return true;
//        }

//        public string GenerateToken(int id, string email)
//        {

//            var claims = new[]
//            {
//                new Claim("email", email),
//                new Claim("sapo", "qualquer sapo"),
//                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//            };

//            var privateKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!));

//            var credentials = new SigningCredentials(privateKey, SecurityAlgorithms.HmacSha256);

//            var expiration = DateTime.UtcNow.AddMinutes(10);

//            JwtSecurityToken token = new JwtSecurityToken(
//                issuer: _configuration["Jwt:Issuer"],
//                audience: _configuration["Jwt:Audience"],
//                claims: claims,
//                expires: expiration,
//                signingCredentials: credentials
//                );

//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }
//    }
//}
