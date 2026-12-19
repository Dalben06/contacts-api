# Contacts Backend

API em ASP.NET Core 8 para gerenciar uma agenda de contatos. Cada usuário pode criar uma conta, fazer login e acessar apenas os próprios contatos.

## O que a API oferece

- Cadastro e login com autenticação por JWT.
- Criação, listagem, busca por nome, telefone ou e-mail, edição e desativação de contatos.
- Swagger para explorar e testar as rotas em desenvolvimento.

## Guia rápido

Você precisa do **SDK do .NET 8** e de um **banco MySQL com as tabelas `Users` e `Persons` já criadas**. O repositório não inclui scripts para criar o esquema.

1. Na raiz do repositório, restaure e compile a solução:

   ```bash
   dotnet restore contacts-backend.sln
   dotnet build contacts-backend.sln -c Release --no-restore
   ```

2. Configure a conexão local e uma chave JWT de pelo menos 32 caracteres ASCII com .NET User Secrets. Os valores ficam fora do repositório:

   ```bash
   dotnet user-secrets set --project Source/Contacts.WebApi.API \
     "DatabaseContext:ConnectionString" \
     "Server=localhost;Database=SEU_BANCO;User ID=SEU_USUARIO;Password=SUA_SENHA;"
   dotnet user-secrets set --project Source/Contacts.WebApi.API \
     "Configuration:Secret" \
     "SUBSTITUA_POR_UMA_CHAVE_ALEATORIA_LOCAL"
   ```

   Em contêineres e outros ambientes, injete os mesmos valores externamente usando `DatabaseContext__ConnectionString` e `Configuration__Secret`. Não use argumentos de build nem inclua esses valores na imagem.

3. Execute a API com o perfil de desenvolvimento HTTPS:

   ```bash
   dotnet dev-certs https --trust
   dotnet run --project Source/Contacts.WebApi.API --launch-profile https
   ```

4. Abra o [Swagger local](https://localhost:7239/swagger). Cadastre um usuário em `POST /api/Auth/Register` e faça login em `POST /api/Auth/Authenticate`. No botão **Authorize**, informe `Bearer <token>` com o JWT recebido e experimente `GET /api/Contact/GetAll`.

## Imagem Docker

Construa a imagem usando a raiz do repositório como contexto:

```bash
docker build -f Source/Contacts.WebApi.API/Dockerfile -t contacts-api:local .
```

A imagem contém somente a API. A conexão MySQL e o segredo JWT devem ser injetados em tempo de execução pelas variáveis descritas acima.

## Saiba mais

[Guia de arquitetura](docs/arquitetura.md): estrutura do projeto, padrões e fluxos de requisição.

## Contribuições e licença

Issues e pull requests são bem-vindos. O projeto usa a [licença MIT](LICENSE.txt).
