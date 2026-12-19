# Checklist da primeira demo - Contacts Backend

> **Para agentes executores:** usar `subagent-driven-development` ou `executing-plans` para implementar este plano item a item, sempre com testes antes da implementação.

**Objetivo:** entregar as 17 melhorias de `features/futuras-entregas.md` em uma ordem que respeite as dependências técnicas, permita publicação incremental e torne cada avanço verificável no projeto.

**Abordagem aprovada:** construir primeiro a base de segurança e reprodutibilidade, depois estabilizar contrato e segurança, implementar as funcionalidades visíveis e finalizar a integração com o frontend e o roteiro da demo.

**Stack atual e prevista:** ASP.NET Core, .NET 8 migrando para .NET 10 LTS, Dapper, PostgreSQL, Docker Compose, MSTest, Testcontainers, OpenAPI e GitHub Actions.

**Documento de origem:** `features/futuras-entregas.md`.

## Restrições globais

- As 17 melhorias fazem parte da primeira demo.
- A ordem abaixo foi aprovada, mas cada decisão de implementação ainda marcada como pendente exige aprovação antes da execução.
- A etapa 0 é um pré-requisito transversal, não uma 18ª melhoria.
- Nenhum item será considerado concluído sem teste ou evidência reproduzível.
- Dados, senhas, tokens e contatos reais não podem aparecer em código, logs, imagens, pipelines ou demonstrações.
- Alterações de banco devem ser versionadas, repetíveis e validadas em PostgreSQL real.
- Funcionalidades de contatos devem preservar o isolamento entre contas.
- O cliente TypeScript e o modo simulado só podem ser consolidados depois da estabilização do contrato OpenAPI.
- O pipeline deve criar sua própria dependência PostgreSQL; não deve depender de um servidor de teste mantido manualmente.

## Legendas

### Status

| Status | Significado |
| --- | --- |
| Não iniciado | Não há implementação identificada no projeto. |
| Parcial | Existe uma base, mas ela não atende aos critérios da entrega. |
| Bloqueado | Uma dependência ou decisão impede a execução. |
| Concluído | Todos os critérios e evidências foram atendidos. |

### Severidade

| Avaliação | O que a severidade representa |
| --- | --- |
| Melhoria | Prioridade da mudança para a primeira demo. |
| Ganho | Impacto positivo esperado no projeto. |
| Risco | Impacto caso a implementação falhe ou seja inadequada. |
| Contra | Custo, complexidade ou efeito negativo introduzido. |

| Severidade | Interpretação |
| --- | --- |
| Alto | Afeta o caminho crítico, a segurança, a confiabilidade ou a viabilidade da demo. |
| Médio | Tem impacto relevante, mas existe contenção ou alternativa temporária. |
| Baixo | Efeito localizado, simples de corrigir ou sem bloqueio para a demo. |

## Fases de publicação

| Fase | Entregas | Resultado observável |
| --- | --- | --- |
| 0. Base verificável | Etapa 0 | Solução e imagem constroem sem dependências ocultas ou segredos versionados. |
| 1. Persistência protegida | Itens 1 a 4 | Regras, PostgreSQL e atualização de runtime protegidos por testes. |
| 2. Operação automatizada | Itens 5 a 7 | Imagem observável, testada ponta a ponta e validada em cada PR. |
| 3. Contrato e segurança | Itens 8 a 10 | API previsível para o frontend, sessão definida e senhas modernizadas. |
| 4. Funcionalidades visíveis | Itens 11 a 14 | Lixeira, favoritos, busca e proteção contra edição concorrente demonstráveis. |
| 5. Integração e demo | Itens 15 a 17 | Cliente gerado, mock e roteiro final reproduzível. |

## Dependências principais

```text
Etapa 0
  -> 1. Testes unitários
  -> 2. PostgreSQL + esquema + Compose
      -> 3. Testes de integração
          -> 4. .NET 10 LTS
              -> 5. Health checks e logs
                  -> 6. Smoke tests
                      -> 7. GitHub Actions

2 + 3
  -> 8. Contrato HTTP e ProblemDetails
      -> 9. Sessão e CORS
      -> 10. Senhas
      -> 11. Lixeira
      -> 12. Favoritos
      -> 13. Busca paginada
      -> 14. ETag
          -> 15. Cliente TypeScript
              -> 16. Modo simulado
                  -> 17. Demo no Swagger
```

## Pontos críticos de revisão

- PostgreSQL indisponível deve falhar no readiness e nos testes dependentes de banco, sem derrubar o liveness.
- Uma conta nunca pode consultar, alterar, excluir ou restaurar contatos de outra conta.
- Contatos desativados não podem aparecer em consultas comuns, mas devem aparecer na lixeira do proprietário.
- Login legado válido deve atualizar o hash sem impedir o acesso do usuário.
- Uma edição com versão desatualizada deve retornar `412 Precondition Failed` sem sobrescrever dados.

---

## Etapa 0 - Sanear a base antes das 17 melhorias

**Status atual:** Concluído  
**Papel:** pré-requisito transversal, não contabilizado entre as 17 melhorias.  
**Desbloqueia:** todos os itens.

### Checklist

- [x] Corrigir referências de projetos duplicadas ou apontando para caminhos inexistentes.
- [x] Confirmar que `dotnet restore` e `dotnet build` funcionam a partir da raiz.
- [x] Corrigir o Dockerfile para restaurar e publicar todos os projetos necessários.
- [x] Remover senha de banco e segredo JWT dos arquivos versionados.
- [x] Definir configurações locais seguras e valores injetados por ambiente.
- [x] Registrar a situação real: a origem atual é MySQL, apesar de o plano original citar SQL Server.
- [x] Confirmar que nenhuma alteração funcional foi introduzida nesta etapa.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Remove falhas básicas que tornariam qualquer pipeline ou imagem não reproduzível. |
| Ganho | Alto | Cria uma linha de base confiável para comparar as 17 entregas. |
| Risco | Alto | Corrigir referências sem validar a solução pode ocultar projetos ou dependências necessárias. |
| Contra | Médio | Consome tempo antes de qualquer funcionalidade visível na demo. |

### Evidência de conclusão

- [x] Build local limpo concluído a partir da raiz.
- [x] Build da imagem concluído sem arquivos ou passos manuais externos.
- [x] Busca por segredos conhecidos não encontra credenciais reais em arquivos versionados.

**Evidência registrada em 2026-12-19:** restore, build Release e `dotnet test` executados a partir da raiz; imagem `contacts-api:etapa0` construída sem cache com SDK .NET 8; valores comprometidos ausentes dos arquivos rastreados e da imagem; diff funcional de arquivos `.cs` e SQL vazio.

### Decisões

- [x] **DECISÃO APROVADA:** iniciar o PostgreSQL com dados fictícios novos, sem migrar os dados atuais do MySQL para a primeira demo.
- [x] **DECISÃO APROVADA:** remover todos os segredos versionados e rotacionar todos os valores atuais, mesmo que tenham sido usados somente no ambiente local.

---

## 1. Criar testes unitários com MSTest

**Origem:** melhoria principal 2.  
**Status atual:** Concluído.
**Depende de:** etapa 0.  
**Desbloqueia:** migração segura de banco, atualização do .NET e mudanças de regras.

### Checklist de entrega

- [x] Criar projetos de teste organizados por domínio e aplicação.
- [x] Configurar MSTest, FluentAssertions e mocks apenas onde houver dependência externa.
- [x] Cobrir validações de cadastro, autenticação e contatos.
- [x] Cobrir criação, atualização e desativação de contato.
- [x] Cobrir tentativas de operar sobre contato inexistente ou de outra conta.
- [x] Cobrir sucesso e erro do hash legado antes de modernizá-lo.
- [x] Executar toda a suíte sem banco, Docker ou rede.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Estabelece a primeira rede de proteção para as mudanças seguintes. |
| Ganho | Alto | Detecta regressões de regras em segundos e separa falha lógica de falha de infraestrutura. |
| Risco | Médio | Testes muito acoplados à implementação podem dificultar refatorações sem proteger comportamento real. |
| Contra | Médio | Exige preparar dependências e dados de teste antes de produzir mudança visível. |

### Como verificar no projeto

- [x] `dotnet test` executa os testes unitários sem PostgreSQL.
- [x] Uma alteração proposital em validação faz ao menos um teste falhar.
- [x] Os nomes dos testes descrevem cenário, ação e resultado esperado.

**Evidência registrada em 2026-12-19:** `dotnet restore`, build Release e 62 testes unitários executados sem banco, Docker ou rede; Auth Application 98,27% de linhas e 85,71% de branches, Auth Domain 94,73% e 100%, Contact Application 100% e 100%, Contact Domain 91,30% e 90%; remoção temporária da validação de nome fez os dois casos esperados falharem e foi restaurada; imagem `contacts-api:etapa1` construída sem cache.

### Decisões

- [x] **DECISÃO APROVADA:** exigir no mínimo 80% de cobertura de linhas e 70% de branches em Domain e Application, sem contabilizar DTOs passivos, configurações, migrations ou código gerado; os cenários críticos continuam obrigatórios independentemente da cobertura.
- [x] **DECISÃO APROVADA:** separar os testes em `Contacts.Auth.UnitTests` e `Contacts.Contact.UnitTests`, reunindo Domain e Application por módulo; criar `Contacts.Core.UnitTests` somente quando houver comportamento relevante no Core.

---

## 2. Migrar para PostgreSQL, versionar o esquema e subir com Docker Compose

**Origem:** melhoria principal 1.  
**Status inicial:** Parcial; Npgsql e uma estratégia PostgreSQL existem, mas a fábrica não a seleciona.  
**Depende de:** etapas 0 e 1.  
**Desbloqueia:** integração real, readiness, CI, lixeira, favoritos, paginação e concorrência.

### Checklist de entrega

- [ ] Escolher e documentar o mecanismo de versionamento do esquema.
- [ ] Criar a primeira versão do esquema com usuários, contatos, chaves, índices e auditoria.
- [ ] Adicionar PostgreSQL à fábrica de conexões.
- [ ] Adaptar o tratamento de UUID para valores `Guid` retornados pelo Npgsql.
- [ ] Adaptar booleanos, nomes de tabelas e colunas e busca textual ao PostgreSQL.
- [ ] Validar `TransactionScope` com Npgsql ou aprovar uma alternativa explícita.
- [ ] Definir datas em UTC e validar o tipo PostgreSQL adotado.
- [ ] Criar Compose com API, PostgreSQL, health check e volume configurável.
- [ ] Garantir que um clone novo aplique o esquema sem criação manual de tabelas.
- [ ] Validar vínculos, UUIDs e registros desativados caso haja migração de dados.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Elimina a dependência de banco preparado manualmente e padroniza o ambiente. |
| Ganho | Alto | Permite reproduzir localmente o mesmo banco usado por testes e pipeline. |
| Risco | Alto | Diferenças de UUID, booleano, `LIKE`, transação e convenção de nomes podem quebrar leitura ou escrita. |
| Contra | Alto | É uma mudança ampla de infraestrutura e pode exigir migração ou descarte consciente dos dados atuais. |

### Como verificar no projeto

- [ ] `docker compose up` inicia banco e API em um clone limpo.
- [ ] Cadastro, login e CRUD de contatos funcionam no PostgreSQL.
- [ ] Reiniciar os contêineres preserva dados quando o volume estiver habilitado.
- [ ] Aplicar o esquema mais de uma vez não corrompe nem duplica objetos.

### Decisões

- [x] **DECISÃO APROVADA:** usar DbUp em um projeto executável dedicado, com scripts SQL imutáveis e registro das migrations aplicadas.
- [x] **DECISÃO APROVADA:** usar PostgreSQL 17, compatível com a versão já instalada no servidor de desenvolvimento em `devdalben.com`, mantendo a linha major fixa.
- [x] **DECISÃO APROVADA:** iniciar o PostgreSQL com dados fictícios, sem migrar os dados atuais do MySQL, conforme D0.1.
- [x] **DECISÃO APROVADA:** usar PostgreSQL 17 efêmero e isolado no desenvolvimento local e no CI; na VPS, usar o PostgreSQL 17 existente com um database exclusivo, um usuário de migration com permissões de DDL e outro usuário de runtime limitado às operações de dados necessárias pela API. O PostgreSQL, o migrator e a API compartilharão uma rede Docker externa e usarão DNS interno e a porta `5432`, sem publicar a porta do banco para a internet.

---

## 3. Criar testes de integração com a API e PostgreSQL real

**Origem:** melhoria principal 3.  
**Status inicial:** Não iniciado.  
**Depende de:** itens 1 e 2.  
**Desbloqueia:** atualização do runtime, funcionalidades persistidas e pipeline confiável.

### Checklist de entrega

- [ ] Criar projeto de integração com `WebApplicationFactory`.
- [ ] Subir uma instância PostgreSQL isolada e aplicar o mesmo esquema da aplicação.
- [ ] Garantir isolamento de dados entre testes e execuções paralelas.
- [ ] Testar cadastro, autenticação e autorização real por JWT.
- [ ] Provar que uma conta não lê nem altera contatos de outra.
- [ ] Provar que contatos desativados não aparecem nas consultas comuns.
- [ ] Testar erros de banco e contratos HTTP relevantes sem expor detalhes internos.
- [ ] Registrar diagnóstico suficiente quando o contêiner ou a aplicação não iniciar.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Valida conjuntamente HTTP, autenticação, Dapper, esquema e PostgreSQL. |
| Ganho | Alto | Detecta incompatibilidades que os testes unitários não conseguem observar. |
| Risco | Alto | Estado compartilhado ou inicialização instável pode produzir testes intermitentes. |
| Contra | Médio | A suíte será mais lenta e exigirá Docker disponível no ambiente de execução. |

### Como verificar no projeto

- [ ] A suíte inicia sem banco instalado manualmente.
- [ ] Os dois cenários críticos de isolamento e exclusão lógica passam repetidamente.
- [ ] Uma incompatibilidade proposital no esquema faz o teste correspondente falhar.

### Decisões

- [x] **DECISÃO APROVADA:** usar Testcontainers localmente e no CI, com PostgreSQL 17 isolado por execução e aplicação das mesmas migrations DbUp, sem utilizar a VPS nos testes.
- [x] **DECISÃO APROVADA:** executar os testes de integração serialmente; como o projeto é pequeno, evitar a complexidade de paralelismo até que o tempo da suíte demonstre uma necessidade real.

---

## 4. Atualizar para .NET 10 LTS

**Origem:** melhoria principal 6.  
**Status inicial:** Não iniciado; todos os projetos e a imagem usam .NET 8.  
**Depende de:** itens 1 a 3.  
**Desbloqueia:** padronização final do runtime usado nas demais entregas.

### Checklist de entrega

- [ ] Fixar o SDK .NET 10 usado pelo repositório.
- [ ] Atualizar os `TargetFramework` de todos os projetos.
- [ ] Atualizar imagens de build e runtime.
- [ ] Atualizar pacotes incompatíveis ou fora de suporte.
- [ ] Remover dependências antigas que não sejam necessárias no ASP.NET Core atual.
- [ ] Executar testes unitários e de integração sem alterar comportamento funcional.
- [ ] Registrar mudanças incompatíveis encontradas e a solução aprovada para cada uma.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Coloca a demo na versão LTS definida pelo plano. |
| Ganho | Médio | Amplia suporte, correções e previsibilidade do ambiente de publicação. |
| Risco | Alto | Atualizar runtime, pacotes e imagem ao mesmo tempo pode introduzir regressões difíceis de localizar sem testes. |
| Contra | Médio | Pode exigir mudanças sem valor visual imediato e ajustes de dependências antigas. |

### Como verificar no projeto

- [ ] SDK, build, testes e imagem reportam .NET 10.
- [ ] Não há projeto produtivo ainda direcionado a .NET 8.
- [ ] Os fluxos existentes mantêm o mesmo resultado antes e depois da atualização.

### Decisões

- [x] **DECISÃO APROVADA:** fazer atualização controlada, alterando somente pacotes ligados ao .NET 10, incompatíveis, obsoletos ou com vulnerabilidades conhecidas; remover dependências antigas desnecessárias sem combinar upgrades não relacionados.
- [x] **DECISÃO APROVADA:** fixar a feature band do SDK no `global.json` e usar `rollForward: latestPatch`, mantendo o CI e o desenvolvimento na mesma faixa com patches compatíveis.

---

## 5. Adicionar health checks e logs estruturados

**Origem:** melhoria principal 11.  
**Status inicial:** Parcial; existem níveis básicos de log, mas não health checks, correlação ou registros estruturados da aplicação.  
**Depende de:** itens 2 a 4.  
**Desbloqueia:** orquestração confiável, diagnóstico de smoke tests e pipeline.

### Checklist de entrega

- [ ] Criar endpoint de liveness independente do PostgreSQL.
- [ ] Criar endpoint de readiness que valide a disponibilidade do PostgreSQL.
- [ ] Adicionar identificador de correlação por requisição e retorná-lo de forma definida.
- [ ] Registrar início, falha e duração das operações relevantes com campos estruturados.
- [ ] Impedir logs de senhas, hashes, tokens e dados pessoais de contatos.
- [ ] Registrar exceções no servidor sem devolver detalhes técnicos ao cliente.
- [ ] Integrar os health checks ao Compose e à imagem.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Diferencia processo vivo de aplicação pronta e cria rastreabilidade operacional. |
| Ganho | Alto | Reduz o tempo para diagnosticar falhas locais, no CI e durante a demo. |
| Risco | Alto | Logs mal configurados podem vazar credenciais, tokens ou dados pessoais. |
| Contra | Médio | Aumenta volume de logs e requer critérios de retenção e nível por ambiente. |

### Como verificar no projeto

- [ ] Liveness responde quando a API está ativa mesmo com banco indisponível.
- [ ] Readiness falha enquanto o PostgreSQL está indisponível e recupera depois.
- [ ] Uma requisição pode ser rastreada pelo mesmo identificador sem dados sensíveis no log.

### Decisões

- [x] **DECISÃO APROVADA:** usar o `ILogger` nativo com formatação JSON no `stdout` do contêiner, sem adicionar provider ou destino externo na primeira demo.
- [x] **DECISÃO APROVADA:** sempre gerar o identificador de correlação na API, incluí-lo nos logs e devolvê-lo em um header de resposta; não aceitar identificadores arbitrários enviados pelo cliente.

---

## 6. Criar smoke tests contra a API empacotada

**Origem:** melhoria principal 4.  
**Status inicial:** Não iniciado.  
**Depende de:** itens 2, 4 e 5.  
**Desbloqueia:** validação da imagem no GitHub Actions.

### Checklist de entrega

- [ ] Construir e iniciar a imagem da API com PostgreSQL em ambiente limpo.
- [ ] Aguardar readiness antes de executar o fluxo.
- [ ] Cadastrar uma conta fictícia.
- [ ] Autenticar e obter credencial temporária.
- [ ] Criar e listar um contato fictício.
- [ ] Falhar com diagnóstico claro quando imagem, esquema, readiness ou fluxo essencial falhar.
- [ ] Manter o smoke curto e sem duplicar toda a suíte de integração.
- [ ] Acrescentar somente o caminho principal das funcionalidades novas relevantes para a demo.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Prova que o artefato empacotado realmente inicia e atende ao fluxo essencial. |
| Ganho | Alto | Detecta erros de Dockerfile, configuração e inicialização que outras suítes não cobrem. |
| Risco | Médio | Repetir muitos cenários torna o smoke lento, frágil e redundante. |
| Contra | Médio | Exige construir imagem e coordenar múltiplos processos antes da execução. |

### Como verificar no projeto

- [ ] O smoke usa a imagem, não `dotnet run`.
- [ ] O teste conclui o fluxo essencial sem estado preparado manualmente.
- [ ] Uma imagem inválida ou API sem readiness produz falha determinística.

### Decisões

- [x] **DECISÃO APROVADA:** implementar o smoke em um projeto .NET separado com MSTest e `HttpClient`, sem referência aos projetos produtivos e tratando a API empacotada como caixa-preta por URL.
- [x] **DECISÃO APROVADA:** executar um fluxo linear com readiness, cadastro, login, `/api/me`, criação, favorito, busca paginada, atualização com ETag, tentativa desatualizada recebendo `412`, exclusão, lixeira e restauração; manter o isolamento entre contas na suíte de integração.

---

## 7. Automatizar build, testes e entrega com GitHub Actions

**Origem:** melhoria principal 5.  
**Status inicial:** Não iniciado.  
**Depende de:** itens 1 a 6.  
**Desbloqueia:** validação automática de todas as funcionalidades posteriores.

### Checklist de entrega

- [ ] Criar workflow para restaurar e compilar a solução.
- [ ] Executar testes unitários em cada PR.
- [ ] Disponibilizar PostgreSQL no próprio runner para os testes de integração.
- [ ] Executar testes de integração e publicar diagnóstico de falhas.
- [ ] Construir a imagem e executar o smoke antes de qualquer publicação.
- [ ] Usar permissões mínimas e segredos do GitHub somente quando necessários.
- [ ] Definir cache sem comprometer a reprodutibilidade.
- [ ] Definir política de publicação da imagem e ambientes protegidos, se aplicável.
- [ ] Exibir claramente qual etapa bloqueou a entrega.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Transforma build e testes em condição automática de publicação. |
| Ganho | Alto | Produz evidência repetível de que cada PR preserva a primeira demo. |
| Risco | Alto | Dependência de servidor PostgreSQL externo ou credenciais manuais tornaria o pipeline instável e inseguro. |
| Contra | Médio | Aumenta tempo e consumo de minutos de CI, especialmente com imagem e integração. |

### Como verificar no projeto

- [ ] Um PR executa build, unitários, integração, imagem e smoke sem preparação manual.
- [ ] O PostgreSQL é criado e descartado pelo próprio job.
- [ ] Uma falha de teste impede as etapas de publicação.

### Decisões

- [x] **DECISÃO APROVADA:** executar o workflow completo em pull requests para `master`, pushes em `master` e acionamento manual por `workflow_dispatch`.
- [x] **DECISÃO APROVADA:** publicar imagem privada no GitHub Container Registry, com tag imutável baseada no SHA do commit e tag móvel `demo`, sem depender de `latest`.
- [x] **DECISÃO APROVADA:** manter somente o ambiente `development` e fazer deploy automático após o pipeline aprovado em `master` para `contacts-api.devdalben.com`; a configuração de DNS e proxy na Cloudflare será realizada pelo responsável quando a publicação estiver pronta.

---

## 8. Padronizar erros HTTP e estabilizar o contrato OpenAPI

**Origem:** melhoria principal 9 e pré-requisito da melhoria complementar 1.  
**Status inicial:** Parcial; Swagger existe, mas as respostas usam `IActionResult` e envelopes anônimos inconsistentes.  
**Depende de:** itens 3, 4 e 7.  
**Desbloqueia:** sessão previsível, cliente TypeScript, mock e tratamento uniforme no frontend.

### Checklist de entrega

- [ ] Declarar DTOs públicos distintos para entrada, saída e erros.
- [ ] Remover dados controlados pelo servidor dos modelos de entrada, incluindo o proprietário do contato.
- [ ] Declarar códigos e tipos de resposta de cada operação priorizada.
- [ ] Definir nomes de operação OpenAPI estáveis.
- [ ] Usar `ProblemDetails` para validação, recurso inexistente, conflito e falha interna no escopo aprovado.
- [ ] Retornar `404` quando o contato não existir ou não estiver acessível.
- [ ] Não devolver mensagem técnica de exceção ao cliente.
- [ ] Preservar ou migrar contratos antigos conforme decisão explícita.
- [ ] Adicionar testes de contrato para corpos, códigos e content types.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Troca respostas implícitas e inconsistentes por contrato público documentado. |
| Ganho | Alto | Permite gerar cliente e tratar erros no frontend sem adivinhação. |
| Risco | Alto | Alterar rotas antigas sem estratégia pode quebrar consumidores existentes. |
| Contra | Alto | Exige revisar controllers, DTOs, respostas e testes antes das funcionalidades visíveis. |

### Como verificar no projeto

- [ ] O documento OpenAPI contém schemas e códigos reais, sem envelopes anônimos nas operações migradas.
- [ ] Validação, inexistência e erro interno retornam formatos previsíveis.
- [ ] Detalhes internos aparecem apenas no log correlacionado.

### Decisões

- [x] **DECISÃO APROVADA:** aplicar `ProblemDetails` em todas as rotas antes da primeira demo, mantendo um único formato para validação, recurso inexistente, conflito, falha de autenticação e erro interno.
- [x] **DECISÃO APROVADA:** substituir o contrato atual, sem camada de compatibilidade, por um contrato único sob `/api/v1` e remover os envelopes anônimos `success/data/errors`.
- [x] **DECISÃO APROVADA:** usar rotas REST em minúsculas, substantivos no plural e sem nomes de métodos, com autenticação em `/api/v1/auth/register` e `/api/v1/auth/login`, sessão em `/api/v1/me` e `operationId` estável em camelCase orientado à ação.

---

## 9. Definir o fluxo de sessão no navegador

**Origem:** melhoria complementar 3.  
**Status inicial:** Parcial; JWT e CORS fixo para `http://localhost:4200` existem, mas não há `/api/me`.  
**Depende de:** item 8.  
**Desbloqueia:** integração real do frontend, cliente gerado e tratamento central de `401`.

### Checklist de entrega

- [ ] Criar `GET /api/me` com DTO público da conta autenticada.
- [ ] Definir respostas para token ausente, inválido, expirado e usuário inexistente.
- [ ] Configurar origens CORS por ambiente, sem wildcard combinado com credenciais.
- [ ] Documentar como o frontend envia a credencial e reage a `401`.
- [ ] Validar assinatura, expiração e configurações obrigatórias do JWT.
- [ ] Remover segredo JWT de arquivos versionados.
- [ ] Testar recarga da página e sessão expirada.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Cria uma fonte explícita para identificar a sessão ativa. |
| Ganho | Alto | Torna recarga, proteção de rotas e expiração previsíveis no frontend. |
| Risco | Alto | Configuração incorreta de token ou CORS pode bloquear a integração ou ampliar exposição. |
| Contra | Médio | Exige coordenar decisões entre backend, frontend e ambientes. |

### Como verificar no projeto

- [ ] Token válido retorna a conta correta em `/api/me`.
- [ ] Token expirado retorna `401` no contrato definido.
- [ ] Somente origens configuradas para o ambiente recebem autorização CORS.

### Decisões

- [x] **DECISÃO APROVADA:** autenticar o navegador com cookies `HttpOnly` e `Secure`, sem disponibilizar os tokens ao JavaScript; a implementação deve incluir proteção CSRF e envio de credenciais somente para origens aprovadas.
- [x] **DECISÃO APROVADA:** usar uma lista CORS exata por ambiente, configurada externamente e sem wildcard; permitir `https://contacts.devdalben.com` no ambiente publicado e a origem local aprovada somente em Development.
- [x] **DECISÃO APROVADA:** usar access token com validade de 15 minutos e refresh token com validade de 7 dias.
- [x] **DECISÃO APROVADA:** usar cookies host-only de `contacts-api.devdalben.com`, sem atributo `Domain`, com `Secure`, `HttpOnly` e `SameSite=Strict`; restringir o refresh cookie às rotas de autenticação e habilitar credenciais CORS somente para a origem aprovada.
- [x] **DECISÃO APROVADA:** armazenar apenas o hash do refresh token, rotacioná-lo em cada uso, agrupar tokens por família e revogar toda a família quando houver reutilização; o logout revoga a sessão atual e nenhum token é devolvido no corpo da resposta.
- [x] **DECISÃO APROVADA:** exigir antiforgery token em header nas operações que alteram dados; o frontend mantém o token de requisição em memória e a API mantém o cookie antiforgery host-only.

---

## 10. Modernizar o armazenamento de senhas

**Origem:** melhoria principal 10.  
**Status inicial:** Parcial; existe HMAC-SHA512 com salt, sem fator de trabalho ou versão de formato.  
**Depende de:** itens 1, 3 e 8.  
**Desbloqueia:** autenticação adequada para a demo e evolução futura do algoritmo.

### Checklist de entrega

- [ ] Escolher um hasher de senha com fator de trabalho configurável.
- [ ] Versionar ou identificar o formato do hash armazenado.
- [ ] Gerar hashes novos apenas no formato moderno.
- [ ] Validar o hash legado durante a transição.
- [ ] Após login legado válido, recalcular e persistir o hash moderno.
- [ ] Usar comparação resistente a timing attacks onde aplicável.
- [ ] Não registrar senha, hash ou salt.
- [ ] Testar login moderno, login legado válido, senha incorreta e atualização do hash.
- [ ] Corrigir ou remover o fluxo incompleto de reset de senha conforme escopo aprovado.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Substitui um hash rápido por mecanismo apropriado para senhas. |
| Ganho | Alto | Reduz impacto de vazamento do banco e permite evolução gradual sem reset geral. |
| Risco | Alto | Identificação incorreta do formato legado pode bloquear contas ou aceitar validação indevida. |
| Contra | Médio | Login passa a consumir mais CPU e a transição mantém dois formatos temporariamente. |

### Como verificar no projeto

- [ ] Cadastro novo nunca grava o formato legado.
- [ ] Primeiro login legado válido atualiza o hash; o segundo usa somente o novo formato.
- [ ] Senha incorreta não altera dados nem revela qual formato está armazenado.

### Decisões

- [x] **DECISÃO APROVADA:** usar `PasswordHasher<TUser>` do ASP.NET Core, com formato versionado e rehash progressivo após login legado válido.
- [x] **DECISÃO APROVADA:** iniciar com 210.000 iterações em desenvolvimento e na VPS, medir o tempo de hash no servidor e ajustar para aproximadamente 150 a 250 ms; testes comuns podem usar custo reduzido, mantendo testes específicos de compatibilidade com a configuração real.
- [x] **DECISÃO APROVADA:** remover o código incompleto de reset de senha e manter recuperação de senha fora da primeira demo; preservar apenas o login legado e sua atualização segura para o formato novo.

---

## 11. Adicionar lixeira de contatos com opção de restaurar

**Origem:** melhoria complementar 4.  
**Status inicial:** Parcial; exclusão lógica e filtro de registros ativos já existem.  
**Depende de:** itens 2, 3, 8 e 9.  
**Desbloqueia:** principal fluxo funcional da primeira demo.

### Checklist de entrega

- [ ] Criar consulta de contatos desativados restrita ao proprietário.
- [ ] Criar operação de restauração restrita ao proprietário.
- [ ] Definir comportamento ao excluir contato já excluído.
- [ ] Definir comportamento ao restaurar contato ativo ou inexistente.
- [ ] Preservar auditoria de exclusão e registrar auditoria de restauração.
- [ ] Garantir que consultas comuns continuem ocultando desativados.
- [ ] Testar tentativa de listar ou restaurar contato de outra conta.
- [ ] Documentar operações, respostas e exemplos no OpenAPI.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Reaproveita a exclusão lógica para criar um fluxo visível e recuperável. |
| Ganho | Alto | Demonstra valor funcional e isolamento entre duas contas com pouco retrabalho de domínio. |
| Risco | Alto | Uma consulta ou restauração sem filtro de proprietário expõe ou altera dados de outra conta. |
| Contra | Médio | Adiciona estados e decisões para operações repetidas ou concorrentes. |

### Como verificar no projeto

- [ ] Excluir remove o contato da lista comum e o adiciona à lixeira do proprietário.
- [ ] Restaurar devolve o contato à lista comum.
- [ ] Segunda conta não vê nem restaura o contato excluído da primeira.

### Decisões

- [x] **DECISÃO APROVADA:** manter contatos indefinidamente na lixeira durante a primeira demo; retenção configurável e exclusão permanente ficam como evolução futura.
- [x] **DECISÃO APROVADA:** tornar a restauração idempotente; restaurar um contato já ativo retorna sucesso sem alterar novamente sua auditoria.
- [x] **DECISÃO APROVADA:** tornar a exclusão idempotente; excluir novamente um contato já desativado retorna sucesso sem alterar a auditoria original, enquanto contato inexistente ou pertencente a outra conta retorna `404` sem revelar sua existência.

---

## 12. Adicionar favoritos aos contatos

**Origem:** melhoria principal 7.  
**Status inicial:** Não iniciado.  
**Depende de:** itens 2, 3, 8 e 9.  
**Desbloqueia:** filtro visível adicional para frontend e demo.

### Checklist de entrega

- [ ] Versionar a alteração de esquema necessária para favoritos.
- [ ] Definir valor padrão para contatos existentes e novos.
- [ ] Criar operação para marcar e desmarcar favorito.
- [ ] Impedir alteração de contato pertencente a outra conta.
- [ ] Adicionar filtro de favoritos sem incluir contatos desativados.
- [ ] Incluir o estado de favorito nos DTOs e no OpenAPI.
- [ ] Testar marcação, desmarcação, repetição e isolamento entre contas.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Médio | Adiciona uma organização simples e demonstrável à agenda. |
| Ganho | Médio | Aumenta valor visual e exercita evolução de esquema, contrato e cliente. |
| Risco | Médio | Filtros combinados podem incluir excluídos ou dados de outra conta se a consulta estiver incorreta. |
| Contra | Baixo | Acrescenta campo, operação e filtro que precisarão ser mantidos em todas as representações. |

### Como verificar no projeto

- [ ] Marcar e desmarcar atualiza imediatamente a consulta do proprietário.
- [ ] O filtro retorna somente favoritos ativos da conta autenticada.
- [ ] Operações repetidas seguem o contrato aprovado.

### Decisões

- [x] **DECISÃO APROVADA:** usar `PATCH /api/v1/contacts/{id}/favorite` com corpo tipado `{ "isFavorite": boolean }`; a operação será idempotente e terá `operationId` `setContactFavorite`, sem implementar JSON Patch genérico.
- [x] **DECISÃO APROVADA:** favoritos aparecem somente quando o filtro explícito `favorite=true` for solicitado; a ordenação padrão não prioriza favoritos automaticamente.

---

## 13. Adicionar busca paginada e ordenação previsível

**Origem:** melhoria principal 8.  
**Status inicial:** Parcial; há filtro com `LIKE`, sem wildcard garantido, paginação ou `ORDER BY`.  
**Depende de:** itens 2, 3, 8, 11 e 12.  
**Desbloqueia:** navegação estável, mock realista e contrato de listagem para o cliente.

### Checklist de entrega

- [ ] Definir formato da paginação e metadados de resposta.
- [ ] Definir página inicial, tamanho padrão e tamanho máximo.
- [ ] Buscar por nome, telefone e e-mail com parâmetros seguros.
- [ ] Definir sensibilidade a maiúsculas, acentos e espaços.
- [ ] Aplicar ordenação determinística com critério de desempate.
- [ ] Restringir os campos e direções de ordenação aceitos.
- [ ] Combinar busca, favoritos e estado ativo sem quebrar isolamento por conta.
- [ ] Criar índices sustentados pelas consultas aprovadas.
- [ ] Testar página vazia, última página, limite máximo e ordenação com valores iguais.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Substitui uma listagem sem ordem por navegação previsível e limitada. |
| Ganho | Alto | Melhora experiência e evita carregar agendas inteiras em uma resposta. |
| Risco | Alto | Ordenação dinâmica sem lista permitida pode causar SQL inseguro ou consultas caras. |
| Contra | Médio | Introduz metadados, parâmetros, índices e casos de borda no contrato. |

### Como verificar no projeto

- [ ] Repetir a mesma consulta sem mudanças retorna a mesma ordem.
- [ ] Tamanho acima do máximo segue o comportamento aprovado.
- [ ] Busca parcial encontra os campos aprovados sem interpolar SQL.
- [ ] Paginação nunca mistura contatos de outra conta ou desativados.

### Decisões

- [x] **DECISÃO APROVADA:** usar paginação por número e offset, com parâmetros `page` e `pageSize`.
- [x] **DECISÃO APROVADA:** iniciar em `page=1`, usar `pageSize=20` por padrão e limitar a `100`; valores inválidos retornam `400 ProblemDetails`.
- [x] **DECISÃO APROVADA:** permitir ordenação por `name`, `createdAt` e `updatedAt`, nas direções `asc` e `desc`; a agenda ativa usa `name asc, id asc` e a lixeira usa `deletedAt desc, id asc`, sempre por mapeamento seguro de campos.
- [x] **DECISÃO APROVADA:** ignorar caixa e acentos, remover espaços externos, buscar parcialmente por nome e e-mail e normalizar telefone para dígitos; usar recursos do PostgreSQL como `ILIKE` e `unaccent` sem SQL dinâmico ou otimização prematura.

---

## 14. Evitar que uma edição sobrescreva outra silenciosamente

**Origem:** melhoria complementar 5.  
**Status inicial:** Não iniciado; há `UpdateDate`, mas não existe token de concorrência.  
**Depende de:** itens 2, 3, 8 e 13.  
**Desbloqueia:** contrato final de atualização para o cliente TypeScript.

### Checklist de entrega

- [ ] Definir um token de versão confiável e persistido para contatos.
- [ ] Expor a versão atual como `ETag` nas respostas definidas.
- [ ] Exigir `If-Match` na atualização conforme o escopo aprovado.
- [ ] Fazer a atualização atômica condicionada à versão e ao proprietário.
- [ ] Retornar `412 Precondition Failed` quando a versão estiver desatualizada.
- [ ] Diferenciar conflito de versão, recurso inexistente e acesso a recurso de outra conta sem vazar existência.
- [ ] Atualizar OpenAPI, cliente e exemplos com o uso de headers.
- [ ] Testar duas leituras seguidas de duas atualizações concorrentes.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Impede perda silenciosa de alterações entre abas ou dispositivos. |
| Ganho | Alto | Torna conflitos explícitos e recuperáveis pelo frontend. |
| Risco | Alto | Usar timestamp com precisão inadequada ou comparação não atômica pode dar falsa proteção. |
| Contra | Alto | Todos os consumidores de atualização precisam armazenar e enviar a versão correta. |

### Como verificar no projeto

- [ ] A primeira atualização com versão atual é aceita e gera nova versão.
- [ ] A segunda atualização com a versão antiga recebe `412` e não altera os dados.
- [ ] Atualização continua restrita ao proprietário do contato.

### Decisões

- [x] **DECISÃO APROVADA:** usar coluna `bigint` explícita, iniciada em `1` e incrementada atomicamente, como versão do contato e origem do ETag forte.
- [x] **DECISÃO APROVADA:** exigir `If-Match` desde o novo contrato em `PUT /api/v1/contacts/{id}` e `PATCH /api/v1/contacts/{id}/favorite`; ausência retorna `428 Precondition Required` e versão desatualizada retorna `412 Precondition Failed`. Exclusão e restauração permanecem idempotentes e fora desse requisito.
- [x] **DECISÃO APROVADA:** ao receber `412`, o frontend preserva temporariamente a tentativa, recarrega a versão atual e informa o conflito para o usuário refazer a alteração, sem merge ou sobrescrita automática.

---

## 15. Gerar tipos e cliente TypeScript a partir do OpenAPI

**Origem:** melhoria complementar 1.  
**Status inicial:** Parcial; Swagger existe, mas não há cliente e o contrato atual não é suficientemente explícito.  
**Depende de:** itens 8 a 14.  
**Desbloqueia:** integração tipada do frontend e modo simulado alinhado ao contrato.

### Checklist de entrega

- [ ] Confirmar que os DTOs, códigos e nomes de operação necessários estão estáveis.
- [ ] Escolher gerador compatível com a stack do frontend.
- [ ] Fixar versão e configuração do gerador.
- [ ] Gerar tipos de entrada, saída, paginação, `ProblemDetails` e sessão.
- [ ] Gerar operações de autenticação, contatos, lixeira, favoritos e atualização concorrente.
- [ ] Definir como headers de autenticação, correlação, `ETag` e `If-Match` serão expostos.
- [ ] Automatizar verificação de que o cliente está sincronizado com o OpenAPI.
- [ ] Documentar regeneração sem edição manual dos arquivos gerados.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Remove duplicação manual dos contratos entre backend e frontend. |
| Ganho | Alto | Erros de integração aparecem em geração ou compilação, não somente em execução. |
| Risco | Alto | Gerar antes da estabilização do OpenAPI cria churn e pode cristalizar contratos ruins. |
| Contra | Médio | Introduz ferramenta, configuração e código gerado no fluxo de desenvolvimento. |

### Como verificar no projeto

- [ ] Gerar duas vezes sem mudança no OpenAPI não produz diff.
- [ ] Mudança intencional de contrato produz alteração correspondente no cliente.
- [ ] O frontend compila usando os tipos e operações gerados, sem cópias manuais equivalentes.

### Decisões e dúvidas para aprovação

- [x] **DECISÃO APROVADA:** usar Angular 22 na versão estável atual `22.3.4`, alinhando Angular core e CLI e mantendo patches fixados pelo lockfile; não usar tags flutuantes de pré-release.
- [x] **DECISÃO APROVADA:** usar `npm` e versionar `package-lock.json`, com versões reproduzíveis das ferramentas de geração.
- [x] **DECISÃO APROVADA:** manter o frontend Angular em um repositório separado do backend.
- [x] **DECISÃO APROVADA:** usar `@openapitools/openapi-generator-cli` como `devDependency` fixada pelo `package-lock.json`, com o generator `typescript-angular`.
- [x] **DECISÃO APROVADA:** versionar o snapshot OpenAPI e o cliente gerado no repositório frontend, em diretórios próprios, sem editar manualmente os arquivos gerados.
- [x] **DECISÃO APROVADA:** usar um comando explícito `npm run generate:api`; o CI regenera o cliente a partir de um artefato OpenAPI identificado pelo SHA da API e falha quando houver diff não versionado.

---

## 16. Criar um modo simulado para desenvolver o frontend sem subir o backend

**Origem:** melhoria complementar 2.  
**Status inicial:** Não iniciado.  
**Depende de:** itens 8, 9 e 15.  
**Desbloqueia:** desenvolvimento e demonstração de estados difíceis sem infraestrutura completa.

### Checklist de entrega

- [ ] Escolher a tecnologia de mock compatível com a stack do frontend.
- [ ] Reutilizar contratos e exemplos do OpenAPI sempre que a ferramenta permitir.
- [ ] Simular agenda vazia, dados preenchidos, lixeira e favoritos.
- [ ] Simular validação inválida, `401`, `404`, `412` e `500`.
- [ ] Simular resposta lenta e indisponibilidade de rede.
- [ ] Permitir trocar entre mock e API real por configuração explícita.
- [ ] Impedir que o modo simulado seja ativado acidentalmente em publicação real.
- [ ] Manter o mesmo cliente e os mesmos tipos nos dois modos.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Médio | Desacopla desenvolvimento visual da disponibilidade do backend. |
| Ganho | Alto | Permite demonstrar estados de erro e borda de forma rápida e repetível. |
| Risco | Médio | Mock mantido manualmente pode divergir da API e criar falsa confiança. |
| Contra | Médio | Adiciona cenários e dados duplicados se não for derivado do contrato. |

### Como verificar no projeto

- [ ] O frontend executa os cenários aprovados sem API ou PostgreSQL ativos.
- [ ] Trocar para API real não exige mudar componentes ou tipos.
- [ ] CI detecta divergência relevante entre mock e OpenAPI quando tecnicamente possível.

### Decisões

- [x] **DECISÃO APROVADA:** usar MSW v2, interceptando as requisições do cliente Angular e reutilizando os tipos gerados sempre que possível, sem criar services falsos paralelos.
- [x] **DECISÃO APROVADA:** permitir os cenários de fluxo normal, agenda vazia, validação `400`, sessão ausente ou expirada `401`, contato inexistente `404`, conflito `412`, falha interna `500`, resposta lenta e rede indisponível; o seletor existe somente em desenvolvimento.
- [x] **DECISÃO APROVADA:** iniciar cada cenário com dataset determinístico, permitir alterações somente em memória durante a sessão e fornecer reset no modo simulado; não persistir o estado no `localStorage`.

---

## 17. Preparar uma demo reproduzível no Swagger

**Origem:** melhoria principal 12.  
**Status inicial:** Parcial; Swagger existe em Development, mas faltam exemplos, contas fictícias e roteiro.  
**Depende de:** todos os itens anteriores.  
**Desbloqueia:** primeira demo completa e repetível.

### Checklist de entrega

- [ ] Disponibilizar Swagger somente nos ambientes aprovados.
- [ ] Adicionar exemplos de requisição e resposta sem dados reais.
- [ ] Preparar duas contas fictícias reproduzíveis.
- [ ] Preparar contatos fictícios que demonstrem busca, favoritos, lixeira e paginação.
- [ ] Documentar autenticação Bearer e uso de `ETag`/`If-Match`.
- [ ] Criar roteiro curto no README com início, validações e encerramento.
- [ ] Demonstrar cadastro ou login, criação, listagem, busca e favorito.
- [ ] Demonstrar exclusão, lixeira e restauração.
- [ ] Trocar de conta para provar isolamento.
- [ ] Demonstrar conflito de edição com `412`.
- [ ] Executar o mesmo roteiro pelo frontend quando a integração estiver pronta.
- [ ] Validar o roteiro em ambiente limpo usando somente instruções versionadas.

### Avaliação

| Categoria | Severidade | Avaliação |
| --- | --- | --- |
| Melhoria | Alto | Consolida as 17 entregas em uma narrativa verificável por qualquer avaliador. |
| Ganho | Alto | Reduz improviso e prova reprodutibilidade, segurança e valor funcional. |
| Risco | Alto | Seed não idempotente, Swagger indisponível ou configuração manual pode interromper a demonstração. |
| Contra | Médio | Exige manutenção do roteiro, exemplos e dados a cada mudança de contrato. |

### Como verificar no projeto

- [ ] Uma pessoa sem contexto executa o roteiro em um clone limpo.
- [ ] Nenhuma etapa exige editar código, criar tabela ou cadastrar dado fora do roteiro.
- [ ] O roteiro prova isolamento, exclusão lógica, favoritos, paginação e concorrência.
- [ ] Todos os dados apresentados são fictícios.

### Decisões

- [x] **DECISÃO APROVADA:** executar a demo principalmente no ambiente Development da VPS, com o mesmo roteiro disponível localmente via Compose como fallback.
- [x] **DECISÃO APROVADA:** criar um `Contacts.DemoSeeder` executável, idempotente e restrito a Development, acionado explicitamente e sem endpoint administrativo público; reexecuções não duplicam os dados fictícios conhecidos.
- [x] **DECISÃO APROVADA:** usar a mesma imagem em todos os ambientes e habilitar Swagger somente por configuração, com `Swagger__Enabled=true` no ambiente Development.
- [x] **DECISÃO APROVADA:** preparar um roteiro de 15 minutos para público técnico, distribuindo aproximadamente 2 minutos para infraestrutura, 3 para autenticação e sessão, 6 para contatos e 4 para isolamento, concorrência e pipeline.

---

## Checklist de encerramento da primeira demo

- [x] Etapa 0 concluída e evidenciada.
- [ ] Todos os 17 itens estão com status `Concluído`.
- [x] Todas as decisões pendentes necessárias foram aprovadas e registradas.
- [ ] `dotnet build` e todas as suítes passam em ambiente limpo.
- [ ] Compose inicia API e PostgreSQL sem preparação manual.
- [ ] GitHub Actions passa do build ao smoke.
- [ ] OpenAPI e cliente TypeScript estão sincronizados.
- [ ] Frontend alterna entre mock e API real conforme configuração aprovada.
- [ ] Roteiro completo foi ensaiado com duas contas fictícias.
- [ ] Nenhum segredo ou dado real aparece no repositório, nos logs ou na demo.

## Registro de aprovações

| Decisão | Estado | Registro |
| --- | --- | --- |
| Incluir as 17 melhorias na primeira demo | Aprovada | Solicitação do responsável pelo projeto. |
| Ordenar por fundação, operação, contrato, funcionalidades e integração | Aprovada | Revisão anterior à criação deste documento. |
| Incluir a etapa 0 como pré-requisito, sem tratá-la como 18ª melhoria | Aprovada | Revisão anterior à criação deste documento. |
| Usar severidade para prioridade, ganho, risco e contra | Aprovada | Revisão anterior à criação deste documento. |
| Nome `features/checklist-primeira-demo.md` | Aprovada | Revisão anterior à criação deste documento. |
| Demais decisões marcadas no documento | Aprovadas | As 56 decisões foram revisadas e registradas antes da implementação. |
