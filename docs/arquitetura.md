# Guia de arquitetura — Contacts Backend

O Contacts Backend é uma API ASP.NET Core 8 para cadastrar e autenticar usuários e gerenciar a agenda de cada usuário. Cada pessoa autenticada pode criar, listar, buscar, editar e desativar os próprios contatos.

## 1. Arquitetura: monólito em camadas, organizado por módulos

A [solução](../contacts-backend.sln) tem um único projeto executável, `Contacts.WebApi.API`. Os módulos `Auth` e `Contact` são bibliotecas carregadas pela mesma API. Cada módulo separa três responsabilidades: `Application` orquestra os casos de uso, `Domain` concentra entidades e contratos de persistência, e `Data` implementa o acesso ao banco.

Essa divisão ajuda a localizar mudanças: uma regra de contato tem lugar no domínio, um ajuste de rota fica na API e uma mudança de consulta fica em `Data`. Os serviços usam interfaces de repositório, o que permite testá-los com implementações substitutas sem abrir uma conexão real.

### Mapa do repositório

| Projeto ou grupo | Responsabilidade | Por onde começar |
| --- | --- | --- |
| `Contacts.WebApi.API` | Rotas, autenticação/autorização, respostas HTTP e Swagger em desenvolvimento. | [Program.cs](../Source/Contacts.WebApi.API/Program.cs), [ContactController](../Source/Contacts.WebApi.API/Controllers/ContactController.cs), [AuthController](../Source/Contacts.WebApi.API/Controllers/AuthController.cs) |
| `Contacts.Contact.Application` | Casos de uso da agenda, DTOs e mapeamento entre API e domínio. | [PersonAppService](../Source/Contacts.Contact.Application/Services/PersonAppService.cs), [PersonViewModel](../Source/Contacts.Contact.Application/ViewModel/PersonViewModel.cs) |
| `Contacts.Contact.Domain` | Entidade de contato, validação, desativação e contrato do repositório. | [Person](../Source/Contacts.Contact.Domain/Entities/Person.cs), [IPersonRepository](../Source/Contacts.Contact.Domain/IRepositories/IPersonRepository.cs) |
| `Contacts.Contact.Data` | Consultas e gravações na tabela `Persons`. | [PersonRepository](../Source/Contacts.Contact.Data/Repositories/PersonRepository.cs) |
| `Contacts.Auth.Application` | Cadastro, login, geração do JWT e resolução do usuário da requisição. | [AuthService](../Source/Contacts.Auth.Application/Services/AuthService.cs) |
| `Contacts.Auth.Domain` | Usuário, dados de cadastro, sessão da requisição e contrato do repositório. | [User](../Source/Contacts.Auth.Domain/Entities/User.cs), [RegisterUser](../Source/Contacts.Auth.Domain/Entities/RegisterUser.cs), [IAuthRepository](../Source/Contacts.Auth.Domain/IRepositories/IAuthRepository.cs) |
| `Contacts.Auth.Data` | Consultas e gravações na tabela `Users`. | [AuthRepository](../Source/Contacts.Auth.Data/Repositories/AuthRepository.cs) |
| `Contacts.Core` | Tipos-base, auditoria, notificações, configuração, fábrica de conexões e extensões Dapper. | [AuditEntity](../Source/Contacts.Core/Domain/AuditEntity.cs), [DbFactory](../Source/Contacts.Core/Data/DbFactory.cs), [DapperMapExtension](../Source/Contacts.Core/Extensions/DapperMapExtension.cs) |
| `Contacts.DependencyInjection` | Liga as interfaces às implementações e configura AutoMapper e Dapper. | [DependencyInjection.cs](../Source/Contacts.DependencyInjection/DependencyInjection.cs) |

Em execução, o fluxo típico é `Controller → serviço de aplicação → repositório → Dapper → banco`. Nas referências de projeto, a direção é diferente: tanto `Application` quanto `Data` dependem de `Domain`. O serviço não referencia `Data`; a implementação concreta é escolhida na composição, chamada por `Program.cs`.

Há **inversão de dependência** na persistência e elementos de modelagem de domínio, mas as fronteiras são pragmáticas: as entidades usam atributos do Dapper.Contrib, e `Contacts.Core` compartilha tipos de domínio e infraestrutura de banco. Por isso, a descrição mais precisa é **arquitetura em camadas com separação por módulos**, sem isolamento estrito de Clean Architecture e sem deploys independentes de microsserviços.

## 2. Padrões e o que eles resolvem

| Padrão ou técnica | Onde aparece | O que resolve |
| --- | --- | --- |
| **Service Layer** | `PersonAppService` e `AuthService` | Dá um lugar para coordenar validação, chamadas ao repositório, mapeamento e transações. Os controllers se concentram no contrato HTTP. |
| **Repository** | `IPersonRepository` / `PersonRepository` e `IAuthRepository` / `AuthRepository` | Encapsula SQL, tabelas e chamadas Dapper atrás de operações do módulo. O serviço usa `GetById` ou `CreateUser` sem conhecer a consulta. |
| **Injeção de dependência e raiz de composição** | Injeção por construtor; `Program.cs` e `RegisterServices` | Centraliza configurações e liga interfaces a classes concretas. Serviços, repositórios, `DbContext` e `DbFactory` são `Scoped` (no escopo da requisição HTTP); `Settings` é `Singleton`. |
| **Fábrica simples + Strategy** | `DbFactory`, `IDbStrategy`, `MySqlServerStrategy` e `SqlServerStrategy` | A fábrica escolhe, pela configuração, qual estratégia cria a `IDbConnection`. Os repositórios não instanciam drivers. A abstração cobre a criação da conexão, não a compatibilidade de todo o SQL. |
| **DTOs e mapeamento** | `PersonViewModel`, [ContactProfile](../Source/Contacts.Contact.Application/AutoMapper/ContactProfile.cs) e [AuthProfile](../Source/Contacts.Auth.Application/AutoMapper/AuthProfile.cs) | Separa os dados do contrato da API das entidades. O perfil de `Contact` também normaliza o número de telefone durante o mapeamento. |
| **Notification e resultado de operação** | [Notifiable](../Source/Contacts.Core/Domain/Notifiable.cs), [`RequestResponse<T>`](../Source/Contacts.Core/Domain/RequestResponse.cs), `NoContentResponse` e [ApiController](../Source/Contacts.WebApi.API/Controllers/ApiController.cs) | Acumula mensagens de validação e permite ao controller traduzi-las em `400` com `errors`. O mesmo ponto centraliza `200` com `data` e `204` nas operações sem conteúdo. |
| **Transação na camada de aplicação** | `TransactionScope` em criação, atualização, desativação de contatos e cadastro de usuário | Deixa o serviço marcar a conclusão da escrita que ele orquestra. O `DbContext` local é um invólucro de `IDbConnection`, sem rastreamento de entidades do Entity Framework. |
| **Exclusão lógica (soft delete) e auditoria** | `AuditEntity`, `Person.Disable` e `PersonRepository` | Mantém o registro com marca, data e usuário da exclusão. As consultas normais filtram contatos marcados como excluídos. |

O padrão Notification cobre as respostas produzidas pelos serviços. A validação automática do ASP.NET Core via `[ApiController]`, por exemplo, pode devolver um `400` antes que `HttpResponse` seja chamado e com outro formato de corpo.

## 3. Fluxos reais para acompanhar no código

### Login e identidade da requisição

As rotas de cadastro e login são públicas (`[AllowAnonymous]`). As rotas de `ContactController` exigem autenticação (`[Authorize]`).

1. `POST /api/Auth/Register` recebe os dados de cadastro. `AuthService.Register` consulta o nome de usuário, monta um `RegisterUser` e chama `AuthRepository.CreateUser` para persistir o usuário.
2. `POST /api/Auth/Authenticate` consulta `Users` pelo nome de usuário, verifica a senha com `User.IsCorrectPassword` e devolve um JWT que identifica o usuário pelo `UUId`.
3. Em uma chamada protegida, após validar o token, a configuração em [JWTTokenConfig](../Source/Contacts.WebApi.API/Config/JWTTokenConfig.cs) chama `AuthService.IsUserAutheticated` no evento `OnTokenValidated`. O método busca o usuário pelo `UUId` e preenche `UserSession` na mesma instância `Scoped` de `IAuthService` que `ApiController` usa para ler a sessão. Isso fornece ao módulo de contatos o ID interno do usuário e acrescenta uma consulta ao banco antes da operação de contato.

### Exemplo de escrita: criar um contato

1. `POST /api/Contact/CreateContact` recebe `PersonViewModel`. `ContactController` preenche `UserId` com o ID da sessão, sobrescrevendo o valor recebido no corpo.
2. `PersonAppService.CreateContact` converte o DTO em `Person` via AutoMapper, chama `Person.Validate()` e agrega as mensagens. Se houver notificações, não insere.
3. Com a validação aprovada, `PersonAppService` chama `IPersonRepository.InsertAsync` dentro de um `TransactionScope`. `PersonRepository` usa a extensão `CoreInsertAsync` e a conexão de `DbContext` para inserir na tabela `Persons`.
4. O serviço devolve um DTO com o resultado. `ApiController.HttpResponse` transforma a resposta em `200` com `data` ou `400` com `errors` quando há notificações.

### Leituras, atualização e desativação

- **Listar e buscar:** `GetAll`, `GetFilter/{filter}` e `Get/{Id}` são rotas `GET` sob `/api/Contact`. As consultas do repositório restringem os dados a `CreateUserId` e `IsDeleted = 0`. No `Get/{Id}`, o identificador da rota é o `UUId` público, do tipo `Guid`.
- **Atualizar:** `PUT /api/Contact/UpdateContact` procura o contato pelo `UUId` e pelo usuário da sessão. Após verificar a existência e a validação, o serviço usa o `Id` interno do registro encontrado para persistir a alteração.
- **Desativar:** `DELETE /api/Contact/DisableContact/{Id}` busca o contato do usuário, chama `Person.Disable` e envia um `UPDATE` para gravar a marca de exclusão.

Sem notificações, a atualização retorna `200` e a desativação retorna `204`. Hoje o serviço ignora o `bool` devolvido por `UpdateAsync` e `DeleteAsync`, então esses status não confirmam que uma linha foi alterada.

## 4. Onde mexer quando precisar mudar algo

| Se você precisa... | Comece por... |
| --- | --- |
| Mudar uma rota ou o formato de uma resposta HTTP | O controller do módulo; para o envelope compartilhado, `ApiController.HttpResponse`. |
| Mudar uma regra de contato | `Person.Validate` ou `Person.Disable`. Se a regra também afeta a entrada HTTP, confira `PersonViewModel`. |
| Acrescentar um campo de contato | Confira o DTO, a entidade, `ContactProfile` e a coluna na tabela `Persons`. As extensões de escrita inferem colunas a partir das propriedades e dos atributos da entidade. |
| Mudar como uma operação é executada | O serviço de aplicação: ali ficam a sequência de chamadas, o mapeamento e os limites de transação. |
| Corrigir uma consulta de contatos | `PersonRepository`. Em novas consultas, preserve o filtro pelo dono e a exclusão lógica conforme o caso de uso. |
| Mudar configurações de JWT ou a forma de resolver o usuário | `JWTTokenConfig` para a validação na API e `AuthService` para emissão do token e montagem de `UserSession`. |
| Registrar uma implementação no contêiner | `RegisterServices`, no projeto `Contacts.DependencyInjection`. |
| Selecionar ou adicionar um provedor de banco | Para selecionar, configure `DatabaseContext.DatabaseType` e `DatabaseContext.ConnectionString`. Para adicionar, confira `IDbStrategy` e a seleção em `DbFactory`. |

## 5. Limites atuais e próximos passos

- **Banco:** o [appsettings.json](../Source/Contacts.WebApi.API/appsettings.json) versionado seleciona **MySQL** (`DatabaseType: 1`). SQL Server é uma opção implementada na fábrica. PostgreSQL tem enum e estratégia, mas a fábrica não o seleciona. O [handler global de `Guid`](../Source/Contacts.DependencyInjection/Setup/DapperConfig.cs) foi escrito para MySQL e lê o valor como texto; teste mapeamentos, consultas e transações antes de assumir portabilidade.
- **Ambiente:** a solução não contém projetos de teste e o repositório não traz scripts versionados de criação ou migração das tabelas. Ao versionar o esquema, registre que `Persons.IsDeleted` não é enviado no `INSERT` e precisa começar em `0` para aparecer nas consultas, por exemplo via valor padrão da coluna. Documente também a configuração por ambiente, sem credenciais no repositório.
- **Comportamento a proteger com testes:** comece por validar que a listagem omite contatos desativados e que buscar, atualizar ou desativar um contato de outra conta não altera nem revela seus dados. Testes de integração também ajudam a verificar a persistência de `UUId` no provedor configurado.
- **Erros da API:** os serviços convertem várias exceções em notificações com `ex.Message`. Se o contrato de resposta evoluir, distinga erros esperados de validação, ausências de registros e falhas internas; registre detalhes técnicos no servidor em vez de encaminhá-los ao cliente.
