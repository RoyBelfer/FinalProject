-- FitFood - Create.sql
-- סדר יצירה: קודם טבלאות עצמאיות, אחר כך טבלאות עם מפתחות זרים

-- ===== טבלאות עצמאיות =====
CREATE TABLE GoalsTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE AllergiesTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE FoodsTbl (            -- ערכים תזונתיים ל-100 גרם
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(100) NOT NULL,
    Calories FLOAT NOT NULL,
    Protein  FLOAT NOT NULL,
    Carbs    FLOAT NOT NULL,
    Fat      FLOAT NOT NULL
);

-- ===== טבלאות התלויות בעצמאיות =====
CREATE TABLE UsersTbl (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Fname    NVARCHAR(50)  NOT NULL,
    Lname    NVARCHAR(50)  NOT NULL,
    Email    NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(50)  NOT NULL,
    Birthday DATE  NOT NULL,
    Gender   NVARCHAR(10) NOT NULL,
    Height   FLOAT NOT NULL,       -- בס"מ
    Weight   FLOAT NOT NULL,       -- בק"ג
    Goal     INT NOT NULL FOREIGN KEY REFERENCES GoalsTbl(Id)
);

CREATE TABLE RecipesTbl (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    Instructions NVARCHAR(MAX) NOT NULL,
    Goal         INT NOT NULL FOREIGN KEY REFERENCES GoalsTbl(Id)
);

-- ===== טבלאות קישור ומעקב =====
CREATE TABLE UserAllergiesTbl (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    [User]  INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Allergy INT NOT NULL FOREIGN KEY REFERENCES AllergiesTbl(Id)
);

CREATE TABLE RecipeFoodsTbl (
    Id     INT IDENTITY(1,1) PRIMARY KEY,
    Recipe INT NOT NULL FOREIGN KEY REFERENCES RecipesTbl(Id),
    Food   INT NOT NULL FOREIGN KEY REFERENCES FoodsTbl(Id),
    Grams  FLOAT NOT NULL
);

CREATE TABLE MealPlansTbl (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    [User]        INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Name          NVARCHAR(100) NOT NULL,
    StartDate     DATE NOT NULL,
    DailyCalories INT  NOT NULL
);

CREATE TABLE FoodLogTbl (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    [User]  INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Food    INT NOT NULL FOREIGN KEY REFERENCES FoodsTbl(Id),
    Grams   FLOAT NOT NULL,
    LogDate DATE NOT NULL
);

CREATE TABLE WeightLogTbl (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    [User]  INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Weight  FLOAT NOT NULL,
    LogDate DATE NOT NULL
);
