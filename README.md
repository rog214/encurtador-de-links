# Encurtador de Links

![.NET 10](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)

Projeto criado com o objetivo de servir como **prática de estudos e aperfeiçoamento** de arquitetura de software, desenvolvimento fullstack e boas práticas de programação.

A aplicação permite transformar URLs longas em links curtos, facilitando o compartilhamento e o redirecionamento rápido.

## Demonstração ao Vivo

A aplicação está publicada e pode ser testada diretamente através do link abaixo:
**[Acessar Encurtador de Links](https://encurtador.tryasp.net/)**

## Tecnologias e Arquitetura

Este projeto foi construído pensando na separação de responsabilidades, código limpo e manutenibilidade.

### Backend (.NET 10)
- **C# / .NET 10**: Utilizando recursos modernos e **Minimal APIs** para alta performance.
- **Clean Architecture & DDD**: Estruturação focada no domínio da aplicação, mantendo regras de negócio isoladas de frameworks e detalhes de infraestrutura.
- **Entity Framework Core (EF Core)**: ORM utilizado para a persistência dos dados seguindo as práticas de **Fluent API** ao invés de Data Annotations, garantindo que as entidades de domínio permaneçam limpas.
- **Banco de Dados**: SQLite (configurado via DbContext) para facilitar a execução e testes locais.

### Frontend (Angular)
- **Angular**: Framework para construção da interface em formato Single Page Application (SPA).
- **TypeScript**: Tipagem estática e segurança na camada visual.
- **Design Responsivo**: Experiência limpa e direta para encurtar e copiar links em desktop e mobile.

## Como rodar o projeto localmente

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js e NPM](https://nodejs.org/en/)
- [Angular CLI](https://angular.io/cli) (opcional)

### Rodando o Backend (API)
1. Navegue até a pasta do backend:
   ```bash
   cd EncurtadorLinks.Api
   ```
2. Restaure as dependências e rode o projeto:
   ```bash
   dotnet restore
   dotnet run
   ```

### Rodando o Frontend (Web)
1. Navegue até a pasta do frontend:
   ```bash
   cd EncurtadorLinks.Web
   ```
2. Instale as dependências:
   ```bash
   npm install
   ```
3. Suba o servidor de desenvolvimento:
   ```bash
   npm start
   ```
   A aplicação estará disponível em `http://localhost:4200/`.
