# Observatorio Astronómico — Cliente Web (Front-end)

Aplicación web MVC que consume la [API del sistema de gestión de préstamos del Observatorio Astronómico](https://github.com/facudide/observatorioAstronomico-back), permitiendo a socios, coordinadores y administradores interactuar con el sistema desde el navegador.

## Descripción

Interfaz web que permite iniciar sesión según el rol del usuario (Administrador, Coordinador o Socio) y operar sobre el sistema: gestionar equipamiento, dar de alta préstamos de equipos a socios para observar objetos celestes específicos, consultar el historial de préstamos, y procesar devoluciones.

## Arquitectura

- Proyecto **ASP.NET Core MVC** (Razor Views)
- Comunicación con la API del backend mediante `HttpClient`, usando un cliente HTTP auxiliar centralizado
- Autenticación basada en el token JWT recibido del backend, almacenado en la sesión del usuario
- Filtros de autorización por rol (`SoloAdminFilter`, `SoloCoordinadorFilter`, etc.) que restringen el acceso a acciones según el rol del usuario logueado

## Funcionalidades principales

- Login con distintos roles (Administrador / Coordinador / Socio)
- Gestión de equipamiento: telescopios, monturas, cámaras y oculares
- Gestión de usuarios: alta de nuevos usuarios, listado de socios
- Alta de préstamos, asociando equipo, socio y objeto celeste a observar
- Consulta de préstamos por socio y por coordinador, con auditorías y devolución de equipos
- Ranking de objetos celestes más observados por los socios
- Visualización del resultado de la evaluación de idoneidad del equipo (generada por IA en el backend)

## Tecnologías

- C# / ASP.NET Core MVC
- Razor Views
- Newtonsoft.Json
- Consumo de API REST propia (backend en .NET)

## Configuración local

El proyecto usa un `appsettings.json` con la URL base de la API:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ApiSettings": {
    "BaseUrl": "http://stellarmindsappback.somee.com/api/"
  }
}
```

Para correr contra el backend en forma local, reemplazar `BaseUrl` por la dirección del backend corriendo en tu máquina (por ejemplo `http://localhost:5109/api/`).

## Capturas

### Login
![Login](screenshots/01-login.png)

### Gestión de equipos
Inventario completo de telescopios, monturas, cámaras y oculares del club.
![Gestión de equipos](screenshots/07-gestion-equipos.png)

### Alta de préstamo
El coordinador registra un préstamo asociando socio, telescopio, montura y (opcionalmente) cámara u ocular.
![Alta de préstamo](screenshots/02-alta-prestamo.png)

### Crear observación con evaluación de IA
Al crear una observación, el sistema consulta a Gemini para evaluar si el equipo prestado es adecuado para el objeto celeste elegido, devolviendo un indicador (Ideal / Adecuado / No recomendable) con una explicación.
![Crear observación](screenshots/05-crear-observacion.png)

### Préstamos por coordinador
Historial de préstamos gestionados por cada coordinador, con acceso a las auditorías de cada uno.
![Préstamos por coordinador](screenshots/09-prestamos-por-coordinador.png)

### Ranking de objetos celestes
Los objetos celestes más observados por los socios del club.
![Ranking de objetos celestes](screenshots/06-ranking-objetos-celestes.png)

## Backend relacionado

Este proyecto depende del [backend del Observatorio Astronómico](https://github.com/facudide/observatorioAstronomico-back) para funcionar — ver ese repositorio para la lógica de negocio, autenticación y persistencia de datos.

## Autores

- [Facundo Dide](https://github.com/facudide)
- [Germán Soto](https://github.com/german-sv)

Proyecto desarrollado en equipo como obligatorio de la materia Programación 3, Universidad ORT Uruguay.
