# SCA - Sistema de Controle Acadêmico

Projeto Final de Projeto de Bloco – Desenvolvimento Backend | Instituto Infnet  
Aluna: Keila Lima Santana | Professor: Luiz Paulo Maia | Dezembro/2026

Solução .NET 10 em C#, ASP.NET Core MVC e API, Entity Framework Core, ASP.NET Core Identity e SQL Server Express. O modelo completo do minimundo tem 10 alunos para confirmação, capacidade máxima de 50 e limite de 25 créditos por período. Os limites reduzidos dos exercícios TP4/TP5 eram didáticos.

## Estrutura
- **SCA.Domain:** entidades, enums, exceções e regras acadêmicas.
- **SCA.Application:** contratos, regras de aplicação, catálogo de operações e controles por perfil.
- **SCA.Infrastructure:** EF Core, repositório transacional, Identity, migration e factory.
- **SCA.Web:** interface MVC responsiva, login, painel, formulários e consultas.
- **SCA.API:** API autenticada por token bearer do Identity, Swagger em Development.
- **SCA.Tests:** xUnit e testes relacionais em SQLite em memória.
- **docs:** diagramas, script SQL idempotente gerado pelo EF e evidências reais de execução.

## Executar no Windows (PowerShell)
Pré-requisitos: Visual Studio 2026 com workload ASP.NET, SDK .NET 10, SQL Server Express 2025 e instância acessível.

1. Extraia o ZIP. Entre na pasta que contém `SCA_Final.sln`.
2. Confira a instância do SQL Server; o projeto está configurado para `.\SQLEXPRESS01`, banco **SCA_Final_DB** (novo, para evitar alterar a versão anterior). Se sua instância for diferente, ajuste por variável de ambiente antes de iniciar ambos os projetos:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=.\SQLEXPRESS01;Database=SCA_Final_DB;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
dotnet --version
dotnet restore SCA_Final.sln
dotnet build SCA_Final.sln -m:1
dotnet test SCA.Tests/SCA.Tests.csproj
dotnet dev-certs https --trust
```

3. Configure uma conta administrativa inicial com e-mail e senha próprios. **Não publique a senha nem coloque o token no GitHub.** A senha deve ter no mínimo 10 caracteres, dígito, maiúscula, minúscula e caractere especial. O aplicativo aplica a migration e cria perfis na primeira inicialização.

```powershell
$env:Sca__AdminEmail = Read-Host "E-mail do administrador"
$secure = Read-Host "Senha administrativa inicial" -AsSecureString
$env:Sca__AdminPassword = [System.Net.NetworkCredential]::new("", $secure).Password
dotnet run --project SCA.Web --launch-profile https
```

Abra https://localhost:7085. Entre com a conta inicial. Depois que a conta existir, remova as variáveis de senha/e-mail da sessão. Em outro terminal, configure a mesma connection string caso tenha alterado o padrão e execute:

```powershell
dotnet run --project SCA.API --launch-profile https
```

Swagger: https://localhost:7170/swagger. Faça POST /api/login com as credenciais, copie apenas o accessToken, use Authorize (Bearer) e acesse /api/modulos para os contratos de cada operação. Os campos de entrada dos comandos são strings; o serviço valida os tipos e as regras. GET /api/{modulo} consulta registros. POST /api/{modulo}/{acao} executa uma operação. Os códigos de retorno incluem 200, 400, 401, 403, 404 e 409.

### Migration
A migration antiga do backup não correspondia ao modelo e foi substituída por uma nova migration inicial gerada pelo EF Core sobre as entidades corrigidas. Não execute sobre um banco antigo sem backup e plano de migração. O aplicativo aplica migrations automaticamente no SQL Server. Também é possível gerar/aplicar manualmente:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef migrations list --project SCA.Infrastructure --startup-project SCA.Web
dotnet ef database update --project SCA.Infrastructure --startup-project SCA.Web
```

Para banco de teste independente: configure `Sca__Provider=Sqlite` e ConnectionStrings__DefaultConnection com `Data Source=sca-demo.db`. Esse modo utiliza EnsureCreated e serve apenas para demonstração/testes; não substitui o SQL Server da entrega.

## Fluxo de demonstração
1. No painel Admin, cadastre disciplinas, alunos e professores; use CPFs fictícios válidos.
2. Coordenação cria/abre período, define prazos, habilita professor para disciplina e registra disponibilidade.
3. Crie turma planejada com professor, período, horário, sala e capacidade (10 a 50).
4. Inscreva ao menos 10 alunos válidos (pré-requisitos, créditos, vagas e conflitos são validados).
5. Confirme a turma; lance notas P1/P2, P3 quando aplicável e frequência acumulada.
6. Conclua o resultado; consulte as inscrições e o histórico. O aluno pode solicitar histórico para emissão pelo DRA.
7. Crie contas para os perfis DRA, DRH, Coordenacao, Professor e Aluno na tela Contas e perfis. Para Professor e Aluno, vincule o respectivo ID.
8. Teste acesso com outros perfis e consulte auditoria como Admin.

A média inicial é (P1 + P2)/2. Como o minimundo não especifica a fórmula de recuperação, adotou-se (média inicial + P3)/2, com aprovação em recuperação a partir de 6 e frequência mínima de 75%. A regra pode ser ajustada se a instituição utilizar outra fórmula. A grade curricular é o catálogo de disciplinas, sem associação de cursos, pois o minimundo não detalha cursos ou matrizes curriculares individuais. A frequência é lançada de forma acumulada, total de aulas e presenças. O histórico consulta os resultados finais persistidos por matrícula; o DRA marca solicitações como emitidas. O relatório pode ser impresso pelo navegador.

## Publicação e requisitos não funcionais
Em ambiente real, publique Web e API no IIS com Hosting Bundle do .NET 10, HTTPS e banco SQL Server, configure a identidade do application pool com permissões mínimas e os segredos fora do repositório. Exemplo: `dotnet publish SCA.Web -c Release` e `dotnet publish SCA.API -c Release`. Configure backups e recuperação no SQL Server/agendador, monitoramento e testes de carga; essas metas operacionais não são comprovadas pelos testes locais. Não foram executados IIS nem SQL Server neste ambiente de elaboração. A migration SQL Server foi gerada e verificada; a integração funcional foi testada com SQLite.

## Entrega
O PDF final acompanha o ZIP e segue o template do curso. O código e as evidências devem constar no próprio PDF, pois o template não aceita apenas links/ZIP. Não é necessário publicar no GitHub para ler o código.

### Sobre as evidências
Os arquivos de `docs/evidencias` registram a compilação, os testes, a verificação de migrations e as chamadas HTTP reais aos servidores Web e API. As imagens são renderizações do HTML real retornado pela Web (o navegador de teste não estava disponível); não são capturas diretas de navegador. Para a entrega, confira a interface visual no seu Visual Studio/Windows e faça capturas diretas se exigidas pelo professor. Nenhum banco com dados reais ou senha inicial é incluído no ZIP.