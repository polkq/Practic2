using System;

class WorkbookApp
{
    static void ShowMainMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║        РАБОЧАЯ ТЕТРАДЬ 2 - ЦИКЛЫ     ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║ Выберите задание для выполнения:     ║");
            Console.WriteLine("║                                      ║");
            Console.WriteLine("║  1. Вычисление ряда Маклорена        ║");
            Console.WriteLine("║  2. Проверка счастливого билета      ║");
            Console.WriteLine("║  3. Сокращение обыкновенной дроби    ║");
            Console.WriteLine("║  4. Игра 'Угадай число'              ║");
            Console.WriteLine("║  5. Симулятор кофейного аппарата     ║");
            Console.WriteLine("║  6. Модель лабораторного опыта       ║");
            Console.WriteLine("║  7. Расчет колонизации Марса         ║");
            Console.WriteLine("║                                      ║");
            Console.WriteLine("║  0. Завершение работы программы      ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("\nВведите номер задания: ");

            string menuChoice = Console.ReadLine();
            
            switch (menuChoice)
            {
                case "1": RunMaclaurinSeries(); break;
                case "2": RunLuckyTicketCheck(); break;
                case "3": RunFractionReduction(); break;
                case "4": RunNumberGuessingGame(); break;
                case "5": RunCoffeeMachineSim(); break;
                case "6": RunLabExperiment(); break;
                case "7": RunMarsColonization(); break;
                case "0": 
                    Console.WriteLine("\nРабота программы завершена.");
                    return;
                default:
                    Console.WriteLine("\nОшибка: выберите номер от 0 до 7!");
                    WaitForKey();
                    break;
            }
        }
    }

    // ЗАДАНИЕ 1: Вычисление ряда Маклорена для e^x
    static void RunMaclaurinSeries()
    {
        Console.WriteLine("\n══════════════════════════════════════");
        Console.WriteLine("ЗАДАНИЕ 1: ВЫЧИСЛЕНИЕ РЯДА МАКЛОРЕНА");
        Console.WriteLine("══════════════════════════════════════");

        try
        {
            double xValue = ReadDouble("Введите значение x: ");
            double precision = ReadDouble("Введите точность вычислений (e < 0.01): ");
            
            if (precision >= 0.01 || precision <= 0)
                throw new ArgumentException("Точность должна быть в диапазоне: 0 < e < 0.01");

            double seriesResult = ComputeMaclaurinSeries(xValue, precision);
            double exactResult = Math.Exp(xValue);
            
            Console.WriteLine($"\nРезультаты вычислений:");
            Console.WriteLine($"Сумма ряда (точность {precision}): {seriesResult:F8}");
            Console.WriteLine($"Точное значение e^{xValue}: {exactResult:F8}");
            Console.WriteLine($"Абсолютная погрешность: {Math.Abs(exactResult - seriesResult):E2}");

            int termIndex = ReadInteger("\nВведите номер члена ряда (n ≥ 0): ", 0);
            double termValue = ComputeSeriesTerm(xValue, termIndex);
            Console.WriteLine($"Значение {termIndex}-го члена ряда: {termValue:E6}");
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
        
        WaitForKey();
    }

    static double ComputeMaclaurinSeries(double x, double precision)
    {
        double sum = 0.0;
        double currentTerm = 1.0;
        int termCount = 0;
        const int maxTerms = 500;

        while (Math.Abs(currentTerm) > precision && termCount < maxTerms)
        {
            sum += currentTerm;
            termCount++;
            currentTerm = ComputeSeriesTerm(x, termCount);
            
            if (double.IsInfinity(sum)) 
                throw new OverflowException("Ряд расходится - слишком большое значение x");
        }

        if (termCount >= maxTerms)
            Console.WriteLine("Достигнут лимит итераций вычисления");

        return sum;
    }

    static double ComputeSeriesTerm(double x, int n)
    {
        try
        {
            return Math.Pow(x, n) / ComputeFactorial(n);
        }
        catch (OverflowException)
        {
            throw new OverflowException("Переполнение при вычислении члена ряда");
        }
    }

    static double ComputeFactorial(int number)
    {
        if (number < 0) 
            throw new ArgumentException("Факториал определен только для неотрицательных чисел");
        
        if (number == 0) return 1.0;
        
        double result = 1.0;
        for (int i = 1; i <= number; i++)
        {
            result *= i;
            if (double.IsInfinity(result)) 
                throw new OverflowException("Слишком большое значение для вычисления факториала");
        }
        return result;
    }

    // ЗАДАНИЕ 2: Проверка счастливого билета
    static void RunLuckyTicketCheck()
    {
        Console.WriteLine("\n══════════════════════════════════════");
        Console.WriteLine("ЗАДАНИЕ 2: ПРОВЕРКА СЧАСТЛИВОГО БИЛЕТА");
        Console.WriteLine("══════════════════════════════════════");

        try
        {
            Console.Write("Введите шестизначный номер билета: ");
            string ticketNumber = Console.ReadLine();

            if (!IsValidTicketNumber(ticketNumber))
                throw new ArgumentException("Номер должен состоять из 6 цифр");

            int firstSum = GetDigitSum(ticketNumber, 0, 3);
            int secondSum = GetDigitSum(ticketNumber, 3, 3);

            Console.WriteLine($"\nАнализ билета {ticketNumber}:");
            Console.WriteLine($"Сумма первых трех цифр: {firstSum}");
            Console.WriteLine($"Сумма последних трех цифр: {secondSum}");

            if (firstSum == secondSum)
                Console.WriteLine("🎉 Результат: БИЛЕТ СЧАСТЛИВЫЙ!");
            else
                Console.WriteLine("❌ Результат: билет обычный");
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
        
        WaitForKey();
    }

    static bool IsValidTicketNumber(string number)
    {
        if (string.IsNullOrEmpty(number) || number.Length != 6)
            return false;

        foreach (char symbol in number)
        {
            if (symbol < '0' || symbol > '9')
                return false;
        }
        return true;
    }

    static int GetDigitSum(string number, int start, int count)
    {
        int sum = 0;
        for (int i = start; i < start + count; i++)
        {
            sum += int.Parse(number[i].ToString());
        }
        return sum;
    }

    // ЗАДАНИЕ 3: Сокращение дроби
    static void RunFractionReduction()
    {
        Console.WriteLine("\n══════════════════════════════════════");
        Console.WriteLine("ЗАДАНИЕ 3: СОКРАЩЕНИЕ ОБЫКНОВЕННОЙ ДРОБИ");
        Console.WriteLine("══════════════════════════════════════");

        try
        {
            int numerator = ReadInteger("Введите числитель дроби (M): ");
            int denominator = ReadInteger("Введите знаменатель дроби (N): ");

            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель не может быть нулевым");

            int commonDivisor = FindGreatestCommonDivisor(numerator, denominator);
            int reducedNum = numerator / commonDivisor;
            int reducedDen = denominator / commonDivisor;

            if (reducedDen < 0)
            {
                reducedNum = -reducedNum;
                reducedDen = -reducedDen;
            }

            Console.WriteLine($"\nИсходная дробь: {numerator}/{denominator}");
            Console.WriteLine($"Наибольший общий делитель: {commonDivisor}");
            
            if (reducedDen == 1)
                Console.WriteLine($"Сокращенная дробь: {reducedNum}");
            else
                Console.WriteLine($"Сокращенная дробь: {reducedNum}/{reducedDen}");
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
        
        WaitForKey();
    }

    static int FindGreatestCommonDivisor(int first, int second)
    {
        first = Math.Abs(first);
        second = Math.Abs(second);
        
        while (second != 0)
        {
            int remainder = first % second;
            first = second;
            second = remainder;
        }
        return first;
    }

    // ЗАДАНИЕ 4: Игра "Угадай число"
    static void RunNumberGuessingGame()
    {
        Console.WriteLine("\n══════════════════════════════════════");
        Console.WriteLine("ЗАДАНИЕ 4: ИГРА 'УГАДАЙ ЧИСЛО'");
        Console.WriteLine("══════════════════════════════════════");
        
        Console.WriteLine("Загадайте целое число от 0 до 63.");
        Console.WriteLine("Отвечайте на вопросы: '1' - ДА, '0' - НЕТ");

        try
        {
            int lowerBound = 0;
            int upperBound = 63;
            int questionCount = 0;

            while (questionCount < 6)
            {
                int currentGuess = (lowerBound + upperBound) / 2;
                Console.Write($"\nВаше число больше {currentGuess}? (1/0): ");
                
                string userAnswer = Console.ReadLine();
                
                if (userAnswer != "0" && userAnswer != "1")
                    throw new ArgumentException("Неверный ответ! Используйте: 1 - ДА, 0 - НЕТ");

                if (userAnswer == "1")
                {
                    lowerBound = currentGuess + 1;
                }
                else
                {
                    upperBound = currentGuess;
                }
                
                questionCount++;

                if (lowerBound == upperBound)
                {
                    Console.WriteLine($"\n🎯 Я угадал! Ваше число: {lowerBound}");
                    Console.WriteLine($"Количество вопросов: {questionCount}");
                    WaitForKey();
                    return;
                }
            }

            Console.WriteLine($"\n🤔 Мой ответ: {lowerBound}");
            Console.WriteLine("Я угадал ваше число?");
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
        
        WaitForKey();
    }

    // ЗАДАНИЕ 5: Симулятор кофейного аппарата
    static void RunCoffeeMachineSim()
    {
        Console.WriteLine("\n══════════════════════════════════════");
        Console.WriteLine("ЗАДАНИЕ 5: СИМУЛЯТОР КОФЕЙНОГО АППАРАТА");
        Console.WriteLine("══════════════════════════════════════");

        try
        {
            int waterSupply = ReadInteger("Введите начальный запас воды (мл): ", 0);
            int milkSupply = ReadInteger("Введите начальный запас молока (мл): ", 0);

            CoffeeMachine machine = new CoffeeMachine(waterSupply, milkSupply);
            machine.Run();
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
        
        WaitForKey();
    }

    class CoffeeMachine
    {
        private int water;
        private int milk;
        private int americanoCount;
        private int latteCount;
        private int totalIncome;

        private const int WaterPerAmericano = 300;
        private const int WaterPerLatte = 30;
        private const int MilkPerLatte = 270;
        private const int PriceAmericano = 150;
        private const int PriceLatte = 170;

        public CoffeeMachine(int initialWater, int initialMilk)
        {
            water = initialWater;
            milk = initialMilk;
        }

        public void Run()
        {
            Console.WriteLine("\nКофейный аппарат запущен и готов к работе!");

            while (true)
            {
                Console.WriteLine($"\nТекущие запасы: Вода - {water} мл, Молоко - {milk} мл");
                Console.WriteLine("Доступные напитки:");
                
                if (CanMakeAmericano()) 
                    Console.WriteLine("  1 - Американо (300 мл воды, 150 руб)");
                if (CanMakeLatte()) 
                    Console.WriteLine("  2 - Латте (30 мл воды, 270 мл молока, 170 руб)");
                
                Console.WriteLine("  0 - Завершить работу аппарата");
                Console.Write("Выберите напиток: ");

                string selection = Console.ReadLine();

                switch (selection)
                {
                    case "1" when CanMakeAmericano():
                        MakeAmericano();
                        break;
                    case "2" when CanMakeLatte():
                        MakeLatte();
                        break;
                    case "0":
                        ShowFinalReport();
                        return;
                    default:
                        Console.WriteLine("Неверный выбор или недостаточно ингредиентов!");
                        break;
                }

                if (!CanMakeAnyDrink())
                {
                    Console.WriteLine("\n⚠️  Ингредиенты закончились!");
                    ShowFinalReport();
                    return;
                }
            }
        }

        private bool CanMakeAmericano() => water >= WaterPerAmericano;
        private bool CanMakeLatte() => water >= WaterPerLatte && milk >= MilkPerLatte;
        private bool CanMakeAnyDrink() => CanMakeAmericano() || CanMakeLatte();

        private void MakeAmericano()
        {
            water -= WaterPerAmericano;
            americanoCount++;
            totalIncome += PriceAmericano;
            Console.WriteLine($"✅ Приготовлен Американо! Стоимость: {PriceAmericano} руб.");
        }

        private void MakeLatte()
        {
            water -= WaterPerLatte;
            milk -= MilkPerLatte;
            latteCount++;
            totalIncome += PriceLatte;
            Console.WriteLine($"✅ Приготовлен Латте! Стоимость: {PriceLatte} руб.");
        }

        private void ShowFinalReport()
        {
            Console.WriteLine("\n══════════════════════════════════════");
            Console.WriteLine("ОТЧЕТ О РАБОТЕ КОФЕЙНОГО АППАРАТА");
            Console.WriteLine("══════════════════════════════════════");
            Console.WriteLine($"Остаток воды: {water} мл");
            Console.WriteLine($"Остаток молока: {milk} мл");
            Console.WriteLine($"Приготовлено Американо: {americanoCount} шт.");
            Console.WriteLine($"Приготовлено Латте: {latteCount} шт.");
            Console.WriteLine($"Общая выручка: {totalIncome} руб.");
        }
    }

    // ЗАДАНИЕ 6: Модель лабораторного опыта
    static void RunLabExperiment()
    {
        Console.WriteLine("\n══════════════════════════════════════");
        Console.WriteLine("ЗАДАНИЕ 6: МОДЕЛЬ ЛАБОРАТОРНОГО ОПЫТА");
        Console.WriteLine("══════════════════════════════════════");

        try
        {
            int initialBacteria = ReadInteger("Введите начальное количество бактерий (N): ", 0);
            int antibioticDrops = ReadInteger("Введите количество капель антибиотика (X): ", 0);

            SimulateExperiment(initialBacteria, antibioticDrops);
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
        
        WaitForKey();
    }

    static void SimulateExperiment(int bacteria, int drops)
    {
        int currentBacteria = bacteria;
        int antibioticPower = 10 * drops;
        int hourCount = 0;

        Console.WriteLine("\nЧас | Бактерии | Мощность антибиотика");
        Console.WriteLine("----|----------|-------------------");

        while (antibioticPower > 0 && currentBacteria > 0 && hourCount < 100)
        {
            hourCount++;
            currentBacteria *= 2; // Удвоение бактерий
            currentBacteria -= antibioticPower; // Действие антибиотика
            
            if (currentBacteria < 0) currentBacteria = 0;

            Console.WriteLine($"{hourCount,3} | {currentBacteria,8} | {antibioticPower,17}");

            antibioticPower -= drops;
            if (antibioticPower < 0) antibioticPower = 0;
        }

        Console.WriteLine($"\nЭксперимент завершен через {hourCount} часов");
        Console.WriteLine($"Финальное количество бактерий: {currentBacteria}");
    }

    // ЗАДАНИЕ 7: Расчет колонизации Марса
    static void RunMarsColonization()
    {
        Console.WriteLine("\n══════════════════════════════════════");
        Console.WriteLine("ЗАДАНИЕ 7: РАСЧЕТ КОЛОНИЗАЦИИ МАРСА");
        Console.WriteLine("══════════════════════════════════════");

        try
        {
            int modulesCount = ReadInteger("Введите количество модулей (n): ", 1);
            
            Console.Write("Введите размеры модуля (ширина высота): ");
            int[] moduleSize = ReadTwoIntegers();
            
            Console.Write("Введите размеры поля (ширина высота): ");
            int[] fieldSize = ReadTwoIntegers();

            int maxProtection = FindMaxProtectionThickness(modulesCount, moduleSize[0], moduleSize[1], fieldSize[0], fieldSize[1]);

            if (maxProtection == -1)
                Console.WriteLine("❌ Размещение модулей невозможно");
            else
                Console.WriteLine($"✅ Максимальная толщина защиты: {maxProtection} м");
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
        
        WaitForKey();
    }

    static int FindMaxProtectionThickness(int modules, int modWidth, int modHeight, int fieldWidth, int fieldHeight)
    {
        if (!CanPlaceModules(modules, modWidth, modHeight, fieldWidth, fieldHeight, 0))
            return -1;

        int minThickness = 0;
        int maxThickness = Math.Min(fieldWidth, fieldHeight) / 2;
        int bestThickness = 0;

        while (minThickness <= maxThickness)
        {
            int currentThickness = (minThickness + maxThickness) / 2;
            
            if (CanPlaceModules(modules, modWidth, modHeight, fieldWidth, fieldHeight, currentThickness))
            {
                bestThickness = currentThickness;
                minThickness = currentThickness + 1;
            }
            else
            {
                maxThickness = currentThickness - 1;
            }
        }

        return bestThickness;
    }

    static bool CanPlaceModules(int modules, int width, int height, int fieldW, int fieldH, int protection)
    {
        int protectedWidth = width + 2 * protection;
        int protectedHeight = height + 2 * protection;

        bool orientation1 = CheckOrientation(modules, protectedWidth, protectedHeight, fieldW, fieldH);
        bool orientation2 = CheckOrientation(modules, protectedHeight, protectedWidth, fieldW, fieldH);

        return orientation1 || orientation2;
    }

    static bool CheckOrientation(int modules, int elemWidth, int elemHeight, int fieldWidth, int fieldHeight)
    {
        if (fieldWidth < elemWidth || fieldHeight < elemHeight)
            return false;

        int cols = fieldWidth / elemWidth;
        int rows = fieldHeight / elemHeight;
        
        return cols * rows >= modules;
    }

    // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
    static double ReadDouble(string message)
    {
        Console.Write(message);
        if (!double.TryParse(Console.ReadLine(), out double result))
            throw new FormatException("Ошибка: введите корректное число");
        return result;
    }

    static int ReadInteger(string message, int minValue = int.MinValue)
    {
        Console.Write(message);
        if (!int.TryParse(Console.ReadLine(), out int result) || result < minValue)
            throw new FormatException($"Ошибка: введите целое число ≥ {minValue}");
        return result;
    }

    static int[] ReadTwoIntegers()
    {
        string[] parts = Console.ReadLine().Split();
        if (parts.Length != 2)
            throw new FormatException("Ошибка: введите два числа через пробел");

        if (!int.TryParse(parts[0], out int first) || !int.TryParse(parts[1], out int second))
            throw new FormatException("Ошибка: введите целые числа");

        return new int[] { first, second };
    }

    static void ShowError(string message)
    {
        Console.WriteLine($"\n⚠️  Ошибка: {message}");
    }

    static void WaitForKey()
    {
        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }

    static void Main()
    {
        ShowMainMenu();
    }
}