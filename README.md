# Login C# - API de Autenticação e Gerenciamento de Usuários

API RESTful desenvolvida em .NET 8 com autenticação JWT e PostgreSQL.

## Tecnologias

- .NET 8
- Entity Framework Core
- PostgreSQL
- JWT (JSON Web Tokens)
- BCrypt para hashing de senhas
- Docker e Docker Compose

## Estrutura do Projeto

```
/
├── Controllers/
│   ├── AuthController.cs
│   └── UsersController.cs
├── Data/
│   └── AppDbContext.cs
├── Dtos/
│   ├── Auth/
│   │   └── LoginDto.cs
│   └── User/
│       ├── CreateUserDto.cs
│       ├── UpdateUserDto.cs
│       └── UserResponseDto.cs
├── Models/
│   └── User.cs
├── Services/
│   ├── PasswordService.cs
│   └── TokenService.cs
├── Program.cs
├── appsettings.json
├── Dockerfile
└── docker-compose.yml
```

## Endpoints da API

### Autenticação

- **POST** `/api/auth/login` - Login de usuário (público)
  - Body: `{ "identifier": "string", "password": "string" }`
  - `identifier` pode ser: **email**, **nome** ou **CPF**
  - Retorna: `{ "token": "jwt_token" }`

### Usuários

- **POST** `/api/users` - Criar novo usuário (público)
  - Body: `{ "name": "string", "email": "string", "cpf": "string", "password": "string" }`
  - Retorna: `{ "id": "guid", "name": "string", "email": "string", "cpf": "string", "token": "jwt_token" }`
  - ✨ O usuário é criado e já recebe um token JWT para autenticação imediata
  
- **GET** `/api/users` - Listar todos os usuários (requer autenticação)
  
- **GET** `/api/users/{id}` - Buscar usuário por ID (requer autenticação)
  
- **PUT** `/api/users/{id}` - Atualizar usuário (requer autenticação)
  - Body: `{ "name": "string?", "email": "string?", "cpf": "string?", "password": "string?" }`
  
- **DELETE** `/api/users/{id}` - Deletar usuário (requer autenticação)

## Como Executar

### Com Docker Compose (Recomendado)

1. Clone o repositório
2. Execute o comando:
```bash
docker-compose up --build -d
```

A API estará disponível em: `http://localhost:5000`  
Swagger UI: `http://localhost:5000/swagger`

**As migrações são aplicadas automaticamente ao iniciar!** 🎉

### Localmente

1. Certifique-se de ter o PostgreSQL rodando
2. Atualize a connection string no `appsettings.json`
3. Execute o projeto:
```bash
dotnet run
```

**As migrações são aplicadas automaticamente ao iniciar!** 🎉

## Criando Novas Migrações

```bash
dotnet ef migrations add NomeDaMigracao
# A migração será aplicada automaticamente na próxima execução
```

## Autenticação

As rotas protegidas requerem um token JWT no header:
```
Authorization: Bearer {seu_token_jwt}
```

## Segurança

- Senhas são hasheadas usando BCrypt
- Tokens JWT expiram em 2 horas
- Email e CPF únicos por usuário
- Login flexível: permite autenticação por **email**, **nome** ou **CPF**
- PasswordHash nunca é exposto nas respostas da API

