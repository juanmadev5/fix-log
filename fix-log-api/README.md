# Configuración local de la API

Creá una base PostgreSQL llamada `fixlog` y configurá sus credenciales en el siguiente archivo.

Creá `fix-log-api/src/Api/appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=fixlog;Username=postgres;Password=<password>"
  },
  "RunMigrations": true,
  "UseHttpsRedirection": false,
  "CorsSettings": {
    "AllowedOrigins": ["http://localhost:3000"]
  }
}
```

Y `fix-log-api/src/Api/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "JwtSettings": {
    "Secret": "<clave_secreta_de_al_menos_32_caracteres>",
    "Issuer": "fix-log-api",
    "Audience": "fix-log-api-clients",
    "ExpiryMinutes": 60
  },
  "BcryptSettings": {
    "WorkFactor": 12
  },
  "CorsSettings": {
    "AllowedOrigins": []
  }
}
```

> El `Secret` debe tener al menos 32 caracteres. En producción se configura vía variables de entorno, nunca hardcodeado en el archivo.

```bash
# Desde fix-log-api/
dotnet run --project src/Api
```

## Pruebas

Con Docker en ejecución, usá `dotnet test fix-log-api.slnx`. La prueba de integración crea su propia base PostgreSQL y aplica el esquema con DbUp.
