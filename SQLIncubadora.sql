-- 1. CRIAÇÃO DO BANCO DE DADOS
CREATE DATABASE NIDUS_DB;
GO

USE NIDUS_DB;
GO

-- 2. TABELA BASE: USUARIOS (Representa a Classe Base na Herança)
CREATE TABLE Usuarios (
    IdUsuario INT IDENTITY(1,1) NOT NULL,
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Senha VARCHAR(255) NOT NULL, 
    Celular VARCHAR(11) NOT NULL, 
    Perfil VARCHAR(20) NOT NULL, -- 'Admin' ou 'Cliente'
    
    CONSTRAINT PK_Usuarios PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuarios_Email UNIQUE (Email)
);
GO

-- 3. TABELA DERIVADA: CLIENTES_DETALHES (Representa a Classe Herdada/Filha)
CREATE TABLE Clientes_Detalhes (
    IdUsuario INT NOT NULL, 
    CnpjVinculado VARCHAR(14) NOT NULL, 
    
    CONSTRAINT PK_Clientes_Detalhes PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Clientes_Cnpj UNIQUE (CnpjVinculado),
    CONSTRAINT FK_Clientes_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario) ON DELETE CASCADE
);
GO

-- 4. TABELA: FAZENDAS (Locais de instalação)
CREATE TABLE Fazendas (
    IdFazenda INT IDENTITY(1,1) NOT NULL,
    NomeFantasia VARCHAR(100) NOT NULL,
    Cnpj VARCHAR(14) NOT NULL,
    
    CONSTRAINT PK_Fazendas PRIMARY KEY (IdFazenda),
    CONSTRAINT UQ_Fazendas_Cnpj UNIQUE (Cnpj)
);
GO

-- 5. TABELA: ANIMAIS (Presets de Configuração)
CREATE TABLE Animais (
    IdAnimal INT IDENTITY(1,1) NOT NULL,
    NomeEspecie VARCHAR(50) NOT NULL,
    TempMin DECIMAL(4,1) NOT NULL,
    TempMax DECIMAL(4,1) NOT NULL,
    UmidMin INT NOT NULL,
    UmidMax INT NOT NULL,
    LuzMin INT NOT NULL,
    LuzMax INT NOT NULL,
    Tipo VARCHAR(20) NOT NULL, 
    Foto VARBINARY(MAX) NULL,   
    
    CONSTRAINT PK_Animais PRIMARY KEY (IdAnimal)
);
GO

-- 6. TABELA: INCUBADORAS
CREATE TABLE Incubadoras (
    IdIncubadora INT IDENTITY(1,1) NOT NULL,
    NomeIncubadora VARCHAR(50) NOT NULL,
    QuantidadeOvos INT NOT NULL,
    Status VARCHAR(20) NOT NULL,
    IdAnimal INT NOT NULL,
    IdUsuario INT NOT NULL, 
    
    CONSTRAINT PK_Incubadoras PRIMARY KEY (IdIncubadora),
    CONSTRAINT CHK_QuantidadeOvos CHECK (QuantidadeOvos >= 0 AND QuantidadeOvos <= 5),
    CONSTRAINT CHK_StatusIncubadora CHECK (Status IN ('Ativa', 'Inativa')),
    
    CONSTRAINT FK_Incubadoras_Animais FOREIGN KEY (IdAnimal) REFERENCES Animais(IdAnimal),
    CONSTRAINT FK_Incubadoras_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO

-- 7. TABELA: TELEMETRIA (Histórico do IoT)
CREATE TABLE Telemetria (
    IdTelemetria BIGINT IDENTITY(1,1) NOT NULL,
    IdIncubadora INT NOT NULL,
    DataHoraRegistro DATETIME DEFAULT GETDATE() NOT NULL,
    TemperaturaLida DECIMAL(4,1) NOT NULL,
    UmidadeLida INT NOT NULL,
    LuminosidadeLida INT NOT NULL,
    
    CONSTRAINT PK_Telemetria PRIMARY KEY (IdTelemetria),
    CONSTRAINT FK_Telemetria_Incubadoras FOREIGN KEY (IdIncubadora) REFERENCES Incubadoras(IdIncubadora) ON DELETE CASCADE
);
GO

-- CARGA INICIAL DE DADOS
INSERT INTO Usuarios (Nome, Email, Senha, Celular, Perfil)
VALUES ('Administrador Nidus', 'admin@nidus.com', '123456', '11999999999', 'Admin');

INSERT INTO Animais (NomeEspecie, TempMin, TempMax, UmidMin, UmidMax, LuzMin, LuzMax, Tipo, Foto)
VALUES 
('Galinha', 37.2, 37.8, 50, 60, 0, 10, 'Padrão', NULL),
('Jacaré', 30.0, 33.0, 85, 95, 20, 50, 'Padrão', NULL);
GO

-- VIEW DE RESUMO (Exigência de JOIN do trabalho)
CREATE VIEW Vw_ResumoIncubadoras AS
SELECT 
    I.IdIncubadora,
    I.NomeIncubadora,
    I.QuantidadeOvos,
    I.Status AS StatusIncubadora,
    A.NomeEspecie AS AnimalVinculado,
    A.TempMin AS MetaTempMin,
    A.TempMax AS MetaTempMax,
    U.Nome AS Responsavel
FROM Incubadoras I
INNER JOIN Animais A ON I.IdAnimal = A.IdAnimal
INNER JOIN Usuarios U ON I.IdUsuario = U.IdUsuario;
GO

---------------------------------------------------------

USE NIDUS_DB;
GO
ALTER TABLE Animais ADD IdUsuario INT NULL;


ALTER TABLE Usuarios ADD Foto VARBINARY(MAX) NULL;
GO

SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Usuarios'

select * from Clientes_Detalhes

ALTER TABLE Incubadoras ADD IdFazenda INT NULL;
ALTER TABLE Incubadoras ADD CONSTRAINT FK_Incubadoras_Fazendas 
    FOREIGN KEY (IdFazenda) REFERENCES Fazendas(IdFazenda);

    -- Veja quais fazendas existem
SELECT IdFazenda, NomeFantasia FROM Fazendas

-- Atualize as incubadoras sem fazenda para a fazenda correta (troque o 1 pelo id certo)
UPDATE Incubadoras SET IdFazenda = 1 WHERE IdFazenda IS NULL