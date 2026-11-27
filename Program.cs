using System;
using LibraryLib;

namespace TestProject
{
    /// <summary>
    /// Тестовый проект: демонстрирует весь функционал библиотеки LibraryLib.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // Создаём объект библиотечного класса
            LibraryFunctions library = new LibraryFunctions();

            Console.WriteLine("=== Тестирование библиотеки LibraryLib ===");
            Console.WriteLine();

            // 1. Проверка GetLibraryName()
            Console.WriteLine("1) Название библиотеки:");
            Console.WriteLine("   " + library.GetLibraryName());
            Console.WriteLine();

            // 2. Проверка GetChiefLibrarian()
            Console.WriteLine("2) Главный библиотекарь:");
            Console.WriteLine("   " + library.GetChiefLibrarian());
            Console.WriteLine();

            // 3. Проверка GetStaff()
            Console.WriteLine("3) Список сотрудников:");
            foreach (string employee in library.GetStaff())
            {
                Console.WriteLine("   - " + employee);
            }
            Console.WriteLine();

            // 4. Проверка AddStaff()
            Console.WriteLine("4) Добавляем нового сотрудника \"Смирнов Д.А.\":");
            bool added = library.AddStaff("Смирнов Д.А.");
            Console.WriteLine("   Результат: " + (added ? "сотрудник добавлен" : "ошибка добавления"));

            Console.WriteLine("   Проверяем, что дубликат \"Смирнов Д.А.\" не добавится повторно:");
            bool addedAgain = library.AddStaff("Смирнов Д.А.");
            Console.WriteLine("   Результат: " + (addedAgain ? "добавлен (ошибка!)" : "не добавлен, как и ожидалось"));
            Console.WriteLine();

            // 5. Проверка SetChiefLibrarian()
            Console.WriteLine("5) Меняем главного библиотекаря на \"Сидорова А.В.\":");
            bool changed = library.SetChiefLibrarian("Сидорова А.В.");
            Console.WriteLine("   Результат: " + (changed ? "ФИО изменено" : "ФИО не изменено"));
            Console.WriteLine("   Новый главный библиотекарь: " + library.GetChiefLibrarian());

            Console.WriteLine("   Пробуем назначить \"Незнакомцев Н.Н.\" (его нет в списке сотрудников):");
            bool changedFake = library.SetChiefLibrarian("Незнакомцев Н.Н.");
            Console.WriteLine("   Результат: " + (changedFake ? "ФИО изменено (ошибка!)" : "ФИО не изменено, как и ожидалось"));
            Console.WriteLine();

            // 6. Проверка GenerateBookCode()
            Console.WriteLine("6) Генерация кодов книг (категория HUD, диапазон номеров до 100):");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("   Код книги: " + library.GenerateBookCode("HUD", 100));
            }

            Console.WriteLine();
            Console.WriteLine("=== Тестирование завершено ===");

            // Ждём нажатия клавиши, чтобы окно консоли не закрылось сразу
            Console.ReadKey();
        }
    }
}
