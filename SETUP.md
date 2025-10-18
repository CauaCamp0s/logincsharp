# Guia de Setup - Login C# API

## Pré-requisitos

- .NET 8 SDK instalado
- Docker e Docker Compose instalados (para execução com containers)
- PostgreSQL instalado (para execução local sem Docker)

## Opção 1: Executar com Docker Compose (Recomendado)

### Passo 1: Build e executar containers
```bash
docker-compose up --build
```

### Passo 2: Executar as migrações dentro do container
Em outro terminal, execute:
```bash
docker exec -it logincsharp_api dotnet ef database update
```

A API estará disponível em: `http://localhost:5000`

Para parar os containers:
```bash
docker-compose down
```

## Opção 2: Executar Localmente

### Passo 1: Instalar dependências
```bash
dotnet restore
```

### Passo 2: Instalar ferramenta EF Core CLI (se não tiver)
```bash
dotnet tool install --global dotnet-ef
```

### Passo 3: Configurar o banco de dados PostgreSQL
Certifique-se de que o PostgreSQL está rodando e crie o banco:
```sql
CREATE DATABASE logindb;
```

### Passo 4: Atualizar connection string
Edite `appsettings.json` se necessário para ajustar a connection string do PostgreSQL.

### Passo 5: Criar e aplicar migrações
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Passo 6: Executar a aplicação
```bash
dotnet run
```

A API estará disponível em: `http://localhost:5000`

## Testando a API

### 1. Criar um usuário (público)
```bash
curl -X POST http://localhost:5000/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "name": "João Silva",
    "email": "joao@example.com",
    "password": "senha123"
  }'
```

### 2. Fazer login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "joao@example.com",
    "password": "senha123"
  }'
```

Copie o token retornado.

### 3. Listar usuários (requer autenticação)
```bash
curl -X GET http://localhost:5000/api/users \
  -H "Authorization: Bearer SEU_TOKEN_AQUI"
```

### 4. Buscar usuário por ID
```bash
curl -X GET http://localhost:5000/api/users/{id} \
  -H "Authorization: Bearer SEU_TOKEN_AQUI"
```

### 5. Atualizar usuário
```bash
curl -X PUT http://localhost:5000/api/users/{id} \
  -H "Authorization: Bearer SEU_TOKEN_AQUI" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "João Silva Atualizado"
  }'
```

### 6. Deletar usuário
```bash
curl -X DELETE http://localhost:5000/api/users/{id} \
  -H "Authorization: Bearer SEU_TOKEN_AQUI"
```

## Swagger UI

Quando executar a aplicação em modo Development, acesse:
`http://localhost:5000/swagger`

## Comandos Úteis

### Criar nova migração
```bash
dotnet ef migrations add NomeDaMigracao
```

### Aplicar migrações
```bash
dotnet ef database update
```

### Reverter última migração
```bash
dotnet ef migrations remove
```

### Build do projeto
```bash
dotnet build
```

### Limpar build
```bash
dotnet clean
```

## Estrutura do Token JWT

O token gerado contém as seguintes claims:
- `sub`: ID do usuário (Guid)
- `email`: Email do usuário
- `jti`: ID único do token
- Validade: 2 horas

## Notas de Segurança

- Em produção, altere a `SecretKey` no `appsettings.json` para uma chave forte e segura
- Nunca commite senhas ou secrets em repositórios públicos
- Use variáveis de ambiente para configurações sensíveis em produção
- O HTTPS deve ser habilitado em produção

