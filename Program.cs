namespace Calculator;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Калькулятор ===");
        Console.WriteLine("Для выхода введите ';' в любой момент\n");

        while (true)
        {
            try
            {
                double firstNumber = ReadNumber("Введите первое число: ");
                double secondNumber = ReadNumber("Введите второе число: ");

                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Сложение (+)");
                Console.WriteLine("2. Вычитание (-)");
                Console.WriteLine("3. Умножение (*)");
                Console.WriteLine("4. Деление (/)");
                Console.Write("Ваш выбор: ");

                string? operation = Console.ReadLine();
                if (ShouldExit(operation))
                    break;

                double result = PerformOperation(firstNumber, secondNumber, operation);
                Console.WriteLine($"\nРезультат: {result}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}\n");
            }
        }
    }

    static double ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (ShouldExit(input))
                Environment.Exit(0);

            if (double.TryParse(input, out double number))
                return number;

            Console.WriteLine("Ошибка: введите корректное число!");
        }
    }

    static bool ShouldExit(string? input)
    {
        return input == ";";
    }

    static double PerformOperation(double first, double second, string? operation)
    {
        return operation switch
        {
            "1" or "+" => first + second,
            "2" or "-" => first - second,
            "3" or "*" => first * second,
            "4" or "/" => DivideNumbers(first, second),
            _ => throw new InvalidOperationException("Неизвестная операция")
        };
    }

    static double DivideNumbers(double first, double second)
    {
        if (second == 0)
            throw new DivideByZeroException("Деление на ноль невозможно");

        return first / second;
    }
}
