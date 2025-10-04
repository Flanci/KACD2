using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KACD2
{
    internal class Program
    {
        struct ComplexNumber
        {
            public double Real;      // Вещественная часть
            public double Imaginary; // Мнимая часть

            // Конструктор для создания комплексного числа
            public ComplexNumber(double real, double imaginary)
            {
                Real = real;
                Imaginary = imaginary;
            }

            // Сложение комплексных чисел
            public static ComplexNumber Add(ComplexNumber a, ComplexNumber b)
            {
                return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
            }

            // Вычитание комплексных чисел
            public static ComplexNumber Subtract(ComplexNumber a, ComplexNumber b)
            {
                return new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);
            }

            // Умножение комплексных чисел
            public static ComplexNumber Multiply(ComplexNumber a, ComplexNumber b)
            {
                return new ComplexNumber(
                    a.Real * b.Real - a.Imaginary * b.Imaginary,
                    a.Real * b.Imaginary + a.Imaginary * b.Real
                );
            }

            // Деление комплексных чисел
            public static ComplexNumber Divide(ComplexNumber a, ComplexNumber b)
            {
                double denominator = b.Real * b.Real + b.Imaginary * b.Imaginary;
                if (denominator == 0)
                    throw new DivideByZeroException("Деление на ноль невозможно");

                return new ComplexNumber(
                    (a.Real * b.Real + a.Imaginary * b.Imaginary) / denominator,
                    (a.Imaginary * b.Real - a.Real * b.Imaginary) / denominator
                );
            }

            // Модуль комплексного числа
            public double Modulus()
            {
                return Math.Sqrt(Real * Real + Imaginary * Imaginary);
            }

            // Аргумент комплексного числа 
            public double Argument()
            {
                if (Real == 0 && Imaginary == 0)
                    return 0;

                return Math.Atan2(Imaginary, Real);
            }

            // Возврат вещественной части
            public double GetRealPart()
            {
                return Real;
            }

            // Возврат мнимой части
            public double GetImaginaryPart()
            {
                return Imaginary;
            }

            public void Print()
            {
                if (Imaginary >= 0)
                    Console.WriteLine($"{Real} + {Imaginary}i");
                else
                    Console.WriteLine($"{Real} - {-Imaginary}i");
            }

        }
            static void Main(string[] args)
            {
                ComplexNumber currentNumber = new ComplexNumber(0, 0);
                bool exitProgram = false;

                Console.WriteLine("Программа для работы с комплексными числами");
                Console.WriteLine("Текущее число: " + currentNumber);

                while (!exitProgram)
                {
                    DisplayMenu();
                    Console.Write("Выберите команду: ");
                    char command = Console.ReadKey().KeyChar;
                    Console.WriteLine();

                    try
                    {
                        switch (command)
                        {
                            case '1':
                                CreateNewNumber(ref currentNumber);
                                break;

                            case '2':
                                PerformOperation(ref currentNumber, "сложения", ComplexNumber.Add);
                                break;

                            case '3':
                                PerformOperation(ref currentNumber, "вычитания", ComplexNumber.Subtract);
                                break;

                            case '4':
                                PerformOperation(ref currentNumber, "умножения", ComplexNumber.Multiply);
                                break;

                            case '5':
                                PerformOperation(ref currentNumber, "деления", ComplexNumber.Divide);
                                break;

                            case '6':
                                Console.WriteLine("Модуль числа:" + currentNumber.Modulus());
                                break;

                            case '7':
                                Console.WriteLine("Аргумент числа:" + currentNumber.Argument() + " радиан");
                                break;

                            case '8':
                                Console.WriteLine("Вещественная часть:" + currentNumber.GetRealPart());
                                break;

                            case '9':
                                Console.WriteLine("Мнимая часть:" + currentNumber.GetImaginaryPart());
                                break;

                            case 'p':
                            case 'P':
                                Console.Write("Текущее число: ");
                                currentNumber.Print();
                                break;

                            case 'q':
                            case 'Q':
                                exitProgram = true;
                                Console.WriteLine("Выход из программы...");
                                break;

                            default:
                                Console.WriteLine("Неизвестная команда");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка:" + ex.Message);
                    }

                    Console.WriteLine();
                }
            }


            static void DisplayMenu()
            {
                Console.WriteLine("=== МЕНЮ ===");
                Console.WriteLine("1 - Создать новое комплексное число");
                Console.WriteLine("2 - Сложение");
                Console.WriteLine("3 - Вычитание");
                Console.WriteLine("4 - Умножение");
                Console.WriteLine("5 - Деление");
                Console.WriteLine("6 - Модуль");
                Console.WriteLine("7 - Аргумент");
                Console.WriteLine("8 - Вещественная часть");
                Console.WriteLine("9 - Мнимая часть");
                Console.WriteLine("P - Вывод текущего числа");
                Console.WriteLine("Q - Выход из программы");
            }


            static void CreateNewNumber(ref ComplexNumber number)
            {
                Console.Write("Введите вещественную часть: ");
                double real = double.Parse(Console.ReadLine());

                Console.Write("Введите мнимую часть: ");
                double imaginary = double.Parse(Console.ReadLine());

                number = new ComplexNumber(real, imaginary);
                Console.Write("Новое число: ");
                number.Print();
            }

            // Выполнение бинарной операции
            static void PerformOperation(ref ComplexNumber current, string operationName,
                                       Func<ComplexNumber, ComplexNumber, ComplexNumber> operation)
            {
                Console.Write("Введите вещественную часть второго числа: ");
                double real = double.Parse(Console.ReadLine());

                Console.Write("Введите мнимую часть второго числа: ");
                double imaginary = double.Parse(Console.ReadLine());

                ComplexNumber secondNumber = new ComplexNumber(real, imaginary);
                ComplexNumber result = operation(current, secondNumber);

                Console.WriteLine("Результат" + operationName + result);
                current = result; // Записываем результат в исходное число
            }
        }
    }
