# 🎁 Automação de E-mails e Gestão de Clientes (MVC)

Um sistema Web completo desenvolvido em **ASP.NET Core MVC** para o gerenciamento de clientes e envio automatizado de cupons de aniversário. A aplicação conta com um robô autônomo rodando em segundo plano que identifica clientes a 14 dias do aniversário e dispara e-mails promocionais de forma assíncrona.

## 🚀 Principais Funcionalidades

* **CRUD Completo de Clientes:** Cadastro, listagem, edição e exclusão de clientes utilizando o Entity Framework Core.
* **Automação em Segundo Plano (Background Service):** Um robô integrado ao servidor Web que verifica o banco de dados periodicamente para encontrar aniversariantes e disparar os e-mails, sem congelar a navegação dos usuários.
* **Disparo de E-mail Assíncrono:** Integração com servidor SMTP (Gmail) via `SmtpClient` de forma assíncrona para alta performance.
* **Gatilho de Disparo Manual:** Rota de controle dedicada (`AutomacaoController`) para forçar disparos e testes imediatos.
* **Interface Moderna e Responsiva:** Visual construído com Bootstrap 5.3, utilizando o tema **Journal (Bootswatch)** com suporte nativo ao Modo Escuro (Dark Mode).

## 🛠️ Tecnologias Utilizadas

* **C# / .NET** (ASP.NET Core MVC)
* **Entity Framework Core** (ORM para manipulação do banco de dados)
* **MySQL** (Banco de dados relacional)
* **Bootstrap 5.3 / Bootswatch** (Front-end e UI/UX)
* **HTML5 / CSS3 / Razor Pages**

## ⚙️ Arquitetura e Segurança

* **Injeção de Dependência:** Serviços como o `EmailService` e o contexto do banco de dados são injetados na aplicação de forma escalável.
* **Proteção de Dados Sensíveis:** Senhas de e-mail e strings de conexão de banco de dados são mantidas no arquivo `appsettings.Development.json` e **isoladas do controle de versão via `.gitignore`**.
* **Proteção contra Overposting:** Uso rigoroso de `ViewModels` (ex: `ClienteCadastroViewModel`) nas telas de inserção para garantir que apenas os dados esperados sejam manipulados e validados.

## 💻 Como executar o projeto localmente

### 1. Pré-requisitos
* [.NET SDK](https://dotnet.microsoft.com/download) instalado.
* Servidor MySQL rodando localmente (ex: XAMPP, MySQL Workbench).
* Uma conta de e-mail (ex: Gmail) com "Senha de Aplicativo" gerada para uso SMTP.

### 2. Configuração do Banco de Dados e E-mail
Crie um arquivo chamado `appsettings.Development.json` na raiz do projeto e configure suas credenciais. **Este arquivo não subirá para o GitHub.**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=web_mvc_emailautomation;Uid=seu_usuario;Pwd=sua_senha;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "EmailConfig": {
    "Email": "seu_email@gmail.com",
    "Senha": "SUA_SENHA_DE_APLICATIVO_AQUI"
  }
}

```

### 3. Executando as Migrations (Entity Framework)

Abra o terminal na pasta do projeto e execute os comandos abaixo para criar as tabelas no seu MySQL:

```bash
dotnet ef database update

```

*(Caso utilize o Console do Gerenciador de Pacotes no Visual Studio, utilize o comando `Update-Database`)*

### 4. Rodando a Aplicação

Pelo terminal, inicie o servidor:

```bash
dotnet run

```

Acesse o sistema no seu navegador através de `https://localhost:XXXX` (a porta será indicada no terminal). O robô iniciará automaticamente no terminal assim que a aplicação subir!

```