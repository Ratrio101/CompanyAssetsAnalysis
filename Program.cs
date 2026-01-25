/* В.Д. Скибчик, МИС-25-1 */

/*Программа 1*/

// Необходимые пространства имен
using System;
using System.Collections.Generic;
using System.IO;

namespace CompanyAssetsAnalysis
{
    class Program
    {

        // Класс для представления актива
        class Asset
        {
            public string Name { get; set; } // название актива
            public decimal Value { get; set; } // баланс актива

            public Asset(string name, decimal value)
            {
                Name = name;
                Value = value;
            }
        }

        // Класс для представления пассива
        class Liability
        {
            public string Name { get; set; } // название пассива
            public decimal Value { get; set; } // баланс пассива

            public Liability(string name, decimal value)
            {
                Name = name;
                Value = value;
            }
        }

        static List<Asset> assets = new List<Asset>(); // список активов
        static List<Liability> liabilities = new List<Liability>(); // список пассивов
        static string dataFile = "company_data.txt"; // путь к файлу с данными об активах и пассивах

        static void Main(string[] args) // точка входа
        {
            ShowWelcomeMessage(); // показ приветствия
            LoadDataFromFile(); // загрузка данных из файла, если они есть :)

            bool running = true; // пока программа работает...
            while (running)
            {
                ShowMenu(); //показываем меню команд

                // здесь пользователь вводит команду
                string command = Console.ReadLine()?.Trim().ToLower(); 

                // дальше идет конструкция switch-case для обработки действий программы в зависимости от введенной команды
                switch (command)
                {
                    case "1": 
                        AddAsset(); // добавление актива
                        break;
                    case "2":
                        AddLiability(); // добавление пассива
                        break;
                    case "3":
                        ShowAllAssets(); // вывод на экран всех активов
                        break;
                    case "4":
                        ShowAllLiabilities(); // вывод на экран всех пассивов
                        break;
                    case "5":
                        CalculateAnalysis(); // расчеты для фин.анализа
                        break;
                    case "6":
                        SaveDataToFile(); // сохранение данных в текстовый файлик
                        break;
                    case "7":
                        LoadDataFromFile(); // загрузка данных из текстового файлика
                        break;
                    case "8":
                        ShowHelp(); // "Помощь"
                        break;
                    case "9": // если пользователь решит выйти...
                        Console.WriteLine("Спасибо за использование программы! До свидания!");
                        running = false;
                        break;
                    default: // в иных ситуациях (например, не та команда или хаотичный порядок букв/цифр и т.д.) (то, что программа не поймет)
                        Console.WriteLine("Неизвестная команда. Введите '8' для просмотра всех команд.");
                        break;
                }

                if (running) // после этого пользователь должен нажать кнопку для продолжения работы
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowWelcomeMessage() // метод, который отвечает за показ приветствия
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("    АНАЛИЗ АКТИВОВ И ПАССИВОВ КОМПАНИИ");
            Console.WriteLine("==========================================");
            Console.WriteLine("Добро пожаловать в программу финансового анализа!");
            Console.WriteLine("Эта программа поможет вам отслеживать активы и пассивы вашей компании.");
            Console.WriteLine("Для начала работы используйте команды ниже.");
            Console.WriteLine("Введите '8' для просмотра всех доступных команд.");
            Console.WriteLine("==========================================\n");
            Console.WriteLine("Для продолжения нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ShowMenu() // показ главного меню с возможностью выбора команды
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("           ГЛАВНОЕ МЕНЮ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Добавить актив");
            Console.WriteLine("2. Добавить пассив");
            Console.WriteLine("3. Показать все активы");
            Console.WriteLine("4. Показать все пассивы");
            Console.WriteLine("5. Рассчитать анализ");
            Console.WriteLine("6. Сохранить данные в файл");
            Console.WriteLine("7. Загрузить данные из файла");
            Console.WriteLine("8. Справка (HELP)");
            Console.WriteLine("9. Выход");
            Console.WriteLine("==========================================");
            Console.Write("Введите номер команды: ");
        }

        static void ShowHelp() // показ справки по работе с программой (Помощь)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("               СПРАВКА (HELP)");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Добавить актив - добавление нового актива компании");
            Console.WriteLine("2. Добавить пассив - добавление нового пассива компании");
            Console.WriteLine("3. Показать все активы - отображение списка всех активов");
            Console.WriteLine("4. Показать все пассивы - отображение списка всех пассивов");
            Console.WriteLine("5. Рассчитать анализ - расчет общих сумм и анализ финансового состояния");
            Console.WriteLine("6. Сохранить данные в файл - сохранение всех данных в текстовый файл");
            Console.WriteLine("7. Загрузить данные из файла - загрузка данных из текстового файла");
            Console.WriteLine("8. Справка - отображение этого сообщения");
            Console.WriteLine("9. Выход - завершение работы программы");
            Console.WriteLine("\nФайл данных: " + dataFile);
            Console.WriteLine("==========================================");
        }

        static void AddAsset() // добавление актива
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("           ДОБАВЛЕНИЕ АКТИВА");
            Console.WriteLine("==========================================");

            Console.Write("Введите название актива: ");
            string name = Console.ReadLine()?.Trim(); // ввод названия актива

            // проверка строки на пустоту (есть ли тут хоть что-нибудь?). Если нет, то показывается обработанная ошибка.
            if (string.IsNullOrEmpty(name)) 
            {
                Console.WriteLine("Ошибка: название актива не может быть пустым.");
                return;
            }

            Console.Write("Введите стоимость актива: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0) // проверка на тип данных. Если все хорошо, актив добавляется в список
            {
                assets.Add(new Asset(name, value));
                Console.WriteLine($"Актив '{name}' успешно добавлен со стоимостью {value:C}");
            }
            else
            {
                Console.WriteLine("Ошибка: введено некорректное значение стоимости.");
            }
        }

        static void AddLiability() // добавление пассива
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("          ДОБАВЛЕНИЕ ПАССИВА");
            Console.WriteLine("==========================================");

            Console.Write("Введите название пассива: ");
            string name = Console.ReadLine()?.Trim(); // ввод названия пассива

            // проверка строки на пустоту (есть ли тут хоть что-нибудь?). Если нет, то показывается обработанная ошибка.
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Ошибка: название пассива не может быть пустым.");
                return;
            }

            // ввод суммы пассива и проверка на тип данных. Если все хорошо, пассив добавляется в список
            Console.Write("Введите сумму пассива: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0)
            {
                liabilities.Add(new Liability(name, value));
                Console.WriteLine($"Пассив '{name}' успешно добавлен с суммой {value:C}");
            }
            else
            {
                Console.WriteLine("Ошибка: введено некорректное значение суммы.");
            }
        }

        static void ShowAllAssets() // показ всех активов
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("               ВСЕ АКТИВЫ");
            Console.WriteLine("==========================================");

            if (assets.Count == 0) // если количество = 0, пишем, что ничего нету...
            {
                Console.WriteLine("Активы отсутствуют.");
            }
            else //если что-то есть, прогоняем цикл по их выводу (перебор).
            {
                for (int i = 0; i < assets.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {assets[i].Name}: {assets[i].Value:C}");
                }
            }

            decimal totalAssets = CalculateTotalAssets(); // подсчет общей стоимости активов
            Console.WriteLine($"\nОбщая стоимость активов: {totalAssets:C}");
            Console.WriteLine("==========================================");
        }

        static void ShowAllLiabilities() // показ всех пассивов
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("              ВСЕ ПАССИВЫ");
            Console.WriteLine("==========================================");

            if (liabilities.Count == 0) // если количество = 0, пишем, что ничего нету...
            {
                Console.WriteLine("Пассивы отсутствуют.");
            }
            else //если что-то есть, прогоняем цикл по их выводу (перебор).
            {
                for (int i = 0; i < liabilities.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {liabilities[i].Name}: {liabilities[i].Value:C}");
                }
            }

            // подсчет общей стоимости пассивов
            decimal totalLiabilities = CalculateTotalLiabilities();
            Console.WriteLine($"\nОбщая сумма пассивов: {totalLiabilities:C}");
            Console.WriteLine("==========================================");
        }

        static void CalculateAnalysis() // проведение финансового анализа
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("          ФИНАНСОВЫЙ АНАЛИЗ");
            Console.WriteLine("==========================================");

            // расчет общих стоимостей активов/пассивов и чистой стоимости (активы минус пассивы)
            decimal totalAssets = CalculateTotalAssets();
            decimal totalLiabilities = CalculateTotalLiabilities();
            decimal netWorth = totalAssets - totalLiabilities;

            Console.WriteLine($"Общая стоимость активов: {totalAssets:C}");
            Console.WriteLine($"Общая сумма пассивов: {totalLiabilities:C}");
            Console.WriteLine($"Чистая стоимость: {netWorth:C}");

            Console.WriteLine("\n==========================================");
            Console.WriteLine("            АНАЛИЗ СОСТОЯНИЯ");
            Console.WriteLine("==========================================");

            if (totalLiabilities == 0) // если пассивов нет
            {
                Console.WriteLine("Пассивы отсутствуют. Компания не имеет обязательств.");
            }
            // если есть, то смотрим по соотношению.
            /*
             * Если данное соотношение более 2, то задается статус ОТЛИЧНОГО фин.состояния
             * Если данное соотношение от 1 до 2, то задается статус ХОРОШЕГО фин.состояния
             * Если данное соотношение = 1, то задается статус НЕЙТРАЛЬНОГО фин.состояния
             * Если данное соотношение менее 1 (т.е. пассивы фактически превышают активы), то задается статус ТРЕВОЖНОГО фин.состояния
             * 
             */
            else
            {
                decimal ratio = totalAssets / totalLiabilities;
                Console.WriteLine($"Коэффициент активов к пассивам: {ratio:F2}");

                if (ratio > 2)
                {
                    Console.WriteLine("Статус: ОТЛИЧНОЕ финансовое состояние");
                }
                else if (ratio > 1)
                {
                    Console.WriteLine("Статус: ХОРОШЕЕ финансовое состояние");
                }
                else if (ratio == 1)
                {
                    Console.WriteLine("Статус: НЕЙТРАЛЬНОЕ финансовое состояние");
                }
                else
                {
                    Console.WriteLine("Статус: ТРЕВОЖНОЕ финансовое состояние");
                    Console.WriteLine("Внимание: Пассивы превышают активы!");
                }
            }

            Console.WriteLine("==========================================");
        }

        static decimal CalculateTotalAssets() // расчет общей стоимости активов
        {
            decimal total = 0;
            foreach (var asset in assets)
            {
                total += asset.Value;
            }
            return total;
        }

        static decimal CalculateTotalLiabilities() // расчет общей стоимости пассивов
        {
            decimal total = 0;
            foreach (var liability in liabilities)
            {
                total += liability.Value;
            }
            return total;
        }

        static void SaveDataToFile() // сохранение данных в текстовый файлик
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(dataFile))
                {
                    // Сохраняем активы
                    writer.WriteLine("[ASSETS]");
                    foreach (var asset in assets)
                    {
                        writer.WriteLine($"{asset.Name},{asset.Value}");
                    }

                    // Сохраняем пассивы
                    writer.WriteLine("[LIABILITIES]");
                    foreach (var liability in liabilities)
                    {
                        writer.WriteLine($"{liability.Name},{liability.Value}");
                    }
                }

                Console.WriteLine($"Данные успешно сохранены в файл: {dataFile}");
            }
            catch (Exception ex) //обработка разного рода исключений
            {
                Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
            }
        }

        static void LoadDataFromFile() // загрузка данных из файла
        {
            if (!File.Exists(dataFile)) // если такого файла нет, то создаем его!
            {
                Console.WriteLine("Файл данных не найден. Будет создан новый при сохранении.");
                return;
            }

            try
            {
                assets.Clear();
                liabilities.Clear();

                using (StreamReader reader = new StreamReader(dataFile))
                {
                    string line;
                    bool readingAssets = false;
                    bool readingLiabilities = false;

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line == "[ASSETS]")
                        {
                            readingAssets = true;
                            readingLiabilities = false;
                            continue;
                        }
                        else if (line == "[LIABILITIES]")
                        {
                            readingAssets = false;
                            readingLiabilities = true;
                            continue;
                        }

                        string[] parts = line.Split(',');
                        if (parts.Length == 2)
                        {
                            if (readingAssets && decimal.TryParse(parts[1], out decimal assetValue))
                            {
                                assets.Add(new Asset(parts[0], assetValue));
                            }
                            else if (readingLiabilities && decimal.TryParse(parts[1], out decimal liabilityValue))
                            {
                                liabilities.Add(new Liability(parts[0], liabilityValue));
                            }
                        }
                    }
                }

                Console.WriteLine($"Данные успешно загружены из файла: {dataFile}");
                Console.WriteLine($"Загружено активов: {assets.Count}, пассивов: {liabilities.Count}");
            }
            catch (Exception ex) // обработка исключений
            {
                Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
            }
        }
    }
}
