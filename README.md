\# Sistema Bancário API - Sprint 3



\## Sobre o projeto



Projeto desenvolvido para o terceiro desafio de aprendizagem

em Desenvolvimento Back-end, com foco na construção de APIs

REST e Serviços Web.



O sistema permite o gerenciamento de contas bancárias,

realização de operações financeiras, consulta de extratos

e controle de acesso por meio de autenticação JWT.



A aplicação integra uma API REST desenvolvida em C# com

ASP.NET Core, banco de dados MySQL e uma interface web

responsiva desenvolvida com HTML, CSS, JavaScript e Bootstrap.



\## Tecnologias utilizadas



\- C#

\- .NET 10

\- ASP.NET Core Web API

\- Entity Framework Core 9

\- Pomelo Entity Framework Core MySQL

\- MySQL 8.4

\- Swagger

\- JWT (JSON Web Token)

\- HTML5

\- CSS3

\- JavaScript

\- Bootstrap 5

\- Git e GitHub

\- Visual Studio

\- MySQL Workbench



\## Funcionalidades



\- Autenticação JWT.

\- Autorização por perfil de usuário.

\- Gerenciamento de contas bancárias.

\- Cadastro, consulta, atualização e exclusão de contas.

\- Depósitos e saques.

\- Transferências entre contas.

\- Consulta de saldo e limite especial.

\- Aplicação de rendimento em contas poupança.

\- Consulta de extratos bancários.

\- Validação de dados e tratamento de exceções.

\- Documentação e testes de endpoints pelo Swagger.

\- Interface web integrada à API REST.



\## Tipos de contas



\- Conta Corrente: aplicação de tarifa de saque.

\- Conta Poupança: aplicação de rendimento.

\- Conta Empresarial: utilização de limite especial.



\## Perfis de acesso



\### Gerente



\- Consultar todas as contas bancárias.

\- Cadastrar, atualizar e excluir contas.

\- Realizar operações financeiras.

\- Consultar clientes, tipos de conta e extratos.



\### Cliente



\- Consultar suas próprias contas.

\- Realizar operações financeiras em suas contas.

\- Transferir valores.

\- Consultar seus extratos.



\## Organização do projeto



\- Controllers: exposição dos endpoints REST.

\- Models: representação das entidades do sistema.

\- DTOs: transferência e validação de dados.

\- Services: implementação das regras de negócio.

\- Repositories: acesso e persistência dos dados.

\- Data: configuração do Entity Framework Core.

\- Exceptions: tratamento de exceções da aplicação.

\- Migrations: versionamento da estrutura do banco.

\- wwwroot: interface web integrada.

\- Database: script SQL com estrutura e dados demonstrativos.



\## Banco de dados



O banco de dados possui as seguintes tabelas:



\- clientes

\- tipos\_conta

\- contas\_bancarias

\- movimentacoes

\- transferencias

\- emprestimos



Também possui a view vw\_resumo\_contas para consulta

consolidada das contas bancárias.



O script de criação e popularização do banco está disponível em:



Database/sistema\_bancario.sql



\## Como executar o projeto



\### Pré-requisitos



\- .NET SDK 10

\- MySQL Server

\- MySQL Workbench

\- Visual Studio ou VS Code

\- Git



\### 1. Configurar o banco de dados



Abra o arquivo Database/sistema\_bancario.sql no MySQL

Workbench e execute o script em uma instalação de teste.



O banco criado será sistema\_bancario\_sprint2.



ATENÇÃO: o script recria o banco e apaga dados anteriores

que estejam armazenados nesse schema.



As migrations também estão disponíveis como alternativa

para criar a estrutura em um banco vazio.



Não aplique a migration inicial sobre o banco que já foi

criado pelo script SQL.



O script SQL inclui dados fictícios para demonstração.



\### 2. Configurar a API



Abra o terminal na pasta que contém o arquivo .csproj.



Configure a conexão utilizando User Secrets:



```powershell

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=sistema\_bancario\_sprint2;User=root;Password=SUA\_SENHA;"

```



Gere uma chave JWT aleatória no PowerShell:



```powershell

$bytes = New-Object byte\[] 32

$rng = \[System.Security.Cryptography.RandomNumberGenerator]::Create()

$rng.GetBytes($bytes)

dotnet user-secrets set "Jwt:Key" (\[Convert]::ToBase64String($bytes))

$rng.Dispose()

```



Configure o acesso fictício do gerente:



```powershell

dotnet user-secrets set "Gerente:Email" "gerente@banco.com"

dotnet user-secrets set "Gerente:Cpf" "98765432109"

```



O CPF utilizado acima é apenas um exemplo para o ambiente

de demonstração.



As credenciais locais não devem ser adicionadas ao Git.



\### 3. Restaurar dependências e executar



```powershell

dotnet restore

dotnet build

dotnet run --launch-profile http

```



\### 4. Acessar a aplicação



Interface web:



http://localhost:5129



Documentação Swagger:



http://localhost:5129/swagger/index.html



\## Usuários demonstrativos



| Cliente | E-mail | CPF fictício |

|---|---|---|

| Ana Souza | ana.souza@example.com | 12345678901 |

| Bruno Lima | bruno.lima@example.com | 23456789012 |

| Carla Mendes | carla.mendes@example.com | 34567890123 |



O acesso do gerente depende das configurações locais

realizadas por meio de User Secrets.



\## Principais endpoints



| Método | Endpoint | Descrição |

|---|---|---|

| POST | /api/Auth/login | Autenticação |

| GET | /api/Contas | Listar contas |

| GET | /api/Contas/{id} | Consultar conta |

| POST | /api/Contas | Cadastrar conta |

| PUT | /api/Contas/{id} | Atualizar conta |

| DELETE | /api/Contas/{id} | Excluir conta |

| GET | /api/Contas/clientes | Listar clientes |

| GET | /api/Contas/tipos | Listar tipos de conta |

| POST | /api/Contas/{id}/depositar | Depositar |

| POST | /api/Contas/{id}/sacar | Sacar |

| POST | /api/Contas/transferir | Transferir |

| POST | /api/Contas/{id}/rendimento | Aplicar rendimento |

| GET | /api/Contas/{id}/extrato | Consultar extrato |



\## Segurança e validação



A aplicação utiliza JWT para autenticação e autorização

por perfil, protegendo as rotas da API.



As configurações sensíveis são armazenadas localmente

por meio do User Secrets.



O sistema possui validações de dados, tratamento de erros

HTTP e regras de negócio para as operações bancárias.



Este projeto possui finalidade exclusivamente acadêmica.

Todos os dados demonstrativos são fictícios.



A autenticação por e-mail e CPF é demonstrativa e não deve

ser utilizada em sistemas bancários reais.



\## Autor



Ruhan Pereira Cardoso Prado



Projeto acadêmico - Desenvolvimento Back-end

Sprint 3 - Desenvolvimento de APIs e Serviços Web

