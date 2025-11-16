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
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Cafes] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(200) NOT NULL,
        [Descricao] nvarchar(1000) NOT NULL,
        [PrecoBase] decimal(18,2) NOT NULL,
        [ImagemUrl] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Cafes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Clientes] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(max) NOT NULL,
        [DataNascimento] datetime2 NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [Cpf] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [TamanhosCafe] (
        [Id] int NOT NULL IDENTITY,
        [Tamanho] nvarchar(50) NOT NULL,
        [PrecoAdicional] decimal(18,2) NOT NULL,
        [CafeId] int NOT NULL,
        CONSTRAINT [PK_TamanhosCafe] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TamanhosCafe_Cafes_CafeId] FOREIGN KEY ([CafeId]) REFERENCES [Cafes] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Enderecos] (
        [Id] int NOT NULL IDENTITY,
        [Rua] nvarchar(max) NOT NULL,
        [Numero] nvarchar(max) NOT NULL,
        [Bairro] nvarchar(max) NOT NULL,
        [Cidade] nvarchar(max) NOT NULL,
        [Estado] nvarchar(max) NOT NULL,
        [Cep] nvarchar(max) NOT NULL,
        [ClienteId] int NOT NULL,
        CONSTRAINT [PK_Enderecos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Enderecos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [Email] nvarchar(450) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [ClienteId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [Role] nvarchar(50) NOT NULL DEFAULT N'User',
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Usuarios_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Pedidos] (
        [Id] int NOT NULL IDENTITY,
        [ClienteId] int NOT NULL,
        [EnderecoId] int NOT NULL,
        [ValorTotal] real NOT NULL,
        CONSTRAINT [PK_Pedidos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Pedidos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Pedidos_Enderecos_EnderecoId] FOREIGN KEY ([EnderecoId]) REFERENCES [Enderecos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [ItensPedido] (
        [Id] int NOT NULL IDENTITY,
        [PedidoId] int NOT NULL,
        [CafeId] int NOT NULL,
        [TamanhoCafeId] int NULL,
        [Quantidade] int NOT NULL,
        [PrecoUnitario] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_ItensPedido] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ItensPedido_Cafes_CafeId] FOREIGN KEY ([CafeId]) REFERENCES [Cafes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItensPedido_Pedidos_PedidoId] FOREIGN KEY ([PedidoId]) REFERENCES [Pedidos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItensPedido_TamanhosCafe_TamanhoCafeId] FOREIGN KEY ([TamanhoCafeId]) REFERENCES [TamanhosCafe] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Pagamentos] (
        [Id] int NOT NULL IDENTITY,
        [Valor] decimal(18,2) NOT NULL,
        [DataPagamento] datetime2 NOT NULL,
        [PedidoId] int NOT NULL,
        [PagamentoTipo] nvarchar(13) NOT NULL,
        [NumeroCartao] nvarchar(max) NULL,
        [NomeTitular] nvarchar(max) NULL,
        [Bandeira] nvarchar(max) NULL,
        [Ultimos4Digitos] nvarchar(max) NULL,
        [ChavePix] nvarchar(max) NULL,
        [CodigoTransacao] nvarchar(max) NULL,
        CONSTRAINT [PK_Pagamentos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Pagamentos_Pedidos_PedidoId] FOREIGN KEY ([PedidoId]) REFERENCES [Pedidos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'CreatedAt', N'Email', N'PasswordHash', N'Role') AND [object_id] = OBJECT_ID(N'[Usuarios]'))
        SET IDENTITY_INSERT [Usuarios] ON;
    EXEC(N'INSERT INTO [Usuarios] ([Id], [ClienteId], [CreatedAt], [Email], [PasswordHash], [Role])
    VALUES (1, NULL, ''2025-11-15T17:15:00.9520000Z'', N''admin@cafeteria.local'', N''+Qgop50h5XRIrOarGKEkpw==.2tNlq9RlHY9EMi+hYV9nXOGE4OBa+zU5NAc92b/ARpE='', N''Admin'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClienteId', N'CreatedAt', N'Email', N'PasswordHash', N'Role') AND [object_id] = OBJECT_ID(N'[Usuarios]'))
        SET IDENTITY_INSERT [Usuarios] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Enderecos_ClienteId] ON [Enderecos] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ItensPedido_CafeId] ON [ItensPedido] ([CafeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ItensPedido_PedidoId] ON [ItensPedido] ([PedidoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ItensPedido_TamanhoCafeId] ON [ItensPedido] ([TamanhoCafeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Pagamentos_PedidoId] ON [Pagamentos] ([PedidoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Pedidos_ClienteId] ON [Pedidos] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Pedidos_EnderecoId] ON [Pedidos] ([EnderecoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TamanhosCafe_CafeId] ON [TamanhosCafe] ([CafeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Usuarios_ClienteId] ON [Usuarios] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Email] ON [Usuarios] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251115172659_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251115172659_InitialCreate', N'9.0.10');
END;

COMMIT;
GO

