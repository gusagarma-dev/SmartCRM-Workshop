# SmartCRM Workshop

Sistema de gerenciamento de clientes desenvolvido como projeto educacional para o ensino de C# e desenvolvimento web com ASP.NET Core MVC.

## Objetivo

Ensinar a construção incremental de uma aplicação empresarial, abordando os fundamentos da programação orientada a objetos, arquitetura web, persistência de dados, segurança e versionamento de software.

## Funcionalidades

- Cadastro de clientes
- Listagem de clientes
- Edição de informações
- Exclusão de registros
- Pesquisa por nome, e-mail e empresa
- Filtros por status comercial
- Dashboard de indicadores
- Taxa de conversão comercial
- Interface responsiva

## Tecnologias

- C#
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- Razor
- Bootstrap
- Git e GitHub

## Arquitetura

O projeto utiliza o padrão Model-View-Controller (MVC), separando a representação dos dados, o processamento das requisições e a apresentação das informações.

## Pré-requisitos

- .NET 10 SDK
- Git
- Visual Studio Code (recomendado)

Não é necessário instalar Visual Studio ou um servidor de banco de dados.

## Instalação

Clone o repositório:

```powershell
git clone https://github.com/gusagarma-dev/SmartCRM-Workshop.git
cd SmartCRM-Workshop
```

Restaure as dependências e prepare o banco:

```powershell
dotnet restore
dotnet tool restore
dotnet ef database update
```

Execute a aplicação:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile --urls http://localhost:5080
```

Acesse http://localhost:5080.

## Checkpoints de aprendizagem

Cada branch representa uma etapa funcional do desenvolvimento.

| Branch | Conteúdo |
|---|---|
| step/00-setup | Configuração inicial |
| step/01-domain | Modelagem de domínio |
| step/02-persistence | Entity Framework e SQLite |
| step/03-read | Listagem de clientes |
| step/04-create | Cadastro |
| step/05-update | Edição |
| step/06-delete | Exclusão |
| step/07-business | Pesquisa, filtros e dashboard |
| step/08-final | Interface final e documentação |

## Recuperação de progresso

Caso tenha dificuldades durante a aula, salve suas alterações locais antes de acessar um checkpoint.

Por exemplo, para continuar após a implementação do cadastro:

```powershell
git fetch origin
git switch -c recuperacao-04 origin/step/04-create
```

A partir do checkpoint 02, restaure as dependências e aplique as migrations antes de executar a aplicação.

## Conceitos abordados

- Programação orientada a objetos
- Arquitetura MVC
- Injeção de dependências
- HTTP e Routing
- Object-Relational Mapping
- Migrations
- LINQ e Deferred Execution
- Change Tracking
- Unit of Work
- Transações
- Model Binding
- Data Annotations
- ViewModels
- Razor e Tag Helpers
- CSRF e Overposting
- Git e GitHub

## Desafios complementares

1. Adicionar um campo CPF/CNPJ ao cliente.
2. Implementar ordenação por data de cadastro.
3. Adicionar observações comerciais.
4. Implementar paginação.
5. Desenvolver um sistema de Soft Delete.
6. Criar um histórico de interações com cada cliente.

## Aviso

Este sistema possui finalidade educacional. Não implementa autenticação ou autorização de usuários e não deve ser utilizado com dados pessoais reais ou disponibilizado publicamente como aplicação de produção.