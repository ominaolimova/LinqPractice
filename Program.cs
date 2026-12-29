
using System;
using System.Globalization;
using System.Text;
using static Db;   // чтобы писать Students вместо Db.Students

Console.OutputEncoding = Encoding.UTF8;                  // кириллица в консоли
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // дробные числа через точку: 21.2

Console.WriteLine("=== Задача 1 ===");

var task1 = Students
.Where(s => s.City == "Душанбе")
.Select(s => s.Name);
foreach(var name in  task1)
{
    System.Console.WriteLine(name);
}


Console.WriteLine("=== Задача 2 ===");

var task2 = Students
.Where(s => s.Age > 22);
foreach(var student in task2)
{
    System.Console.WriteLine($"{student.Name} {student.Age}");
}


Console.WriteLine("\n=== Задача 3 ===");

var task3 = Courses
    .Where(c => c.Price > 1000);

foreach (var course in task3)
{
    Console.WriteLine($"{course.Title} — {course.Price}");
}


Console.WriteLine("\n=== Задача 4 ===");

var task4 = Students
    .Where(s => s.Phone == null);

foreach (var student in task4)
{
    Console.WriteLine(student.Name);
}


Console.WriteLine("\n=== Задача 5 ===");

var  task5 =  Groups
    .Where(g => g.IsOnline == true);
foreach(var group in task5)
{
    System.Console.WriteLine($"{group.Name} {group.StartDate}");
}


Console.WriteLine("\n=== Задача 6 ===");

var  task6 = Teachers
.Select((t , Index) => $"{Index +1 } {t.Name}");
foreach(var teacher in task6)
{
    System.Console.WriteLine(teacher);
}



Console.WriteLine("\n=== Задача 7 ===");

var task7 = Students
.Where(s => s.Name.StartsWith("С"));
foreach(var name in task7)
{
    System.Console.WriteLine(name.Name);
}



Console.WriteLine("\n=== Задача 8 ===");

var task8 = Courses
.Select(c => new 
{
    c.Title,
    PerHour = (double)c.Price / c.Hours
});
foreach (var course in task8)
{
    Console.WriteLine($"{course.Title} — {course.PerHour:F1}");
}


Console.WriteLine("\n=== Задача 9 ===");

var task9 = Students
    .OrderBy(s => s.Age)
    .Take(6);

foreach (var student in task9)
{
    Console.WriteLine($"{student.Name} — {student.Age}");
}



Console.WriteLine("\n=== Задача 10 ===");

var task10 = Courses
    .OrderByDescending(c => c.Price);

foreach (var course in task10)
{
    Console.WriteLine($"{course.Title} — {course.Price}");
}


Console.WriteLine("\n=== Задача 11 ===");

var task11 = Students
    .Where(s => s.Age >= 22)
    .OrderBy(s => s.City)
    .ThenBy(s => s.Name);

foreach (var student in task11)
{
    Console.WriteLine($"{student.City} — {student.Name} — {student.Age}");
}


Console.WriteLine("\n=== Задача 13 ===");

var task13 = Grades
    .Where(g => g.StudentId == 3)
    .OrderByDescending(g => g.Score);

foreach (var grade in task13)
{
    Console.WriteLine($"{grade.Topic} — {grade.Score}");
}


Console.WriteLine("\n=== Задача 14 ===");

var task14 = Teachers
    .OrderByDescending(t => t.Experience);

foreach (var teacher in task14)
{
    Console.WriteLine($"{teacher.Name} — {teacher.Experience} лет");
}


// Where	Фильтрует элементы
// Select	Преобразует элементы
// OrderBy	Сортирует по возрастанию
// OrderByDescending	Сортирует по убыванию
// ThenBy	Дополнительная сортировка
// Take	Берёт первые N элементов
// Skip	Пропускает N элементов
// First	Берёт первый элемент
// FirstOrDefault	Первый элемент или null
// Single	Требует ровно один элемент
// Last	Берёт последний элемент
// ElementAt	Берёт элемент по индексу
// Any	Проверяет наличие
// string.Join	Объединяет строки
