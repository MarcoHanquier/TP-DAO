CREATE TABLE Album (
    Id          INT IDENTITY PRIMARY KEY,
    Nom        NVARCHAR(100) NOT NULL,
    DateCreation DATETIME     NOT NULL,
    Version    REAL           NOT NULL
);

CREATE TABLE Dessin (
    Id          INT IDENTITY PRIMARY KEY,
    Nom        NVARCHAR(100) NOT NULL,
    DateCreation DATETIME     NOT NULL,
    Version    REAL           NOT NULL,
    AlbumId    INT NULL REFERENCES Album(Id)
);

CREATE TABLE Figure (
    Id        INT IDENTITY PRIMARY KEY,
    Nom      NVARCHAR(100) NOT NULL,
    Type     NVARCHAR(50)  NOT NULL,
    X        INT NOT NULL,
    Y        INT NOT NULL,
    X2       INT NULL,
    Y2       INT NULL,
    Rayon    INT NULL,
    Couleur  NVARCHAR(30) NOT NULL,
    DessinId INT NOT NULL REFERENCES Dessin(Id)
);
