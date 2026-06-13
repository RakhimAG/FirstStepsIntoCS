using Microsoft.VisualBasic.FileIO;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace hw_1;

internal class Program
{
    static void Main(string[] args)
    {
        // TASK 1
        FizzBuzz();

        // TASK 2
        NumberPercent();

        // TASK 3
        CreateFourDigitNumber();

        // TASK 4
        SwapDigits();

        // TASK 5
        TemperatureTranslation();

        // TASK 6
        EvenNumsInRange();
    }

    // Задание 1
//        Пользователь вводит с клавиатуры число в диапазоне от 1 до 100.
//        Если число кратно 3 (делится на 3 без остатка) нужно вывести слово Fizz.
//        Если число кратно 5 нужно вывести слово Buzz.
//        Если число кратно 3 и 5 нужно вывести Fizz Buzz.
//        Если число не кратно не 3 и 5 нужно вывести само число.
//        Если пользователь ввел значение не в диапазоне от 1 до 100 требуется вывести сообщение об ошибке.
    static void FizzBuzz()
    {
        int number = 0;

        while (true)
        {
            Console.Write("Enter number between 1 and 100 : ");

            int.TryParse(Console.ReadLine(), out number);

            if (number >= 1 && number <= 100) 
                break;
            else 
                Console.WriteLine("\nInvalid input! Try again..");
        }

        if (number % 3 == 0 && number % 5 == 0) { Console.WriteLine("Fizz Buzz"); }
        else if (number % 3 == 0)               { Console.WriteLine("Fizz"); }
        else if (number % 5 == 0)               { Console.WriteLine("Buzz"); }
        else                                    { Console.WriteLine(number); }
    }


    //  Задание 2
    // Пользователь вводит с клавиатуры два числа.
    // Первое число — это значение, второе число процент,
    // который необходимо посчитать.
    // Например, мы ввели с клавиатуры 90 и 10.
    // Требуется вывести на экран 10 процентов от 90. Результат: 9.
    static void NumberPercent()
    {
        float number = 0;
        float percent = 0;
        bool is_number = false;

        while (true)
        {
            Console.Write("Enter any number : ");
            is_number = float.TryParse(Console.ReadLine(), out number);

            if (!is_number)
            {
                Console.WriteLine("Invalid Input! Try again..");
                continue;
            }

            Console.Write("Enter percent of a number: ");
            is_number = float.TryParse(Console.ReadLine(), out percent);

            if (!is_number)
            {
                Console.WriteLine("Invalid Input, not a number! Try again..");
                continue;
            }
            else if ((percent >= 1 && percent <= 100) == false)
            {
                Console.WriteLine("Invalid Input, % should in range of 1 and 100! Try again..");
                continue;
            }

            break;
        }

        float result = number * (percent / 100);
        Console.WriteLine($"Result is : {result}");
    }

    // Задание 3
    // Пользователь вводит с клавиатуры четыре цифры.
    // Необходимо создать число, содержащее эти цифры.
    // Например, если с клавиатуры введено 1, 5, 7, 8 тогда нужно сформировать число 1578.
    // (С помощью арифметических операторов)
    static void CreateFourDigitNumber()
    {
        int digit = 0;
        int result = 0;

        for (int i = 1, exponent = 1000; i <= 4; i++, exponent /= 10)
        {
            Console.Write($"Enter {i} digit : ");
            int.TryParse(Console.ReadLine(), out digit);

            if (digit / 10 != 0 || digit < 0)
            {
                Console.WriteLine("Invalid input, only 1 positive digit required!");
                return;
            }

            result += digit * exponent;
        }

        Console.WriteLine($"Result is : {result}");
    }

    
    // Задание 4
    // Пользователь вводит шестизначное число.
    // После чего пользователь вводит номера разрядов для обмена цифр.
    // Например, если пользователь ввёл один и шесть — это значит,
    // что надо обменять местами первую и шестую цифры.
    // Число 723895 должно превратиться в 523897. (С помощью арифметических операторов)
    // Если пользователь ввел не шестизначное число требуется вывести сообщение об ошибке.
    static void SwapDigits()
    {
        int result = 0;
        int number = 0;
        int expanent = 100000;

        int first_index = 0;
        int second_index = 0;

        #region Checking Validness of Input
        while (true)
        {
            Console.Write("Enter 6 digit number : ");

            if (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Invalid Input, you did not enter a number! Try again..");
                continue;
            }
            else if (!(number / expanent >= 1) || !(number / expanent <= 9))
            {
                Console.WriteLine("Invalid input, given number should have 6 digits");
                continue;
            }

            Console.WriteLine("Enter first index of digit to swap (1 - 6): ");
            int.TryParse(Console.ReadLine(), out first_index);
            if (first_index <= 0 || first_index > 6)
            {
                Console.WriteLine("Invalid input! It should be 1 - 6");
                continue;
            }

            Console.WriteLine("Enter first index of digit to swap (1 - 6): ");
            int.TryParse(Console.ReadLine(), out second_index);
            if (second_index <= 0 || second_index > 6)
            {
                Console.WriteLine("Invalid input! It should be 1 - 6!");
                continue;
            }

            break;
        }
        #endregion

        if (first_index > second_index)
        {
            int temp = second_index;
            second_index = first_index;
            first_index = temp;
        }
        else if (first_index == second_index)
        {
            result = number;
            Console.WriteLine($"Result is : {result}");
            return;
        }

        #region Calculating Result
        for (int i = 1, digit = 0; i <= 6; i++, expanent /= 10)
        {

            if (i == first_index)
            {
                digit = (number / IntPow(10, 6 - second_index)) % 10;
                result += digit * expanent;
                continue;
            }
            else if (i == second_index)
            {
                digit = (number / IntPow(10, 6 - first_index)) % 10;
                result += digit * expanent;
                continue;
            }
            digit = (number / expanent) % 10;
            result += digit * expanent;
        }
        #endregion

        Console.WriteLine($"Result is {result}");
    }

    static int IntPow(int number, int exp)
    {
        int result = 1;
        for (int i = 0; i < exp; i++)
        {
            result *= number;
        }
        return result;
    }

    // Задание 5
    // Пользователь вводит с клавиатуры показания температуры.
    // В зависимости от выбора пользователя программа
    // переводит температуру из Фаренгейта в Цельсий или наоборот.

    enum Options
    {
        TO_CELSIUS = 1,
        TO_FAHRENHEIT
    }

    static void TemperatureTranslation()
    {
        double temperature = 0;
        short user_choice = 0;

        double result = 0;

        while (true)
        {
            Console.Write("Enter temperature (In C* or F*) : ");

            if (!double.TryParse( Console.ReadLine(), out temperature ))
            {
                Console.WriteLine("Invalid input, you should enter a number!");
                continue;
            }

            
            Console.WriteLine("Choose an option : ");
            Console.WriteLine("\t1. Translate to Celsius");
            Console.WriteLine("\t2. Translate to Fahrenheit");
            Console.Write("Your choice (1-2) : ");
            if (!short.TryParse(Console.ReadLine(), out user_choice))
            {
                Console.WriteLine("Invalid input, you should enter option's index (1 - 2)!");
                continue;
            }
            else if (user_choice < 1 || user_choice > 2)
            {
                Console.WriteLine("Invalid input, that option does not exist (1 - 2)!");
                continue;
            }

            break;
        }

        switch ((Options)user_choice)
        {
            case Options.TO_CELSIUS:
                result = (temperature - 32) * (5.0 / 9.0);
                Console.WriteLine($"Result is : {result} Celsius");
                break;
            case Options.TO_FAHRENHEIT:
                result = (temperature * 1.8) + 32;
                Console.WriteLine($"Result is : {result} Fahrenheit");
                break;
        }
    }

    // Задание 6
    //  Пользователь вводит с клавиатуры два числа.
    //  Нужно показать все четные числа в указанном диапазоне.
    //  Если границы диапазона указаны неправильно требуется произвести нормализацию границ.
    //  Например, пользователь ввел 20 и 11, требуется нормализация,
    //  после которой начало диапазона станет равно 11, а конец 20.
    static void EvenNumsInRange()
    {
        int start = 0;
        int end = 0;

        while (true)
        {
            Console.Write("Enter START of range : ");
            if (!int.TryParse(Console.ReadLine(), out start))
            {
                Console.WriteLine("It should be a number! Try again..");
                continue;
            }

            Console.Write("Enter END of range : ");
            if (!int.TryParse(Console.ReadLine(), out end))
            {
                Console.WriteLine("It should be a number! Try again..");
                continue;
            }

            break;
        }

        if (start > end)
        {
            int temp = start;
            start = end;
            end = temp;
        }
        else if (end == start)
        {
            Console.WriteLine($"There is no numbers in range {start} and {end}");
            return;
        }

        int shifting = 0;
        if (start % 2 == 0) shifting = 2;
        else                shifting = 1;

        Console.Write($"All the even number between {start} and {end} is : ");
        for (int i = start; i <= end; i += shifting)
        {
            Console.Write($"[{i}] ");
        }
        Console.WriteLine();
    }
}
