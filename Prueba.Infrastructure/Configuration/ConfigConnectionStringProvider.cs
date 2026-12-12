using System;
using System.Configuration;

namespace Prueba.Infrastructure.Configuration
{
    public class ConfigConnectionStringProvider : IConnectionStringProvider
    {
        private readonly string _name;

        public ConfigConnectionStringProvider(string name = "UsuariosDb")
        {
            _name = name;
        }

        public string GetConnectionString()
        {
            var settings = ConfigurationManager.ConnectionStrings[_name];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new ConfigurationErrorsException($"Falta la cadena de conexión '{_name}' en el archivo de configuración.");
            return settings.ConnectionString;
        }
    }
}
