using System;

class Program
{
    static void Main()
    {
        //try
        //{
        //    int x = 5;
        //    int y = x / 0;
        //    Console.WriteLine(y);
        //}
        //catch
        //{
        //    Console.WriteLine("Возникло исключение!");
        //}
        //finally
        //{
        //    Console.WriteLine("Блок finally");
        //}

        //Console.WriteLine("Конец программы");

        //try
        //{
        //    int x = Convert.ToInt32(Console.ReadLine());
        //    int y = x / 0;
        //    Console.WriteLine($"Результат: {y}");
        //}
        //catch (DivideByZeroException ex)
        //{
        //    Console.WriteLine($"Ошибка: {ex.Message}");
        //}
        //catch (FormatException ex)
        //{
        //    Console.WriteLine($"Ошибка: {ex.Message}");
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine($"Произошла ошибка: {ex.Message}");
        //}

        //Console.WriteLine("Конец программы");


        //while (true)
        //{
        //    try
        //    {
        //        Console.Write("Введите первое число: ");
        //        double number1 = Convert.ToDouble(Console.ReadLine());

        //        Console.Write("Введите второе число: ");
        //        double number2 = Convert.ToDouble(Console.ReadLine());

        //        Console.Write("Введите операцию (+, -, *, /): ");
        //        string? op = Console.ReadLine();

        //        double result = 0;

        //        switch (op)
        //        {
        //            case "+":
        //                result = number1 + number2;
        //                break;
        //            case "-":
        //                result = number1 - number2;
        //                break;
        //            case "*":
        //                result = number1 * number2;
        //                break;
        //            case "/":
        //                if (number2 == 0)
        //                    throw new DivideByZeroException("Нельзя делить на ноль!");
        //                result = number1 / number2;
        //                break;
        //            default:
        //                Console.WriteLine("Неизвестная операция!");
        //                continue;
        //        }

        //        Console.WriteLine($"Результат: {result}");
        //    }
        //    catch (FormatException)
        //    {
        //        Console.WriteLine("Ошибка ввода! Введите корректные числа.");
        //    }
        //    catch (DivideByZeroException ex)
        //    {
        //        Console.WriteLine($"Ошибка: {ex.Message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
        //    }
        //    finally
        //    {
        //        Console.WriteLine("Работа калькулятора завершена.");
        //    }

        //    Console.Write("Хотите продолжить? (y/n): ");
        //    if (Console.ReadLine()?.ToLower() != "y")
        //        break;
        //}

        //int number = 12;
        //Console.WriteLine(number.ToString());

        //bool boolean = true;
        //Console.WriteLine(boolean.ToString());

        //DateTime now = DateTime.Now;
        //Console.WriteLine(now.ToString());

        //object me = new();
        //Console.WriteLine(me.ToString());

        //int age = int.Parse("18");
        //DateTime birthday = DateTime.Parse("17 July 2007");
        //Console.WriteLine($"I was born {age} years ago.");
        //Console.WriteLine($"My birthday is {birthday}.");
        //Console.WriteLine($"My birthday is {birthday:D}.");

        //Console.Write("Какой максимальный балл по дисциплинам? ");
        //string? input = Console.ReadLine();
        //if (int.TryParse(input, out int count))
        //{
        //    Console.WriteLine($"Это {count} баллов.");
        //}
        //else
        //{
        //    Console.WriteLine("Некорректный ввод.");
        //}

        //Console.Write("Введите сумму: ");
        //string? amount = Console.ReadLine();
        //try
        //{
        //    decimal amountValue = decimal.Parse(amount);
        //}
        //catch (FormatException) when (amount.Contains("$"))
        //{
        //    Console.WriteLine("В суммах нельзя использовать знак доллара!");
        //}
        //catch (FormatException)
        //{
        //    Console.WriteLine("Суммы должны содержать только цифры!");
        //}


        //try
        //{
        //    checked
        //    {
        //        int x = int.MaxValue - 1;
        //        Console.WriteLine($"Initial value: {x}");
        //        x++;
        //        Console.WriteLine($"After incrementing: {x}");
        //        x++;
        //        Console.WriteLine($"After incrementing: {x}");
        //        x++;
        //        Console.WriteLine($"After incrementing: {x}");
        //    }
        //}
        //catch (OverflowException)
        //{
        //    Console.WriteLine("The code overflowed but I caught the exception.");
        //}

        //static double Add(double a, double b)
        //{
        //    return a * b; 
        //}

        //double a = 4.5;
        //double b = 2.5;
        //double answer = Add(a, b);
        //Console.WriteLine($"{a} + {b} = {answer}");
        //Console.WriteLine("Нажмите ENTER чтобы продолжить.");
        //Console.ReadLine();

        //static double AddCorrect(double a, double b)
        //{
        //    return a + b;
        //}

        //double correctAnswer = AddCorrect(a, b);
        //Console.WriteLine($"{a} + {b} = {correctAnswer}");

        //Задания

        // Задание 1. Расширение функциональности калькулятора
        //CalculatorWithMethods();

        // Задание 3. Проверка деления с защитой от ошибок
        //SafeDivision();

        // Задание 4. Проверка корректности ввода
        ValidateInput();
    }

    // Задание 1 - методы для калькулятора
    //static void CalculatorWithMethods()
    //{
    //    while (true)
    //    {
    //        try
    //        {
    //            Console.Write("Введите первое число: ");
    //            double num1 = Convert.ToDouble(Console.ReadLine());

    //            Console.Write("Введите второе число: ");
    //            double num2 = Convert.ToDouble(Console.ReadLine());

    //            Console.Write("Введите операцию (+, -, *, /, ^): ");
    //            string? operation = Console.ReadLine();

    //            double result = 0;

    //            switch (operation)
    //            {
    //                case "+":
    //                    result = Add(num1, num2);
    //                    break;
    //                case "-":
    //                    result = Subtract(num1, num2);
    //                    break;
    //                case "*":
    //                    result = Multiply(num1, num2);
    //                    break;
    //                case "/":
    //                    result = Divide(num1, num2);
    //                    break;
    //                case "^":
    //                    result = Power(num1, num2);
    //                    break;
    //                default:
    //                    Console.WriteLine("Неизвестная операция!");
    //                    continue;
    //            }

    //            Console.WriteLine($"Результат: {result}");
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine($"Ошибка: {ex.Message}");
    //        }

    //        Console.Write("Введите 'exit' для выхода или нажмите Enter для продолжения: ");
    //        if (Console.ReadLine()?.ToLower() == "exit")
    //            break;
    //    }
    //}

    //static double Add(double a, double b) => a + b;
    //static double Subtract(double a, double b) => a - b;
    //static double Multiply(double a, double b) => a * b;

    //static double Divide(double a, double b)
    //{
    //    if (b == 0)
    //        throw new DivideByZeroException("Нельзя делить на ноль!");
    //    return a / b;
    //}

    //static double Power(double a, double b) => Math.Pow(a, b);

    // Задание 3. Проверка деления с защитой от ошибок
    //static void SafeDivision()
    //{
    //    Console.Write("Введите делимое: ");
    //    double dividend = Convert.ToDouble(Console.ReadLine());

    //    double divisor;
    //    while (true)
    //    {
    //        Console.Write("Введите делитель: ");
    //        divisor = Convert.ToDouble(Console.ReadLine());

    //        if (divisor == 0)
    //        {
    //            Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя:");
    //        }
    //        else
    //        {
    //            break;
    //        }
    //    }

    //    double result = dividend / divisor;
    //    Console.WriteLine($"Результат деления: {result}");
    //}

    // Задание 4. Проверка корректности ввода
    static void ValidateInput()
    {
        int number;
        while (true)
        {
            try
            {
                Console.Write("Введите целое число: ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new FormatException("Введена пустая строка!");
                }

                number = Convert.ToInt32(input);
                break;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}. Пожалуйста, введите корректное целое число.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}. Попробуйте еще раз.");
            }
        }

        Console.WriteLine($"Вы ввели корректное число: {number}");
    }
}