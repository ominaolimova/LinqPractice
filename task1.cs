



// using System;
// using System.Globalization;
// using System.Text;
// using static Db;

// Console.OutputEncoding = Encoding.UTF8;
// CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// // Задача 1. Студенты из Душанбе
// Console.WriteLine("=== Задача 1 ===");

// var task1 = Students
//     .Where(s => s.City == "Душанбе")
//     .Select(s => s.Name);

// foreach (var name in task1)
//     Console.WriteLine(name);


// // Задача 2. Студенты старше 22 лет
// Console.WriteLine("\n=== Задача 2 ===");

// var task2 = Students
//     .Where(s => s.Age > 22);

// foreach (var student in task2)
//     Console.WriteLine($"{student.Name} — {student.Age}");


// // Задача 3. Дорогие курсы
// Console.WriteLine("\n=== Задача 3 ===");

// var task3 = Courses
//     .Where(c => c.Price > 1000)
//     .Select(c => c.Title);

// foreach (var title in task3)
//     Console.WriteLine(title);


// // Задача 4. Студенты без телефона
// Console.WriteLine("\n=== Задача 4 ===");

// var task4 = Students
//     .Where(s => s.Phone == null);

// foreach (var student in task4)
//     Console.WriteLine(student.Name);


// // Задача 5. Онлайн-группы
// Console.WriteLine("\n=== Задача 5 ===");

// var task5 = Groups
//     .Where(g => g.IsOnline);

// foreach (var group in task5)
//     Console.WriteLine($"{group.Name} — {group.StartDate:dd.MM.yyyy}");


// // Задача 6. Нумерованный список преподавателей
// Console.WriteLine("\n=== Задача 6 ===");

// var task6 = Teachers
//     .Select((t, i) => $"{i + 1}. {t.Name}");

// foreach (var teacher in task6)
//     Console.WriteLine(teacher);


// // Задача 7. Имена на букву С
// Console.WriteLine("\n=== Задача 7 ===");

// var task7 = Students
//     .Where(s => s.Name.StartsWith("С"));

// foreach (var student in task7)
//     Console.WriteLine(student.Name);


// // Задача 8. Цена за час
// Console.WriteLine("\n=== Задача 8 ===");

// var task8 = Courses
//     .Select(c => new
//     {
//         Title = c.Title,
//         PerHour = (double)c.Price / c.Hours
//     });

// foreach (var course in task8)
//     Console.WriteLine($"{course.Title}: {course.PerHour:F1} сомони/час");


// // Задача 9. Пять самых молодых
// Console.WriteLine("\n=== Задача 9 ===");

// var task9 = Students
//     .OrderBy(s => s.Age)
//     .Take(5);

// foreach (var student in task9)
//     Console.WriteLine($"{student.Name} — {student.Age}");


// // Задача 10. Курсы от дорогих к дешёвым
// Console.WriteLine("\n=== Задача 10 ===");

// var task10 = Courses
//     .OrderByDescending(c => c.Price);

// foreach (var course in task10)
//     Console.WriteLine($"{course.Title} — {course.Price}");


// // Задача 11. Сортировка по двум полям
// Console.WriteLine("\n=== Задача 11 ===");

// var task11 = Students
//     .Where(s => s.Age >= 22)
//     .OrderBy(s => s.City)
//     .ThenBy(s => s.Name);

// foreach (var student in task11)
//     Console.WriteLine($"{student.City} — {student.Name} — {student.Age}");


// // Задача 12. Пагинация
// Console.WriteLine("\n=== Задача 12 ===");

// int page = 3;
// int size = 5;

// var task12 = Students
//     .OrderBy(s => s.Id)
//     .Skip((page - 1) * size)
//     .Take(size);

// foreach (var student in task12)
//     Console.WriteLine($"{student.Id}. {student.Name}");


// // Задача 13. Оценки одного студента
// Console.WriteLine("\n=== Задача 13 ===");

// var task13 = Grades
//     .Where(g => g.StudentId == 3)
//     .OrderByDescending(g => g.Score);

// foreach (var grade in task13)
//     Console.WriteLine($"{grade.Topic}: {grade.Score}");


// // Задача 14. Преподаватели в одну строку
// Console.WriteLine("\n=== Задача 14 ===");

// var task14 = string.Join(", ",
//     Teachers
//         .OrderByDescending(t => t.Experience)
//         .Select(t => $"{t.Name} ({t.Experience})"));

// Console.WriteLine(task14);


// // Задача 15. Первый студент из Бохтара
// Console.WriteLine("\n=== Задача 15 ===");

// var task15 = Students
//     .First(s => s.City == "Бохтар");

// Console.WriteLine($"{task15.Name}, {task15.Age}");


// // Задача 16. Если ничего не нашли
// Console.WriteLine("\n=== Задача 16 ===");

// var task16 = Students
//     .FirstOrDefault(s => s.Age > 40);

// Console.WriteLine(task16?.Name ?? "Не найден");


// // Задача 17. Ровно один элемент
// Console.WriteLine("\n=== Задача 17 ===");

// var task17Course = Courses
//     .Single(c => c.Id == 4);

// var task17Student = Students
//     .Single(s => s.City == "Истаравшан");

// Console.WriteLine(task17Course.Title);
// Console.WriteLine(task17Student.Name);


// // Задача 18. Когда Single падает
// Console.WriteLine("\n=== Задача 18 ===");

// try
// {
//     var student = Students
//         .Single(s => s.City == "Куляб");
// }
// catch (InvalidOperationException ex)
// {
//     Console.WriteLine(ex.Message);
// }

// try
// {
//     var student = Students
//         .Single(s => s.City == "Пенджикент");
// }
// catch (InvalidOperationException ex)
// {
//     Console.WriteLine(ex.Message);
// }


// // Задача 19. Последняя и пятая
// Console.WriteLine("\n=== Задача 19 ===");

// var task19Group = Groups
//     .OrderBy(g => g.StartDate)
//     .Last();

// var task19Student = Students
//     .ElementAt(4);

// Console.WriteLine($"{task19Group.Name} — {task19Group.StartDate:dd.MM.yyyy}");
// Console.WriteLine(task19Student.Name);


// // Задача 20. Есть ли такие?
// Console.WriteLine("\n=== Задача 20 ===");

// var task20a = Students
//     .Any(s => s.Age < 17);

// var task20b = Students
//     .Any(s => s.City == "Истаравшан" && s.Phone == null);

// Console.WriteLine(task20a);
// Console.WriteLine(task20b);
