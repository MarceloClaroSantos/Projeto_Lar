# 📘 Guia Técnico: Gerenciador de Contatos (.NET + Blazor)
Este documento serve como documentação técnica do projeto Gerenciador de Contatos. Ele cobre a arquitetura, estrutura de arquivos e fluxo de dados da aplicação. Este projeto foi desenvolvido com a plataforma .NET 8.

---

## 1. Visão Geral do Projeto
O sistema é uma solução Full Stack desenvolvida na plataforma .NET, composta por:

**Backend (API):** Uma RESTful API construída com ASP.NET Core Web API.

**Frontend (Web):** Uma Single Page Application (SPA) construída com Blazor WebAssembly.

**Banco de Dados:** SQLite com Entity Framework Core (Code-First).

---

## 2. Estrutura de Diretórios
A solução (.sln) organiza o projeto em duas camadas principais. Abaixo, a árvore com os diretórios e arquivos:

```text
SolucaoGerenciador/
│
├── 📂 GerenciadorContatos (Backend/API)
│   ├── 📂 Controllers
│   │   └── 📄 PessoasController.cs   # Cérebro da API (Endpoints)
│   ├── 📂 Data
│   │   └── 📄 AppDbContext.cs        # Contexto do Banco de Dados
│   ├── 📂 Models
│   │   ├── 📄 Pessoa.cs              # Entidade Principal
│   │   └── 📄 Telefone.cs            # Entidade Secundária (1:N)
│   ├── 📄 Program.cs                 # Configuração de injeção de dependência e CORS
│   └── 📄 appsettings.json           # String de conexão do banco
│
└── 📂 GerenciadorContatos.Web (Frontend/Blazor)
    ├── 📂 Layout
    │   ├── 📄 MainLayout.razor       # Estrutura base (cabeçalho, corpo)
    │   └── 📄 NavMenu.razor          # Menu lateral
    ├── 📂 Models
    │   ├── 📄 Pessoa.cs              # DTO/Modelo de visualização
    │   ├── 📄 Telefone.cs            # DTO com regras de validação customizadas
    │   └── 📄 Validacoes.cs          # Lógica de validação do CPF
    ├── 📂 Pages
    │   ├── 📄 Home.razor             # Listagem (Tabela)
    │   ├── 📄 Cadastro.razor         # Formulário de Criação
    │   └── 📄 Editar.razor           # Formulário de Edição
    ├── 📂 wwwroot
    │   └── 📂 css
    │       └── 📄 app.css            # Estilos globais
    └── 📄 Program.cs                 # Configuração do HttpClient (endereço da API)
```

---

## 3. Arquivos Fundamentais (O que cada um faz)

### Backend (API)

**Program.cs:** É o ponto de entrada. Aqui é configurado o CORS (para permitir que o Frontend acesse a API), a conexão com o SQLite e o Swagger.

**PessoasController.cs:** Define as rotas (GET, POST, PUT, DELETE). Ele recebe as requisições do Frontend, conversa com o Banco de Dados e devolve a resposta (geralmente em JSON).

**AppDbContext.cs:** É a ponte entre o código C# e o SQLite. Ele herda de DbContext e mapeia as classes Pessoa e Telefone para tabelas.

### Frontend (Blazor WebAssembly)

**Program.cs:** Configura o HttpClient com a BaseAddress (URL da API).

**Home.razor:** Página inicial. Faz um GET para buscar a lista e renderiza a tabela HTML. Contém a lógica de exclusão com confirmação JS.

**Cadastro.razor / Editar.razor:** Utilizam o componente EditForm. Fazem o gerenciamento de estado do formulário e enviam os dados via POST ou PUT.

**Telefone.cs (Web):** Além de guardar dados, implementa IValidatableObject para garantir regras de negócio complexas (ex: Celular deve ter 11 dígitos).

---

## 4. Fluxo de Execução e Comunicação

O sistema funciona no modelo Cliente-Servidor. Este é o ciclo de vida de uma operação de cadastro:

**Usuário:** Preenche o formulário na tela Cadastro.razor e clica em "Salvar".

**Validação (Cliente):** O Blazor verifica as regras ([Required], [Cpf], Validate de telefone). Se houver erro, barra o envio e mostra mensagem vermelha.

**Envio:** Se válido, o Blazor usa o HttpClient para enviar um JSON via método POST para https://localhost:XXXX/api/Pessoas.

### Processamento (API):

O PessoasController recebe o JSON.

O Entity Framework converte esse objeto em comandos SQL (INSERT).

O Banco de Dados SQLite grava as informações no arquivo contatos.db.

Resposta: A API retorna um código 201 Created.

UI: O Blazor recebe o 201 e redireciona o usuário para a lista (Home).

---

## 5. Resumo Técnico da Implementação

Para apresentar o projeto, destaque os seguintes pontos de qualidade técnica que foram implementados:

**Relacionamento 1:N:** Implementado corretamente entre Pessoa e Telefone. Uma pessoa tem uma lista de telefones.

**Validação de CPF:** Foi criado um ValidationAttribute customizado ([Cpf]) para validar o algoritmo real do CPF, não apenas a quantidade de caracteres.

**Validação Cruzada (Cross-Validation):** A classe Telefone valida se a quantidade de dígitos condiz com o Tipo selecionado (Celular vs Fixo).

### UX/UI:

Uso de máscaras de formatação na listagem.

Design limpo (Dark Sidebar).

Tratamento visual para listas grandes de telefone (exibe apenas 3 + contador).

Feedback de erro em tempo real nos formulários.

Estratégia de Atualização (PUT): No backend, optou-se pela estratégia de Wipe and Replace (limpar e adicionar) para a lista de telefones, garantindo integridade dos dados de forma simples e eficiente para este projeto.

---

## 6. Como Rodar o Projeto

Como o projeto possui duas partes distintas, é necessário rodar dois terminais:

**Terminal 1 (Backend):**

PowerShell

```text
cd GerenciadorContatos
dotnet run
```

Anote a porta que aparecer (ex: http://localhost:5217).

**Terminal 2 (Frontend):** 

Abra o arquivo Program.cs na pasta Web e confirme se a variável apiUrl corresponde à porta do Terminal 1.

PowerShell

```text
cd GerenciadorContatos.Web
dotnet run
```

Clique no link que aparecer (ex: http://localhost:5096).

---

## 7. FAQ

**P: Por que usar Blazor e não React/Angular?**

R: O Blazor permite usar C# no Frontend e no Backend, compartilhando lógica e modelos (como as classes DTO), o que aumenta a produtividade de desenvolvedores .NET.

**P: O que é o CORS que está configurado na API?**

R: É um mecanismo de segurança dos navegadores. Como o Frontend roda na porta 5096 e a API na 5217, o navegador bloquearia a comunicação sem essa liberação explícita.

**P: Onde fica o banco de dados?**

R: Como usamos SQLite, o banco é o arquivo contatos.db que é criado automaticamente na pasta da API na primeira execução.