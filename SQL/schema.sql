CREATE TABLE "Articles" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Articles" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "Original" TEXT NOT NULL,
    "Category" TEXT NOT NULL,
    "Image" TEXT NOT NULL,
    "Intro" TEXT NOT NULL,
    "Body" TEXT NOT NULL
);

CREATE TABLE "Lines" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Lines" PRIMARY KEY AUTOINCREMENT,
    "OrderId" INTEGER NOT NULL,
    "ProductId" INTEGER NOT NULL,
    "Quantity" INTEGER NOT NULL,
    "UnitPrice" INTEGER NOT NULL,
    CONSTRAINT "FK_Lines_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_Lines_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "Members" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Members" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Email" TEXT NOT NULL,
    "IsAdmin" INTEGER NOT NULL,
    "PasswordHash" TEXT NOT NULL,
    "Stamp" TEXT NOT NULL
);

CREATE TABLE "Orders" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Orders" PRIMARY KEY AUTOINCREMENT,
    "MemberId" INTEGER NOT NULL,
    "Customer" TEXT NOT NULL,
    "Pickup" TEXT NOT NULL,
    "Created" TEXT NOT NULL,
    "Status" TEXT NOT NULL,
    CONSTRAINT "FK_Orders_Members_MemberId" FOREIGN KEY ("MemberId") REFERENCES "Members" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "ProductCategories" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_ProductCategories" PRIMARY KEY AUTOINCREMENT,
    "ProductId" INTEGER NOT NULL,
    "Category" TEXT NOT NULL,
    CONSTRAINT "FK_ProductCategories_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE CASCADE
);

CREATE TABLE "Products" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Products" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NOT NULL,
    "Image" TEXT NOT NULL,
    "Price" INTEGER NOT NULL
);

CREATE INDEX "IX_Lines_OrderId" ON "Lines" ("OrderId");

CREATE INDEX "IX_Lines_ProductId" ON "Lines" ("ProductId");

CREATE UNIQUE INDEX "IX_Members_Email" ON "Members" ("Email");

CREATE INDEX "IX_Orders_MemberId" ON "Orders" ("MemberId");

CREATE UNIQUE INDEX "IX_ProductCategories_ProductId" ON "ProductCategories" ("ProductId");

CREATE UNIQUE INDEX IX_SingleOwner ON Members(IsAdmin) WHERE IsAdmin = 1;
