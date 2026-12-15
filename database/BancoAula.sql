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
GO

CREATE TABLE [Agencias] (
    [Id] int NOT NULL IDENTITY,
    [Codigo] nvarchar(10) NOT NULL,
    [Nome] nvarchar(120) NOT NULL,
    [Endereco] nvarchar(200) NOT NULL,
    CONSTRAINT [PK_Agencias] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Clientes] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(120) NOT NULL,
    [Cpf] nvarchar(14) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [Telefone] nvarchar(20) NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Contas] (
    [Id] int NOT NULL IDENTITY,
    [Numero] nvarchar(20) NOT NULL,
    [Tipo] nvarchar(40) NOT NULL,
    [Status] nvarchar(40) NOT NULL,
    [Saldo] decimal(12,2) NOT NULL,
    [CriadaEm] datetime2 NOT NULL,
    [ClienteId] int NOT NULL,
    [AgenciaId] int NOT NULL,
    CONSTRAINT [PK_Contas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Contas_Agencias_AgenciaId] FOREIGN KEY ([AgenciaId]) REFERENCES [Agencias] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Contas_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Cartoes] (
    [Id] int NOT NULL IDENTITY,
    [NumeroHash] nvarchar(64) NOT NULL,
    [UltimosQuatro] nvarchar(4) NOT NULL,
    [Limite] decimal(12,2) NOT NULL,
    [LimiteDisponivel] decimal(12,2) NOT NULL,
    [Status] nvarchar(40) NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    [ContaId] int NOT NULL,
    CONSTRAINT [PK_Cartoes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Cartoes_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Emprestimos] (
    [Id] int NOT NULL IDENTITY,
    [ValorSolicitado] decimal(12,2) NOT NULL,
    [ValorTotal] decimal(12,2) NOT NULL,
    [TaxaJurosMensal] decimal(8,4) NOT NULL,
    [QuantidadeParcelas] int NOT NULL,
    [Status] nvarchar(40) NOT NULL,
    [DataContratacao] datetime2 NOT NULL,
    [ContaId] int NOT NULL,
    CONSTRAINT [PK_Emprestimos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Emprestimos_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Transacoes] (
    [Id] int NOT NULL IDENTITY,
    [Tipo] nvarchar(40) NOT NULL,
    [Valor] decimal(12,2) NOT NULL,
    [Descricao] nvarchar(300) NULL,
    [Data] datetime2 NOT NULL,
    [ContaId] int NOT NULL,
    [ContaDestinoId] int NULL,
    CONSTRAINT [PK_Transacoes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Transacoes_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [ComprasCartao] (
    [Id] int NOT NULL IDENTITY,
    [Valor] decimal(12,2) NOT NULL,
    [Estabelecimento] nvarchar(160) NOT NULL,
    [Data] datetime2 NOT NULL,
    [Paga] bit NOT NULL,
    [CartaoId] int NOT NULL,
    CONSTRAINT [PK_ComprasCartao] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ComprasCartao_Cartoes_CartaoId] FOREIGN KEY ([CartaoId]) REFERENCES [Cartoes] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Parcelas] (
    [Id] int NOT NULL IDENTITY,
    [Numero] int NOT NULL,
    [Valor] decimal(12,2) NOT NULL,
    [Vencimento] datetime2 NOT NULL,
    [Status] nvarchar(40) NOT NULL,
    [PagaEm] datetime2 NULL,
    [EmprestimoId] int NOT NULL,
    CONSTRAINT [PK_Parcelas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Parcelas_Emprestimos_EmprestimoId] FOREIGN KEY ([EmprestimoId]) REFERENCES [Emprestimos] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Cartoes_ContaId] ON [Cartoes] ([ContaId]);
GO

CREATE UNIQUE INDEX [IX_Cartoes_NumeroHash] ON [Cartoes] ([NumeroHash]);
GO

CREATE UNIQUE INDEX [IX_Clientes_Cpf] ON [Clientes] ([Cpf]);
GO

CREATE INDEX [IX_ComprasCartao_CartaoId] ON [ComprasCartao] ([CartaoId]);
GO

CREATE INDEX [IX_Contas_AgenciaId] ON [Contas] ([AgenciaId]);
GO

CREATE INDEX [IX_Contas_ClienteId] ON [Contas] ([ClienteId]);
GO

CREATE UNIQUE INDEX [IX_Contas_Numero] ON [Contas] ([Numero]);
GO

CREATE INDEX [IX_Emprestimos_ContaId] ON [Emprestimos] ([ContaId]);
GO

CREATE INDEX [IX_Parcelas_EmprestimoId] ON [Parcelas] ([EmprestimoId]);
GO

CREATE INDEX [IX_Transacoes_ContaId] ON [Transacoes] ([ContaId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261215011005_InitialCreate', N'8.0.11');
GO

COMMIT;
GO

