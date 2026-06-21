DROP DATABASE IF EXISTS gestao_camara;
CREATE DATABASE IF NOT EXISTS gestao_camara CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE gestao_camara;

CREATE TABLE IF NOT EXISTS Utilizador (
    id_utilizador INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    nome_completo VARCHAR(100) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'Funcionario',
    data_criacao DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Municipe (
    id_municipe INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    nif VARCHAR(20) NOT NULL UNIQUE,
    morada VARCHAR(255),
    telefone VARCHAR(20),
    email VARCHAR(100)
);

CREATE TABLE IF NOT EXISTS Pedido (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_municipe INT NOT NULL,
    descricao TEXT NOT NULL,
    data_pedido DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    estado VARCHAR(50) NOT NULL DEFAULT 'Submetido',
    FOREIGN KEY (id_municipe) REFERENCES Municipe(id_municipe) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Licenca (
    id_licenca INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    numero_licenca VARCHAR(50) NOT NULL UNIQUE,
    tipo_licenca VARCHAR(50) NOT NULL,
    data_emissao DATETIME NOT NULL,
    data_validade DATETIME NOT NULL,
    estado VARCHAR(50) NOT NULL DEFAULT 'Emitida',
    FOREIGN KEY (id_pedido) REFERENCES Pedido(id_pedido) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Taxa (
    id_taxa INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    valor DECIMAL(10, 2) NOT NULL,
    data_pagamento DATETIME,
    estado_pagamento VARCHAR(50) NOT NULL DEFAULT 'Pendente',
    FOREIGN KEY (id_pedido) REFERENCES Pedido(id_pedido) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Reclamacao (
    id_reclamacao INT AUTO_INCREMENT PRIMARY KEY,
    id_municipe INT NOT NULL,
    descricao TEXT NOT NULL,
    data_reclamacao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    responsavel VARCHAR(100),
    estado VARCHAR(50) NOT NULL DEFAULT 'Aberta',
    FOREIGN KEY (id_municipe) REFERENCES Municipe(id_municipe) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Servico (
    id_servico INT AUTO_INCREMENT PRIMARY KEY,
    id_municipe INT NOT NULL,
    nome VARCHAR(100) NOT NULL,
    descricao TEXT,
    data_agendamento DATETIME NOT NULL,
    estado VARCHAR(50) NOT NULL DEFAULT 'Agendado',
    FOREIGN KEY (id_municipe) REFERENCES Municipe(id_municipe) ON DELETE CASCADE
);

INSERT IGNORE INTO Utilizador (username, password_hash, nome_completo, role) 
VALUES ('user', '1234', 'Utilizador Padrão', 'Admin');
