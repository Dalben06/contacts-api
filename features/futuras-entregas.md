# Futuras entregas — Contacts Backend

Backlog da modernização do Contacts Backend: 12 melhorias em ordem recomendada e 5 propostas complementares para a integração com o frontend.

## 12 melhorias, em ordem recomendada

| # | Melhoria | Ganho para o projeto |
| ---: | --- | --- |
| 1 | **Migrar de MySQL para PostgreSQL, versionar o esquema e subir com Docker Compose** | Um clone novo sobe a API e o banco sem criar tabelas à mão. Adapte as conexões e consultas Dapper e, se houver dados a migrar, valide UUIDs, vínculos e registros desativados em um ambiente de teste. Use dados fictícios na demo. |
| 2 | **Criar testes unitários com MSTest** | Valida as regras de domínio e aplicação em segundos, sem depender do banco. Comece pela validação e pela desativação de contatos e acrescente casos de sucesso e erro para cada nova regra. |
| 3 | **Criar testes de integração com a API e PostgreSQL real** | `WebApplicationFactory` e Testcontainers verificam HTTP, JWT, Dapper e persistência juntos. Priorize dois cenários: uma conta não pode acessar nem alterar contatos de outra, e contatos desativados não aparecem nas consultas comuns. |
| 4 | **Criar smoke tests contra a API empacotada** | Confirma que a imagem sobe e atende ao fluxo essencial: cadastrar, autenticar, criar e listar um contato. Inclua o caminho principal de cada nova funcionalidade entregue sem repetir toda a suíte de integração. |
| 5 | **Automatizar build, testes e entrega com GitHub Actions** | Executa os testes unitários e de integração a cada PR e roda o smoke após construir a imagem, antes de publicar. O pipeline fornece evidência de que a entrega é reproduzível. |
| 6 | **Atualizar para .NET 10 LTS** | Coloca o projeto em uma versão com suporte. Atualize SDK, pacotes e imagens de contêiner em uma mudança isolada, usando a suíte de testes para detectar regressões. |
| 7 | **Adicionar favoritos aos contatos** | Permite marcar, desmarcar e filtrar os favoritos da conta autenticada. É uma melhoria visível na demo e concentrada no módulo de contatos. |
| 8 | **Adicionar busca paginada e ordenação previsível** | Facilita a navegação em agendas maiores e melhora a busca por nome, telefone ou e-mail. Limite o tamanho da página e adicione a nova consulta sem alterar o formato das rotas existentes. |
| 9 | **Padronizar erros HTTP com `ProblemDetails` nas rotas novas** | Permite ao frontend diferenciar entrada inválida, contato inexistente e falha interna. Registre os detalhes técnicos no servidor e preserve as respostas das rotas antigas durante a transição. |
| 10 | **Modernizar o armazenamento de senhas** | Usa um hasher próprio para senhas e atualiza o formato antigo após um login válido, sem exigir que todas as contas redefinam a senha. Cubra cadastro novo e login legado. |
| 11 | **Adicionar health checks e logs estruturados** | Diferencia processo ativo de API pronta para atender com o PostgreSQL. Use um identificador por requisição para investigar falhas sem registrar senhas, tokens ou dados de contatos. |
| 12 | **Preparar uma demo reproduzível no Swagger** | Duas contas fictícias, exemplos de requisição e resposta e um roteiro curto no README permitem repetir a demo em qualquer ambiente preparado. Quando o frontend estiver integrado, execute o mesmo roteiro pela interface. |

## 5 melhorias complementares para a integração com o frontend

| # | Melhoria | Ganho para o projeto |
| ---: | --- | --- |
| 1 | **Gerar tipos e cliente TypeScript a partir do OpenAPI** | O frontend importa os tipos de requisição e resposta e funções como `listContacts()` e `updateContact()` sem manter cópias manuais. A API já tem Swagger, mas várias ações retornam `IActionResult` com envelopes anônimos. Comece declarando os DTOs públicos, os códigos HTTP e nomes de operações estáveis para login e contatos. Escolha o gerador quando a stack do frontend estiver definida. |
| 2 | **Criar um modo simulado para desenvolver o frontend sem subir o backend** | Exemplos do OpenAPI ajudam a simular agenda vazia, sessão expirada, formulário inválido e resposta lenta. O frontend pode avançar em paralelo e demonstrar esses estados ao vivo. O mesmo cliente gerado pode apontar para o mock ou para a API real. |
| 3 | **Definir o fluxo de sessão no navegador** | `GET /api/me` identifica a conta ativa e o frontend trata `401` de rotas protegidas em um único lugar. Configure as origens CORS por ambiente: hoje só `http://localhost:4200` é aceito. Assim, recarregar a página ou passar por uma sessão expirada tem um comportamento previsível. |
| 4 | **Adicionar lixeira de contatos com opção de restaurar** | Reaproveita a exclusão lógica existente. O frontend pode mostrar **Desfazer** após excluir e oferecer uma tela de lixeira. Somente o dono pode restaurar o contato. É uma melhoria visível que não exige reconstruir o CRUD. |
| 5 | **Evitar que uma edição sobrescreva outra silenciosamente** | Exponha a versão do contato como `ETag` e envie `If-Match` ao salvar. Se o contato mudou em outra aba ou dispositivo, a API retorna `412 Precondition Failed` e o frontend oferece recarregar a versão atual. Comece pela edição de contatos. |

### Ordem recomendada para a primeira demo

1. Subir API e PostgreSQL com Docker Compose e automatizar os testes dos fluxos críticos.
2. Publicar o OpenAPI de login e contatos, gerar o cliente TypeScript e conectar o frontend à API real.
3. Demonstrar a **lixeira**: entrar, criar um contato, excluir e restaurar. Trocar de conta para mostrar o isolamento. Se favoritos já estiverem disponíveis, demonstrar também o filtro.
