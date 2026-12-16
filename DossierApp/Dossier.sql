IF DB_ID(N'DossierDb') IS NULL
    CREATE DATABASE DossierDb;
GO

USE DossierDb;
GO

IF OBJECT_ID(N'dbo.Dossier', N'U') IS NOT NULL
    DROP TABLE dbo.Dossier;
GO

CREATE TABLE dbo.Dossier
(
    Id        INT IDENTITY(1,1) PRIMARY KEY,   -- Id
    FullName  NVARCHAR(200)  NOT NULL,         -- ФИО
    WarCrimes NVARCHAR(MAX)  NULL,             -- Список военных преступлений
    PhotoUrl  NVARCHAR(500)  NULL              -- Ссылка на фотографию
);
GO

INSERT INTO dbo.Dossier (FullName, WarCrimes, PhotoUrl) VALUES
(N'Йоав Галант',
 N'Ордер на арест МУС от 21.11.2024 (обвинение, не приговор); ' +
 N'Применение голода как метода ведения войны в Газе; ' +
 N'Убийства; ' +
 N'Преследование ',
 N'Photos/photo_1.png'),
(N'Бецалель Смотрич',
 N'Санкции Великобритании, Канады, Австралии, Новой Зеландии и Норвегии за подстрекательство к экстремистскому насилию',
 N'Photos/photo_2.png'),
(N'Итамар Бен-Гвир',
 N'Санкции Великобритании, Канады, Австралии, Новой Зеландии и Норвегии за подстрекательство к экстремистскому насилию',
 N'Photos/photo_3.png'),
(N'Кадымов Рауль Эдуардович',
 N'Захват всех свободных гантелей в зале в особо крупном размере; ' +
 N'Блокада турника: «последний подход» длиной в 40 минут; ' +
 N'Превышение допустимой нормы протеина в организме; ' +
 N'Запуск игры Dota 2 ',
 N'Photos/photo_4.png');
GO

SELECT * FROM dbo.Dossier;
GO
