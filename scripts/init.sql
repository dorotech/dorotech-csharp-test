CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230212020_InitialCreate') THEN
    CREATE TABLE books (
        "Id" uuid NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Author" character varying(150) NOT NULL,
        "Isbn" character varying(20) NOT NULL,
        "Category" character varying(100) NOT NULL,
        "Publisher" character varying(150) NOT NULL,
        "PublicationYear" integer NOT NULL,
        "Price" numeric(10,2) NOT NULL,
        "StockQuantity" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        CONSTRAINT "PK_books" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230212020_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_books_Isbn" ON books ("Isbn");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230212020_InitialCreate') THEN
    CREATE INDEX "IX_books_Title" ON books ("Title");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261230212020_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261230212020_InitialCreate', '8.0.11');
    END IF;
END $EF$;
COMMIT;

