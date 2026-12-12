using Prueba.Contracts;
using Prueba.Domain.Entities;

namespace Prueba.Services.Mapping
{
    internal static class UsuarioMapper
    {
        public static UsuarioDto ToDto(Usuario u)
        {
            if (u == null) return null;
            return new UsuarioDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                FechaNacimiento = u.FechaNacimiento,
                Sexo = u.Sexo.ToString()
            };
        }

        public static Usuario ToEntity(UsuarioDto dto)
        {
            if (dto == null) return null;
            return new Usuario
            {
                Id = dto.Id,
                Nombre = dto.Nombre,
                FechaNacimiento = dto.FechaNacimiento,
                Sexo = string.IsNullOrEmpty(dto.Sexo) ? '\0' : dto.Sexo[0]
            };
        }
    }
}
