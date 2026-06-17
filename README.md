# ATCauaLealC - Agencia de Turismo

## 1. Resumo do Projeto

Este projeto foi desenvolvido como avaliacao final da disciplina, utilizando ASP.NET Core com Razor Pages, C#, Entity Framework Core e SQLite.

Ele funciona como um gerenciador para uma agência de turismo, onde é possível cadastrar clientes, montar pacotes turísticos, registrar destinos e controlar as reservas. Além do fluxo padrão, o projeto conta com sistema de autenticação, regras de negócio para limites de vagas (capacidade dos pacotes) e um módulo para leitura e escrita de arquivos de texto.

Lembre de dar dotnet ef database update antes de rodar a primeira vez

## 2. Tecnologias Utilizadas

- C#
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- Bootstrap
- System.IO

## 3. Estrutura do Projeto

A organizacao do projeto foi separada por responsabilidades:

- `Models`: contem as entidades principais do dominio, como `Cliente`, `Reserva`, `PacoteTuristico`, `CidadeDestino` e `PaisDestino`.
- `Data`: contem o contexto do Entity Framework Core, responsavel pelo mapeamento das entidades e acesso ao banco SQLite.
- `Pages`: contem as paginas Razor utilizadas na interface web da aplicacao.
- `Pages/ClientesCrud`: contem o CRUD scaffoldado da entidade `Cliente`.
- `Pages/Pacotes`: contem a pagina manual de cadastro de pacotes turisticos.
- `Services`: contem classes de apoio para regras especificas, como calculo de desconto, calculo de valor de reserva e registro de logs.
- `Migrations`: contem as migrations geradas pelo Entity Framework Core para criacao e atualizacao do banco de dados.
- `wwwroot/files`: pasta utilizada para armazenar os arquivos `.txt` criados pelo sistema de anotacoes.
- `Program.cs`: contem a configuracao da aplicacao, incluindo Razor Pages, Entity Framework Core, SQLite e ASP.NET Core Identity.

## 4. Localizacao dos Enunciados no Codigo

### 1. Delegate para Calculo de Desconto

Em `Services/DiscountService.cs`, criei o delegate `CalculateDelegate` para aplicar descontos dinamicamente sobre os valores informados.

### 2. Multicast Delegate para Registro de Logs

Em `Services/LogService.cs`, utilizei `Action<string>` para encadear os metodos `LogToConsole`, `LogToFile` e `LogToMemory`, permitindo registrar a mesma operacao em mais de um lugar.

### 3. Uso de Func com Expressao Lambda

Em `Services/ReservaCalculationService.cs`, criei um `Func<int, decimal, decimal>` para calcular o valor total da reserva com base na quantidade de participantes e no preco do pacote. Esse service e utilizado em `Pages/SimularReserva`.

### 4. Evento de Alerta para Limite de Capacidade

Em `Models/Reserva.cs`, implementei o evento `CapacityReached`, disparado quando a quantidade de reservas atinge a capacidade maxima informada. A demonstracao desse evento acontece em `Pages/SimularReserva`.

### 5. Cadastro de Entidade com Validacao

Em `Pages/Pacotes/CreatePacoteTuristico`, criei o cadastro manual de `PacoteTuristico`. No model `PacoteTuristico.cs`, o campo `Titulo` usa `[Required]` e `[MinLength(3)]`, enquanto a pagina utiliza `[BindProperty]`, `ModelState.IsValid` e mensagens de erro no formulario.

### 6. Cadastro de Entidade com Objeto Complexo

Em `Pages/Clientes/CreateCliente`, criei uma pagina manual para cadastrar um objeto `Cliente` com os campos `Nome` e `Email`. As validacoes ficam no model `Cliente.cs`, usando Data Annotations.

### 7. Detalhamento via Roteamento na URL

Em `Pages/Clientes/ClienteDetails`, criei uma pagina que recebe o identificador do cliente pela rota usando `@page "{id:int}"` e busca a entidade correspondente no metodo `OnGetAsync`.

### 8. Sistema de Notas com Leitura e Escrita de Arquivos

Em `Pages/ViewNotes`, criei uma pagina para salvar anotacoes em arquivos `.txt` dentro de `wwwroot/files`, listar os arquivos existentes e visualizar o conteudo selecionado usando `System.IO`.

### 9. Criacao de DbContext

Em `Data/ATCauaLealCContext.cs`, configurei o contexto principal da aplicacao com os `DbSet` das entidades do dominio. A conexao SQLite fica em `appsettings.json`, e o contexto e registrado no `Program.cs`.

### 10. Modelagem e Relacionamento entre Entidades

A modelagem foi feita por meio de convencoes do Entity Framework Core. Alguns exemplos:

- Em `Reserva`, as propriedades `ClienteId` e `Cliente` fazem o EF entender o relacionamento entre `Reserva` e `Cliente`.
- Em `Reserva`, as propriedades `PacoteTuristicoId` e `PacoteTuristico` fazem o EF entender o relacionamento entre `Reserva` e `PacoteTuristico`.
- Em `CidadeDestino`, as propriedades `PaisDestinoId` e `PaisDestino` fazem o EF entender que uma cidade pertence a um pais.
- Em `PacoteTuristico`, a lista `Destinos` e, em `CidadeDestino`, a lista `PacoteTuristicos` fazem o EF criar o relacionamento muitos-para-muitos entre pacotes e cidades.

### 11. Operacoes CRUD com Scaffolding e Personalizacao

Em `Pages/ClientesCrud`, gerei um CRUD completo para a entidade `Cliente` usando scaffolding. Depois, personalizei as paginas com textos em portugues.

Observacao: Cliente tambem possui o CreateCliente, mas fiz de novo para ele porque no escopo desse projeto não achei nenhum outro model que ficasse bom

### 12. Exclusao Logica e Autenticacao

No CRUD de `Cliente`, alterei a exclusao para nao remover o registro do banco. Ao excluir, o cliente recebe `IsDeleted = true` e `DeletedAt` com a data da exclusao, e a listagem em `ClientesCrud/Index` filtra os registros excluidos.

Na autenticacao, utilizei ASP.NET Core Identity. O contexto passou a herdar de `IdentityDbContext`, o Identity foi registrado no `Program.cs`, a pasta `ClientesCrud` foi protegida com `AuthorizeFolder`, e o partial `Pages/Shared/_LoginPartial.cshtml` exibe os links de entrar, registrar e sair.
