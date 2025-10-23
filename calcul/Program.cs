using calcul;
using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        ICaculators calculator = new Caculators();

        while (true)
        {
            try
            {
                Console.Write("Введите операцию (+, -, *, /, sq, cb, sqrt, sin, cos, tan)  или '0' для выхода: ");

                string operation = Console.ReadLine().ToLower();

                
                if (operation == "0")
                {
                    Console.WriteLine("Выход из программы...");
                    break;
                }

                double result = 0;
                bool validOp = true;

                if (operation == "+" || operation == "-" || operation == "*" || operation == "/")
                {
                    Console.Write("Введите первое число: ");
                    double a = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Введите второе число: ");
                    double b = Convert.ToDouble(Console.ReadLine());

                    if (operation == "+") result = calculator.Add(a, b);
                    else if (operation == "-") result = calculator.Subst(a, b);
                    else if (operation == "*") result = calculator.Multi(a, b);
                    else if (operation == "/")
                    {
                        if (b != 0) result = calculator.Div(a, b);
                        else
                        {
                            Console.WriteLine("Нельзя на 0");
                            validOp = false;
                        }
                    }
                }
                else if (operation == "sq" || operation == "cb" || operation == "sqrt" ||
                         operation == "sin" || operation == "cos" || operation == "tan")
                {
                    Console.Write("Введите число: ");
                    double a = Convert.ToDouble(Console.ReadLine());

                    if (operation == "sq") result = calculator.Square(a);
                    else if (operation == "cb") result = calculator.Cube(a);
                    else if (operation == "sqrt") result = calculator.SquareRoot(a);
                    else if (operation == "sin") result = calculator.Sin(a);
                    else if (operation == "cos") result = calculator.Cos(a);
                    else if (operation == "tan") result = calculator.Tan(a);
                }
                else
                {
                    Console.WriteLine("Неизвестная операция");
                    validOp = false;
                }

                if (validOp)
                {
                    Console.WriteLine($"Результат: {result}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine(); 
    }
}