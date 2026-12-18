CREATE DATABASE IF NOT EXISTS frogger_db
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE frogger_db;

SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS partida;
DROP TABLE IF EXISTS mapa;
DROP TABLE IF EXISTS usuario;

SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE usuario (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL UNIQUE,
    highscore INT NOT NULL DEFAULT 0,
    mejor_distancia INT NOT NULL DEFAULT 0,
    total_saltos INT NOT NULL DEFAULT 0,
    total_carriles INT NOT NULL DEFAULT 0,
    total_muertes INT NOT NULL DEFAULT 0,
    partidas_jugadas INT NOT NULL DEFAULT 0,
    tiempo_jugado_segundos DOUBLE NOT NULL DEFAULT 0
) ENGINE=InnoDB;

CREATE TABLE mapa (
    id_mapa INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE partida (
    id_partida INT AUTO_INCREMENT PRIMARY KEY,
    fecha DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    puntaje INT NOT NULL DEFAULT 0,
    tiempo_jugado INT NOT NULL DEFAULT 0,
    cant_carriles INT NOT NULL DEFAULT 0,
    cant_saltos INT NOT NULL DEFAULT 0,
    muertes INT NOT NULL DEFAULT 0,
    id_usuario INT NOT NULL,
    id_mapa INT NOT NULL,

    CONSTRAINT fk_partida_usuario
    FOREIGN KEY (id_usuario)
    REFERENCES usuario(id_usuario)
    ON DELETE CASCADE,

    CONSTRAINT fk_partida_mapa
    FOREIGN KEY (id_mapa)
    REFERENCES mapa(id_mapa)
    ON DELETE RESTRICT
) ENGINE=InnoDB;

INSERT INTO mapa (nombre)
VALUES ('Mapa Principal');

SHOW TABLES;

SELECT * FROM usuario;
SELECT * FROM mapa;
SELECT * FROM partida;

