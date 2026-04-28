CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;
CREATE TABLE "Productos" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Productos" PRIMARY KEY AUTOINCREMENT,
    "Nombre" TEXT NOT NULL,
    "Precio" TEXT NOT NULL,
    "Categoria" TEXT NOT NULL,
    "Activo" INTEGER NOT NULL,
    "FechaIngreso" TEXT NOT NULL
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260428222258_Inicial', '10.0.7');

COMMIT;

