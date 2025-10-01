# 📌 API Clubes – .NET 8 Web API

Este proyecto implementa una **API RESTful en .NET 8** para gestionar **Clubes**, **Dirigentes** y **Socios**, utilizando **ADO.NET**, **JWT Authentication**, **Swagger**, **DTOs** y **AutoMapper**.

---

## 🚀 Requisitos

- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- SQL Server (puede ser LocalDB que viene con Visual Studio)

---

## ⚙️ Instalación y configuración

### 1. Clonar el repositorio

```sh
git clone <URL_DEL_REPOSITORIO>
cd ClubesAPI
```

### 2. Configurar base de datos

- Abrir SQL Server Management Studio (SSMS) o Visual Studio → Server Explorer.
- Ejecutar el script `schema_clubes.sql` (incluido en el proyecto).
- Este script crea las tablas Club, Dirigente y Socio con sus relaciones.

### 3. Connection String

En `appsettings.json`, configurar la conexión a tu SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ClubesDB;Trusted_Connection=True;"
},
"Jwt": {
  "Key": "ClaveSuperSecreta123456!",
  "Issuer": "MiApi",
  "Audience": "MiApiUsers",
  "Minutes": 60
}
```

⚠️ Cambiar la cadena de conexión según tu entorno.

### 4. Restaurar paquetes

```sh
dotnet restore
```

### 5. Ejecutar la API

```sh
dotnet run
```

La API estará disponible en:

- Swagger UI → https://localhost:5001/swagger
- API Base URL → https://localhost:5001/api

---

## 🔑 Autenticación JWT

Para crear o actualizar recursos, se necesita un token JWT.

### 1. Obtener token

- Endpoint: `POST /api/auth/login`
- Body:

```json
{
  "username": "admin",
  "password": "Admin123!"
}
```

- Respuesta:

```json
{
  "token": "<JWT_TOKEN>",
  "expiration": "2025-10-01T18:00:00Z"
}
```

### 2. Usar token en Swagger o Postman

En Swagger, presionar el botón Authorize y pegar:

```
Bearer <JWT_TOKEN>
```

---

## 📚 Endpoints principales

### 🔹 Clubes
- `GET /api/clubes` → lista todos
- `GET /api/clubes/{id}` → obtiene uno por id
- `POST /api/clubes` → crea (requiere token)
- `PUT /api/clubes/{id}` → actualiza (requiere token)
- `DELETE /api/clubes/{id}` → elimina (requiere token)

### 🔹 Dirigentes
- `GET /api/dirigentes`
- `GET /api/dirigentes/{id}`
- `POST /api/dirigentes` (requiere token)
- `PUT /api/dirigentes/{id}` (requiere token)
- `DELETE /api/dirigentes/{id}` (requiere token)

### 🔹 Socios
- `GET /api/socios`
- `GET /api/socios/{id}`
- `POST /api/socios` (requiere token)
- `PUT /api/socios/{id}` (requiere token)
- `DELETE /api/socios/{id}` (requiere token)

---

## ✅ Validaciones implementadas

- DNI único en Socios y Dirigentes.
- CantidadSocios, CantidadTitulos, CantidadAsistencias ≥ 0.
- FechaFundacion de un club no puede ser futura.
- FechaAsociado de un socio debe ser posterior a su FechaNacimiento.
- ClubId debe existir antes de asignarlo a un socio o dirigente.

---

## 🛠️ Tecnologías usadas

- .NET 8 Web API
- ADO.NET (SqlClient)
- Swagger
- JWT Authentication
- DTOs + AutoMapper

---

## 👨‍💻 Ejemplo rápido en Postman

- `POST /api/auth/login` → obtener token.
- `GET /api/clubes` → listado sin token (público).
- `POST /api/clubes` → crear club (requiere token en Authorization Header).

---

## 📌 Notas

- En este TP se usó borrado físico con DELETE.
- Como mejora opcional, se puede implementar borrado lógico agregando columna IsActive.
- También se pueden agregar paginación y filtros (`?q=`, `?page=`, `?pageSize=`).
- Para reglas más avanzadas, se recomienda usar FluentValidation en vez de if en controladores.
