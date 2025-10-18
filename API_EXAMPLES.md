# Exemplos de Uso da API

## 🚀 A API está rodando em: `http://localhost:5000`

## 📚 Swagger UI: `http://localhost:5000/swagger`

---

## Exemplos com PowerShell

### 1. Criar Usuário (Público) - ✨ Retorna Token JWT
```powershell
$newUser = Invoke-RestMethod -Uri http://localhost:5000/api/users -Method POST `
  -Headers @{"Content-Type"="application/json"} `
  -Body '{"name":"Maria Santos","email":"maria@example.com","cpf":"98765432100","password":"senha456"}'

# O response já contém o token JWT!
$token = $newUser.token
Write-Host "Usuário criado! ID: $($newUser.id)"
Write-Host "Token: $token"
```

**Response:**
```json
{
  "id": "guid-do-usuario",
  "name": "Maria Santos",
  "email": "maria@example.com",
  "cpf": "98765432100",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### 2. Fazer Login - 🔑 Login Flexível (Email, Nome ou CPF)
```powershell
# Login por EMAIL
$login = Invoke-RestMethod -Uri http://localhost:5000/api/auth/login -Method POST `
  -Headers @{"Content-Type"="application/json"} `
  -Body '{"identifier":"maria@example.com","password":"senha456"}'

$token = $login.token
Write-Host "Token: $token"

# Ou login por NOME
$login = Invoke-RestMethod -Uri http://localhost:5000/api/auth/login -Method POST `
  -Headers @{"Content-Type"="application/json"} `
  -Body '{"identifier":"Maria Santos","password":"senha456"}'

# Ou login por CPF
$login = Invoke-RestMethod -Uri http://localhost:5000/api/auth/login -Method POST `
  -Headers @{"Content-Type"="application/json"} `
  -Body '{"identifier":"98765432100","password":"senha456"}'
```

### 3. Listar Todos os Usuários (Protegido)
```powershell
Invoke-RestMethod -Uri http://localhost:5000/api/users -Method GET `
  -Headers @{"Authorization"="Bearer $token"}
```

### 4. Buscar Usuário por ID (Protegido)
```powershell
$userId = "4295b565-6615-4c65-a071-f37b66e99cb4"
Invoke-RestMethod -Uri "http://localhost:5000/api/users/$userId" -Method GET `
  -Headers @{"Authorization"="Bearer $token"}
```

### 5. Atualizar Usuário (Protegido)
```powershell
$userId = "4295b565-6615-4c65-a071-f37b66e99cb4"
Invoke-RestMethod -Uri "http://localhost:5000/api/users/$userId" -Method PUT `
  -Headers @{"Authorization"="Bearer $token"; "Content-Type"="application/json"} `
  -Body '{"name":"João Silva Atualizado","email":"joao.novo@example.com","cpf":"11122233344"}'
```

### 6. Deletar Usuário (Protegido)
```powershell
$userId = "4295b565-6615-4c65-a071-f37b66e99cb4"
Invoke-RestMethod -Uri "http://localhost:5000/api/users/$userId" -Method DELETE `
  -Headers @{"Authorization"="Bearer $token"}
```

---

## Exemplos com cURL (Bash/Linux/Git Bash)

### 1. Criar Usuário - ✨ Retorna Token JWT
```bash
curl -X POST http://localhost:5000/api/users \
  -H "Content-Type: application/json" \
  -d '{"name":"Carlos Souza","email":"carlos@example.com","cpf":"55544433322","password":"senha789"}'
```

**Response:**
```json
{
  "id": "guid-do-usuario",
  "name": "Carlos Souza",
  "email": "carlos@example.com",
  "cpf": "55544433322",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Você já pode usar o token retornado para autenticação!**

### 2. Fazer Login - 🔑 Login Flexível (Email, Nome ou CPF)
```bash
# Login por EMAIL
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"identifier":"carlos@example.com","password":"senha789"}'

# OU login por NOME
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"identifier":"Carlos Souza","password":"senha789"}'

# OU login por CPF
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"identifier":"55544433322","password":"senha789"}'
```

### 3. Listar Usuários (use o token obtido no login)
```bash
TOKEN="seu_token_aqui"
curl -X GET http://localhost:5000/api/users \
  -H "Authorization: Bearer $TOKEN"
```

### 4. Buscar por ID
```bash
curl -X GET http://localhost:5000/api/users/{id} \
  -H "Authorization: Bearer $TOKEN"
```

### 5. Atualizar Usuário
```bash
curl -X PUT http://localhost:5000/api/users/{id} \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name":"Nome Atualizado","cpf":"99988877766"}'
```

### 6. Deletar Usuário
```bash
curl -X DELETE http://localhost:5000/api/users/{id} \
  -H "Authorization: Bearer $TOKEN"
```

---

## 🔑 Login Flexível - Recurso Especial

A API permite login de 3 formas diferentes usando o mesmo endpoint:

| Tipo | Campo `identifier` | Exemplo |
|------|-------------------|---------|
| **Email** | Email do usuário | `"joao@example.com"` |
| **Nome** | Nome completo | `"João Silva"` |
| **CPF** | CPF (11 dígitos) | `"12345678901"` |

**Exemplo prático:**
```powershell
# Todos estes logins funcionam para o mesmo usuário!
$body1 = '{"identifier":"joao@example.com","password":"senha123"}'
$body2 = '{"identifier":"João Silva","password":"senha123"}'
$body3 = '{"identifier":"12345678901","password":"senha123"}'

# Os 3 retornam o mesmo token JWT
```

**Vantagem:** Flexibilidade máxima para o usuário escolher como prefere fazer login.

---

## 🐳 Comandos Docker Úteis

### Ver logs em tempo real
```powershell
docker logs -f logincsharp_api
```

### Parar containers
```powershell
docker-compose down
```

### Iniciar containers
```powershell
docker-compose up -d
```

### Rebuild completo
```powershell
docker-compose down
docker-compose up --build -d
```

### Acessar banco de dados PostgreSQL
```powershell
docker exec -it postgres_db psql -U postgres -d logindb
```

Comandos SQL úteis:
```sql
-- Ver usuários
SELECT * FROM "Users";

-- Ver migrações aplicadas
SELECT * FROM "__EFMigrationsHistory";

-- Limpar tabela de usuários
DELETE FROM "Users";
```

---

## 🔧 Resolução de Problemas

### Container não inicia
```powershell
docker logs logincsharp_api
```

### Resetar banco de dados
```powershell
docker-compose down -v  # Remove volumes também
docker-compose up --build -d
```

### Ver status dos containers
```powershell
docker ps
```

### Acessar container da aplicação
```powershell
docker exec -it logincsharp_api /bin/bash
```

---

## 📋 Estrutura do Token JWT

O token contém as seguintes claims:
- **sub**: ID do usuário (Guid)
- **email**: Email do usuário
- **jti**: ID único do token
- **exp**: Data/hora de expiração (2 horas)
- **iss**: logincsharp-api
- **aud**: logincsharp-client

Decodifique em: https://jwt.io

---

## ⚙️ Configurações (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=logindb;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "SecretKey": "SuperSecretKeyForJWTTokenGeneration123456",
    "Issuer": "logincsharp-api",
    "Audience": "logincsharp-client"
  }
}
```

**⚠️ IMPORTANTE:** Em produção, use variáveis de ambiente para secrets!

---

## 🎯 Funcionalidades Implementadas

✅ CRUD completo de usuários  
✅ Autenticação JWT  
✅ Hashing de senhas com BCrypt  
✅ PostgreSQL com Entity Framework Core  
✅ Migrações automáticas na inicialização  
✅ Docker Compose  
✅ Swagger UI  
✅ DTOs para separar entidades de responses  
✅ Endpoints públicos e protegidos  
✅ Validação de email único  
✅ Logs estruturados  

---

## 📚 Próximos Passos Sugeridos

1. Adicionar validação de dados (FluentValidation)
2. Implementar refresh tokens
3. Adicionar roles/permissões
4. Implementar paginação na listagem
5. Adicionar testes unitários e de integração
6. Configurar HTTPS
7. Adicionar rate limiting
8. Implementar logging avançado (Serilog)
9. Adicionar Health Checks
10. Configurar CI/CD

