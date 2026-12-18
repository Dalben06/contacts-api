# Contacts Backend

API em ASP.NET Core 8 para gerenciar uma agenda de contatos. Cada usuário pode criar uma conta, fazer login e acessar apenas os próprios contatos.

## O que a API oferece

- Cadastro e login com autenticação por JWT.
- Criação, listagem, busca por nome, telefone ou e-mail, edição e desativação de contatos.
- Swagger para explorar e testar as rotas em desenvolvimento.

## Guia rápido

Você precisa do **SDK do .NET 8** e de um **banco MySQL com as tabelas `Users` e `Persons` já criadas**. O repositório não inclui scripts para criar o esquema.

1. Na raiz do repositório, configure a conexão e uma chave JWT de pelo menos 32 caracteres ASCII para o ambiente local:

   ```bash
   export DatabaseContext__ConnectionString='Server=localhost;Database=SEU_BANCO;User ID=SEU_USUARIO;Password=SUA_SENHA;'
   export Configuration__Secret='SUBSTITUA_POR_UMA_CHAVE_ALEATORIA_LOCAL'
   ```

2. Execute a API com o perfil de desenvolvimento HTTPS:

   ```bash
   dotnet dev-certs https --trust
   dotnet run --project Source/Contacts.WebApi.API --launch-profile https
   ```

3. Abra o [Swagger local](https://localhost:7239/swagger). Cadastre um usuário em `POST /api/Auth/Register` e faça login em `POST /api/Auth/Authenticate`. No botão **Authorize**, informe `Bearer <token>` com o JWT recebido e experimente `GET /api/Contact/GetAll`.

## Saiba mais

[Guia de arquitetura](docs/arquitetura.md): estrutura do projeto, padrões e fluxos de requisição.

## Contribuições e licença

Issues e pull requests são bem-vindos. O projeto usa a [licença MIT](LICENSE.txt).
