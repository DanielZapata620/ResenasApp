using API.Models.DTOs;
using API.Models.Entities;
using API.Repositories;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class AuthService
    {
        public AuthService(Repository<Usuario> repoUsuario, IMapper mapper, IConfiguration configuration)
        {
            RepoUsuario = repoUsuario;
            Mapper = mapper;
            Configuration = configuration;
        }

        public Repository<Usuario> RepoUsuario { get; }
        public IMapper Mapper { get; }
        public IConfiguration Configuration { get; }

        public LoginResponseDTO? Login(LoginDTO dto)
        {
            var usuario = RepoUsuario.Query()
                .FirstOrDefault(x => x.NombreUsuario == dto.Usuario && x.Contrasena == dto.Contrasena);

            if (usuario != null)
            {
                var claims = new List<Claim>() {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.NombreUsuario)
                };

                return new LoginResponseDTO
                {
                    Token = GenerarJWT(claims),
                    Usuario = Mapper.Map<UsuarioDTO>(usuario)
                };
            }

            return null;
        }

        public UsuarioDTO? Registrar(RegistroUsuarioDTO dto)
        {
            var existe = RepoUsuario.Query().Any(x => x.NombreUsuario == dto.NombreUsuario);
            if (existe)
                return null;

            var usuario = Mapper.Map<Usuario>(dto);
            RepoUsuario.Insert(usuario);

            return Mapper.Map<UsuarioDTO>(usuario);
        }

        public string GenerarJWT(List<Claim> claims)
        {
            var key = Configuration.GetValue<string>("Jwt:SecretKey");
            var tokenDescriptor = new JwtSecurityToken(

                issuer: Configuration.GetValue<string>("Jwt:Issuer"),
                audience: Configuration.GetValue<string>("Jwt:Audience"),
                expires: DateTime.UtcNow.AddMinutes(60),
                claims: claims,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? "")),
                    SecurityAlgorithms.HmacSha256Signature
                ));

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenDescriptor);
        }
    }
}
