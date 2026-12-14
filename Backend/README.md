# ⚙️ Backend — Kortex Hub API

Web API em C# / ASP.NET Core (.NET 10) com Clean Architecture (ADR-14). Cuida só de conta, autenticação, avisos, feedbacks e da chave de backup (RN02); os dados dos módulos ficam no aparelho.

| Projeto | Papel |
| :--- | :--- |
| `KortexHub.Domain` | Entidades com regras (ex.: bloqueio de login, promoção de ADM), enums e exceções do sistema |
| `KortexHub.Application` | Use cases, DTOs com validação, serviços de aplicação (`EmissorSessao`, `VerificadorCodigo`, `VerificadorAdmin`) e o registro deles na injeção de dependência (`AddApplication`) |
| `KortexHub.Infrastructure` | EF Core + Npgsql, repositórios, transações (`UnitOfWork`), hash de senha, JWT, custódia da chave de backup, e-mail |
| `KortexHub` (Api) | Controllers, limite de requisições, tratamento global de erros |
| `KortexHub.Tests` | Testes xUnit de domínio, use cases e injeção de dependências |

---

## ▶️ Como rodar

Os segredos **não** ficam no Git. Em desenvolvimento, use o User Secrets (a partir da pasta `Backend/KortexHub`):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=...;Database=postgres;Username=kortex_api;Password=...;Search Path=kortex;SSL Mode=Require"
dotnet user-secrets set "Jwt:SecretKey" "<texto aleatório com 32+ caracteres>"
dotnet user-secrets set "Seguranca:SegredoCodigos" "<outro texto aleatório com 32+ caracteres>"
dotnet user-secrets set "Backup:ChavesMestras:1" "<32 bytes aleatórios em Base64>"
```

Para gerar valores aleatórios, no PowerShell: `[Convert]::ToBase64String((1..32 | % { Get-Random -Max 256 }) -as [byte[]])`
ou no Git Bash: `openssl rand -base64 32`.

Em produção, os mesmos valores vão em variáveis de ambiente, com `__` no lugar de `:` (ex.: `Jwt__SecretKey`). Se algum faltar, a API **não sobe** e diz qual.

O que não é segredo está em `appsettings.json`: validade dos tokens, versão atual da chave-mestra (`Backup:VersaoChaveMestra`), limite de requisições e `Proxy:ConfiarEmCabecalhosEncaminhados`. Ligue esse último só se a API ficar atrás de um proxy de hospedagem (Render, Railway etc.); sem proxy, ele deixaria qualquer um forjar o IP e escapar do limite.

```bash
dotnet run --project Backend/KortexHub              # API em http://localhost:5254 (Swagger em /swagger)
dotnet test Backend/KortexHub/KortexHub.slnx        # testes
```

Em desenvolvimento, o envio de e-mail é simulado e o código aparece no console. Fora dele, o código nunca vai para o log.

---

## 🔌 Endpoints

Exemplos prontos em [`KortexHub/KortexHub.http`](KortexHub/KortexHub.http). Erros sempre vêm como `{ "mensagem": "..." }`, inclusive o 401 (sem token ou token vencido) e o 403 (perfil sem permissão). Na validação: `{ "mensagem", "erros": { campo: [...] } }`.

| Método e rota | Acesso | O que faz |
| :--- | :--- | :--- |
| `POST /api/auth/registrar` | público ⏱ | Cadastro (perfil COMUM). Responde sempre `202` com a mesma mensagem, exista ou não o e-mail (RN35); depois o app faz o login |
| `POST /api/auth/login` | público ⏱ | Login; devolve access token (15 min) e refresh token (30 dias) |
| `POST /api/auth/refresh` | público | Rotaciona o refresh token; reuso derruba todas as sessões |
| `POST /api/auth/logout` | público | Revoga o refresh token |
| `GET /api/conta` | logado | Dados da conta logada (RF01) |
| `PUT /api/conta/nome` | logado | Altera nome e sobrenome (RF01) |
| `POST /api/conta/codigo` | logado ⏱ | Código para `CONFIRMAR_EMAIL`, `TROCAR_EMAIL` (vai ao e-mail novo), `TROCAR_SENHA` ou `EXCLUIR_CONTA` |
| `POST /api/conta/confirmar-email` | logado ⏱ | Confirma o e-mail do cadastro |
| `POST /api/conta/alterar-email` | logado ⏱ | Troca o e-mail com o código |
| `POST /api/conta/alterar-senha` | logado ⏱ | Troca a senha, derruba as outras sessões e devolve uma nova |
| `POST /api/conta/recuperar-senha/codigo` | público ⏱ | Pede o código de recuperação (resposta neutra) |
| `POST /api/conta/recuperar-senha` | público ⏱ | Define a nova senha com o código |
| `POST /api/conta/desativar` | logado ⏱ | Desativa a conta (entrar de novo reativa) |
| `POST /api/conta/excluir` | logado ⏱ | Exclui a conta com código e senha (RN34) |
| `POST /api/backup/chave` | logado | Ativa o backup e devolve a chave AES-256 (sempre a mesma) |
| `GET /api/backup/chave` | logado | Devolve a chave para restaurar o backup |
| `GET /api/comunicacao/notificacoes` | logado | Avisos ativos |
| `POST /api/comunicacao/feedbacks` | logado | Envia feedback (`BUG`, `SUGESTAO`, `OUTRO`); no máximo 5 por hora (RN42) |
| `GET /api/comunicacao/feedbacks` | logado | Meus feedbacks, com as respostas |
| `GET /api/admin/feedbacks?status=pendentes` | ADM | Feedbacks (`pendentes`, `respondidos`, `todos`), paginados |
| `POST /api/admin/feedbacks/{id}/resposta` | ADM | Responde um feedback |
| `POST /api/admin/notificacoes` | ADM | Emite aviso global |
| `POST /api/admin/notificacoes/{id}/encerrar` | ADM | Encerra um aviso antes da validade |
| `GET /api/admin/administradores` | ADM | Lista os ADMs |
| `POST /api/admin/administradores` | ADM | Promove uma conta existente, pelo e-mail |
| `DELETE /api/admin/administradores/{id}` | ADM | Remove o acesso de ADM (nunca o do último) |
| `GET /api/health` | público | Saúde da API e do banco |

⏱ = limite de 10 requisições por minuto por IP (RN35).

---

## 📱 Regras para o app

* **Um refresh de cada vez:** cada refresh token só pode ser usado uma vez. Se o app mandar dois `POST /api/auth/refresh` com o mesmo token ao mesmo tempo, a API trata o segundo como roubo de token e encerra todas as sessões (ADR-10). Por isso, quando o access token vencer, o app faz um único refresh e as outras requisições esperam o resultado dele antes de tentar de novo.
* **Depois do cadastro, login:** `POST /api/auth/registrar` responde sempre `202`, sem tokens (RN35). Em seguida o app chama `POST /api/auth/login` com o mesmo e-mail e senha.
