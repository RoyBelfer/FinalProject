-- FitFood - Insert.sql
-- Same order as in Create: independent tables first
GO

INSERT INTO GoalsTbl (Name) VALUES
(N'Weight loss'), (N'Weight gain'), (N'Muscle gain'), (N'Improve fitness');

INSERT INTO AllergiesTbl (Name) VALUES
(N'Gluten'), (N'Lactose'), (N'Peanuts'), (N'Tree nuts'), (N'Eggs'), (N'Soy');

INSERT INTO FoodsTbl (Name, Calories, Protein, Carbs, Fat) VALUES
(N'Grilled chicken breast', 165, 31, 0, 3.6),
(N'Cooked rice', 130, 2.7, 28, 0.3),
(N'Egg', 155, 13, 1.1, 11),
(N'Oats', 389, 17, 66, 7),
(N'Banana', 89, 1.1, 23, 0.3),
(N'Greek yogurt', 59, 10, 3.6, 0.4),
(N'Avocado', 160, 2, 9, 15),
(N'Salmon', 208, 20, 0, 13),
(N'Baked sweet potato', 90, 2, 21, 0.2),
(N'Broccoli', 34, 2.8, 7, 0.4);

INSERT INTO UsersTbl (Fname, Lname, Email, Password, Birthday, Gender, Height, Weight, Goal) VALUES
(N'Roy', N'Belfer', 'roy@mail.com', '1234', '2008-05-12', N'Male', 178, 72, 3),
(N'Noa', N'Cohen', 'noa@mail.com', '1234', '2000-03-20', N'Female', 165, 68, 1),
(N'Danny', N'Levi', 'dani@mail.com', '1234', '1995-11-02', N'Male', 182, 62, 2);

INSERT INTO RecipesTbl (Name, Instructions, Goal) VALUES
(N'Chicken breast with rice and broccoli', N'Grill the chicken, cook the rice and steam the broccoli. Serve together.', 3),
(N'Oatmeal with banana', N'Cook the oats in water or milk and add sliced banana.', 2),
(N'Salmon and avocado salad', N'Pan-sear the salmon, slice the avocado and serve over a bed of vegetables.', 1);

INSERT INTO UserAllergiesTbl ([User], Allergy) VALUES (2, 2), (3, 4);

INSERT INTO RecipeFoodsTbl (Recipe, Food, Grams) VALUES
(1, 1, 150), (1, 2, 200), (1, 10, 100),
(2, 4, 60),  (2, 5, 100),
(3, 8, 150), (3, 7, 70);

INSERT INTO MealPlansTbl ([User], Name, StartDate, DailyCalories) VALUES
(1, N'Muscle gain plan', '2026-11-30', 2800),
(2, N'Cutting plan', '2026-11-30', 1700);

INSERT INTO FoodLogTbl ([User], Food, Grams, LogDate) VALUES
(1, 1, 200, '2026-11-30'), (1, 2, 250, '2026-11-30'), (1, 3, 120, '2026-11-30'),
(2, 6, 200, '2026-11-30'), (2, 5, 100, '2026-11-30');

INSERT INTO WeightLogTbl ([User], Weight, LogDate) VALUES
(1, 71.0, '2026-11-01'), (1, 71.6, '2026-11-15'), (1, 72.0, '2026-11-30'),
(2, 69.0, '2026-11-01'), (2, 68.5, '2026-11-15'), (2, 68.0, '2026-11-30');