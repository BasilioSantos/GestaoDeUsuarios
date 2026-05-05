# GestaoDeUsuarios - API de Gerenciamento de Usuários

API REST em **.NET 10** com serialização custom (snake_case lowercase, datas `dd/MM/yyyy HH:mm:ss`, nulls ignorados), SQLite, EF Core, Serilog, Swagger.

**Atualizações:**
- csproj/sln: GestaoDeUsuarios
- Serialização: SnakeCaseNamingPolicy, DateTimeConverter, null ignore
- Wrapper ApiResponse com timestamp/tempo

---

## 📋 Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

```bash
dotnet --version
```

---

## 🛠️ Dependências EF Core + SQLite

Pacotes no `GestaoDeUsuarios.csproj`:

```
Microsoft.EntityFrameworkCore.Design (10.0.7) - EF Tools (build-time)
Microsoft.EntityFrameworkCore.Sqlite (10.0.7) - Provider SQLite
```

**Instalar manual (se necessário):**
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.7
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.7
dotnet restore
```

**Migrations:**
```bash
dotnet ef migrations add InitialCreate --project GestaoDeUsuarios.csproj
dotnet ef database update --project GestaoDeUsuarios.csproj
```

---

## 🚀 Configuração & Run

```bash
dotnet restore GestaoDeUsuarios.sln
dotnet ef database update
dotnet run -p GestaoDeUsuarios.csproj --urls=http://localhost:5000
```

**Swagger:** http://localhost:5000/swagger

---

## 📡 Endpoints

| Método | Endpoint | Body Exemplo |
|--------|----------|--------------|
| POST | /api/v1/usuarios | `{"nome": "João", "email": "j@email.com", "senha": "123", "cargo": "Dev"}` |
| GET | /api/v1/usuarios | - |
| GET | /api/v1/usuarios/{id} | - |
| PUT | /api/v1/usuarios/{id} | `{"nome": "Atualizado"}` |
| DELETE | /api/v1/usuarios/{id} | - |

**Resposta (snake_case + format):**
```json
{
  "dados_resposta": [{
    "id": "guid",
    "nome": "João",
    "senha_hash": "$2a...",
    "criado_em": "05/12/2024 10:30:00"
    // nulls omitidos
  }],
  "timestamp_resposta": "05/12/2024 14:25:30",
  "tempo_da_resposta": "12 ms"
}
```

---

## 🏗️ Arquitetura

```
Application/ DTOs & Services
Domain/ Entities & Repos interfaces
Infrastructure/ DbContext, Repos
Presentation/ Controllers, Middleware (ResponseWrapper), Extensions (JSON options)
```

---

## 🛠️ Tech

- .NET 10, ASP.NET Core
- EF Core 10.0.7 + SQLite
- Serilog (file/console)
- Swagger 6.5.0
- BCrypt.Net-Next

---

## 🧪 Testes

- Swagger UI
- cURL/Postman
- Logs: logs/log-*.txt

**Build:** `dotnet build GestaoDeUsuarios.sln`

Licença educacional.
