using System;
using LibraryLib1; // Подключаем нашу библиотеку

namespace TestProject1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Создаем объект нашей библиотеки
            LibraryFunctions lib = new LibraryFunctions();

            Console.WriteLine("ТЕСТИРОВАНИЕ БИБЛИОТЕКИ\n");

            // Тест 1: GetLibraryName
            Console.WriteLine($"Название: {lib.GetLibraryName()}");

            // Тест 2: GetChiefLibrarian
            Console.WriteLine($"Главный библиотекарь: {lib.GetChiefLibrarian()}\n");

            // Тест 3: SetChiefLibrarian (успешный и неуспешный)
            Console.WriteLine("Тест смены библиотекаря");
            lib.SetChiefLibrarian("Петров П.С."); // Есть в списке 
            lib.SetChiefLibrarian("Девяткина Д.Д.");   // Нет в списке 
            Console.WriteLine();

            // Тест 4: GenerateBookCode
            Console.WriteLine("Тест генерации кода книги ---");
            string code = lib.GenerateBookCode("Роман", 1);
            Console.WriteLine($"Сгенерированный код: {code}\n");

            // Тест 5: GetStaff
            Console.WriteLine("Список сотрудников (до)");
            foreach (var person in lib.GetStaff())
            {
                Console.WriteLine(person);
            }

            // Тест 6: AddStaff
            Console.WriteLine("\nДобавление сотрудника");
            lib.AddStaff("Богданова В.А");

            Console.WriteLine("\nСписок сотрудников (после)");
            foreach (var person in lib.GetStaff())
            {
                Console.WriteLine(person);
            }

            Console.ReadKey();
        }
    }
}