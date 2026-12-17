IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Alunos] (
        [Id] int NOT NULL IDENTITY,
        [MatriculaAcademica] nvarchar(20) NOT NULL,
        [Nome] nvarchar(150) NOT NULL,
        [CPF] nvarchar(14) NOT NULL,
        [Email] nvarchar(150) NULL,
        [Telefone] nvarchar(20) NULL,
        [Endereco] nvarchar(250) NULL,
        [DataNascimento] datetime2 NULL,
        [Situacao] nvarchar(30) NOT NULL,
        [Excluido] bit NOT NULL,
        CONSTRAINT [PK_Alunos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Auditorias] (
        [Id] int NOT NULL IDENTITY,
        [Operacao] nvarchar(100) NOT NULL,
        [DataHora] datetime2 NOT NULL,
        [Detalhes] nvarchar(1000) NOT NULL,
        [UsuarioId] nvarchar(450) NULL,
        CONSTRAINT [PK_Auditorias] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Disciplinas] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nome] nvarchar(150) NOT NULL,
        [CargaHoraria] int NOT NULL,
        [Creditos] int NOT NULL,
        [Descricao] nvarchar(1000) NULL,
        [Excluido] bit NOT NULL,
        CONSTRAINT [PK_Disciplinas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [PeriodosAcademicos] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nome] nvarchar(30) NOT NULL,
        [Descricao] nvarchar(250) NULL,
        [DataInicio] datetime2 NOT NULL,
        [DataFim] datetime2 NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_PeriodosAcademicos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Professores] (
        [Id] int NOT NULL IDENTITY,
        [Matricula] nvarchar(20) NOT NULL,
        [Nome] nvarchar(150) NOT NULL,
        [Endereco] nvarchar(250) NULL,
        [Telefone] nvarchar(20) NULL,
        [Email] nvarchar(150) NULL,
        [Titulacao] nvarchar(100) NOT NULL,
        [FormaContratacao] nvarchar(max) NULL,
        [CurriculoResumido] nvarchar(1000) NULL,
        [Ativo] bit NOT NULL,
        [Excluido] bit NOT NULL,
        CONSTRAINT [PK_Professores] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [SolicitacoesHistorico] (
        [Id] int NOT NULL IDENTITY,
        [DataSolicitacao] datetime2 NOT NULL,
        [DataEmissao] datetime2 NULL,
        [Resultado] nvarchar(50) NOT NULL,
        [AlunoId] int NOT NULL,
        CONSTRAINT [PK_SolicitacoesHistorico] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SolicitacoesHistorico_Alunos_AlunoId] FOREIGN KEY ([AlunoId]) REFERENCES [Alunos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [PreRequisitos] (
        [Id] int NOT NULL IDENTITY,
        [DisciplinaId] int NOT NULL,
        [DisciplinaRequisitoId] int NOT NULL,
        CONSTRAINT [PK_PreRequisitos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PreRequisitos_Disciplinas_DisciplinaId] FOREIGN KEY ([DisciplinaId]) REFERENCES [Disciplinas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PreRequisitos_Disciplinas_DisciplinaRequisitoId] FOREIGN KEY ([DisciplinaRequisitoId]) REFERENCES [Disciplinas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Prazos] (
        [Id] int NOT NULL IDENTITY,
        [Tipo] int NOT NULL,
        [DataLimite] datetime2 NOT NULL,
        [Ativo] bit NOT NULL,
        [PeriodoAcademicoId] int NOT NULL,
        CONSTRAINT [PK_Prazos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Prazos_PeriodosAcademicos_PeriodoAcademicoId] FOREIGN KEY ([PeriodoAcademicoId]) REFERENCES [PeriodosAcademicos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Afastamentos] (
        [Id] int NOT NULL IDENTITY,
        [DataInicio] datetime2 NOT NULL,
        [DataFim] datetime2 NOT NULL,
        [Motivo] nvarchar(250) NOT NULL,
        [Situacao] nvarchar(30) NOT NULL,
        [ProfessorId] int NOT NULL,
        CONSTRAINT [PK_Afastamentos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Afastamentos_Professores_ProfessorId] FOREIGN KEY ([ProfessorId]) REFERENCES [Professores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [NomeCompleto] nvarchar(150) NOT NULL,
        [Ativo] bit NOT NULL,
        [AlunoId] int NULL,
        [ProfessorId] int NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUsers_Alunos_AlunoId] FOREIGN KEY ([AlunoId]) REFERENCES [Alunos] ([Id]),
        CONSTRAINT [FK_AspNetUsers_Professores_ProfessorId] FOREIGN KEY ([ProfessorId]) REFERENCES [Professores] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Disponibilidades] (
        [Id] int NOT NULL IDENTITY,
        [DiaSemana] int NOT NULL,
        [HoraInicio] time NOT NULL,
        [HoraFim] time NOT NULL,
        [ProfessorId] int NOT NULL,
        CONSTRAINT [PK_Disponibilidades] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Disponibilidades_Professores_ProfessorId] FOREIGN KEY ([ProfessorId]) REFERENCES [Professores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Habilitacoes] (
        [Id] int NOT NULL IDENTITY,
        [ProfessorId] int NOT NULL,
        [DisciplinaId] int NOT NULL,
        CONSTRAINT [PK_Habilitacoes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Habilitacoes_Disciplinas_DisciplinaId] FOREIGN KEY ([DisciplinaId]) REFERENCES [Disciplinas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Habilitacoes_Professores_ProfessorId] FOREIGN KEY ([ProfessorId]) REFERENCES [Professores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Turmas] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NOT NULL,
        [Nome] nvarchar(100) NOT NULL,
        [DiaSemana] int NOT NULL,
        [HoraInicio] time NOT NULL,
        [HoraFim] time NOT NULL,
        [Local] nvarchar(100) NOT NULL,
        [Capacidade] int NOT NULL,
        [Status] int NOT NULL,
        [DisciplinaId] int NOT NULL,
        [ProfessorId] int NOT NULL,
        [PeriodoAcademicoId] int NOT NULL,
        CONSTRAINT [PK_Turmas] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Capacidade] CHECK ([Capacidade] BETWEEN 10 AND 50),
        CONSTRAINT [FK_Turmas_Disciplinas_DisciplinaId] FOREIGN KEY ([DisciplinaId]) REFERENCES [Disciplinas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Turmas_PeriodosAcademicos_PeriodoAcademicoId] FOREIGN KEY ([PeriodoAcademicoId]) REFERENCES [PeriodosAcademicos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Turmas_Professores_ProfessorId] FOREIGN KEY ([ProfessorId]) REFERENCES [Professores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Matriculas] (
        [Id] int NOT NULL IDENTITY,
        [DataInscricao] datetime2 NOT NULL,
        [Status] int NOT NULL,
        [MediaFinal] decimal(5,2) NULL,
        [PercentualFrequencia] decimal(5,2) NOT NULL,
        [Excluido] bit NOT NULL,
        [AlunoId] int NOT NULL,
        [TurmaId] int NOT NULL,
        CONSTRAINT [PK_Matriculas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Matriculas_Alunos_AlunoId] FOREIGN KEY ([AlunoId]) REFERENCES [Alunos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Matriculas_Turmas_TurmaId] FOREIGN KEY ([TurmaId]) REFERENCES [Turmas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Avaliacoes] (
        [Id] int NOT NULL IDENTITY,
        [Tipo] int NOT NULL,
        [Nota] decimal(4,2) NOT NULL,
        [DataLancamento] datetime2 NOT NULL,
        [MatriculaId] int NOT NULL,
        CONSTRAINT [PK_Avaliacoes] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Nota] CHECK (CAST([Nota] AS decimal(4,2)) BETWEEN 0 AND 10),
        CONSTRAINT [FK_Avaliacoes_Matriculas_MatriculaId] FOREIGN KEY ([MatriculaId]) REFERENCES [Matriculas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE TABLE [Frequencias] (
        [Id] int NOT NULL IDENTITY,
        [TotalAulas] int NOT NULL,
        [AulasPresentes] int NOT NULL,
        [PercentualPresenca] decimal(5,2) NOT NULL,
        [DataAtualizacao] datetime2 NOT NULL,
        [MatriculaId] int NOT NULL,
        CONSTRAINT [PK_Frequencias] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Frequencia] CHECK ([AulasPresentes] BETWEEN 0 AND [TotalAulas]),
        CONSTRAINT [FK_Frequencias_Matriculas_MatriculaId] FOREIGN KEY ([MatriculaId]) REFERENCES [Matriculas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_Afastamentos_ProfessorId] ON [Afastamentos] ([ProfessorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Alunos_CPF] ON [Alunos] ([CPF]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Alunos_MatriculaAcademica] ON [Alunos] ([MatriculaAcademica]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_AspNetUsers_AlunoId] ON [AspNetUsers] ([AlunoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_AspNetUsers_ProfessorId] ON [AspNetUsers] ([ProfessorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Avaliacoes_MatriculaId_Tipo] ON [Avaliacoes] ([MatriculaId], [Tipo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Disciplinas_Codigo] ON [Disciplinas] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Disponibilidades_ProfessorId_DiaSemana_HoraInicio] ON [Disponibilidades] ([ProfessorId], [DiaSemana], [HoraInicio]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Frequencias_MatriculaId] ON [Frequencias] ([MatriculaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_Habilitacoes_DisciplinaId] ON [Habilitacoes] ([DisciplinaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Habilitacoes_ProfessorId_DisciplinaId] ON [Habilitacoes] ([ProfessorId], [DisciplinaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Matriculas_AlunoId_TurmaId] ON [Matriculas] ([AlunoId], [TurmaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_Matriculas_TurmaId] ON [Matriculas] ([TurmaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PeriodosAcademicos_Codigo] ON [PeriodosAcademicos] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Prazos_PeriodoAcademicoId_Tipo] ON [Prazos] ([PeriodoAcademicoId], [Tipo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PreRequisitos_DisciplinaId_DisciplinaRequisitoId] ON [PreRequisitos] ([DisciplinaId], [DisciplinaRequisitoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_PreRequisitos_DisciplinaRequisitoId] ON [PreRequisitos] ([DisciplinaRequisitoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Professores_Matricula] ON [Professores] ([Matricula]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_SolicitacoesHistorico_AlunoId] ON [SolicitacoesHistorico] ([AlunoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Turmas_Codigo] ON [Turmas] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_Turmas_DisciplinaId] ON [Turmas] ([DisciplinaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_Turmas_PeriodoAcademicoId] ON [Turmas] ([PeriodoAcademicoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    CREATE INDEX [IX_Turmas_ProfessorId] ON [Turmas] ([ProfessorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215211402_ModeloInicialSCA'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215211402_ModeloInicialSCA', N'10.0.16');
END;

COMMIT;
GO

