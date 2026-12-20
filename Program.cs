Console.WriteLine("Задание 1");

Console.Write("A = ");
int a1 = int.Parse(Console.ReadLine());

Console.Write("B = ");
int b1 = int.Parse(Console.ReadLine());

Console.Write("C = ");
int c1 = int.Parse(Console.ReadLine());

int sum1 = a1 + b1 + c1;
int mult1 = a1 * b1 * c1;

Console.WriteLine($"Результат суммы = {sum1}");
Console.WriteLine($"Результат умножения = {mult1}");

Console.WriteLine();


Console.WriteLine("Задание 2");

int number2 = int.Parse(Console.ReadLine());

int res2 = number2 > 0
    ? (number2 % 10) * 10 + number2 / 10
    : -((number2 % 10 * -1) * 10 + number2 / 10 * -1);

Console.WriteLine(res2);

Console.WriteLine();


Console.WriteLine("Задание 3");

Console.Write("Сторона а = ");
int a3 = int.Parse(Console.ReadLine());

Console.Write("Сторона б = ");
int b3 = int.Parse(Console.ReadLine());

double c3 = Math.Sqrt(a3 * a3 + b3 * b3);

Console.WriteLine($"Гипотенуза = {c3}");

Console.WriteLine();


Console.WriteLine("Задание 4");

Console.Write("Объем куба = ");
int v4 = int.Parse(Console.ReadLine());

double a4 = Math.Cbrt(v4);

Console.WriteLine($"Сторона куба = {a4}");

Console.WriteLine();


Console.WriteLine("Задание 5");

Console.Write("Введите номер месяца от 1 до 12 = ");
int month5 = int.Parse(Console.ReadLine());

string mec5 = month5 switch
{
    1 or 3 or 5 or 7 or 8 or 10 or 12 => "В этом месяце 31 день",
    4 or 6 or 9 or 11 => "В этом месяце 30 дней",
    2 => "В этом месяце 28 дней",
    _ => "Вы ввели неверное число"
};

Console.WriteLine(mec5);

Console.WriteLine();


Console.WriteLine("Задание 6");

Console.Write("Введите возраст = ");
int age6 = int.Parse(Console.ReadLine());

switch (age6)
{
    case < 0:
        Console.WriteLine("Возраст не может быть отрицательным");
        break;

    case < 7:
        Console.WriteLine("Стоимость билета = бесплатно");
        break;

    case < 18:
        Console.WriteLine("Стоимость билета = половина");
        break;

    case < 60:
        Console.WriteLine("Стоимость билета = полная");
        break;

    case >= 60:
        Console.WriteLine("Стоимость билета = половина");
        break;
}

Console.WriteLine();


Console.WriteLine("Задание 7");

Console.Write("Сторона а = ");
int a7 = int.Parse(Console.ReadLine());

Console.Write("Сторона б = ");
int b7 = int.Parse(Console.ReadLine());

Console.Write("Сторона с = ");
int c7 = int.Parse(Console.ReadLine());

switch (a7 + b7 > c7 && a7 + c7 > b7 && b7 + c7 > a7)
{
    case true:
        Console.WriteLine("Треугольник существует");

        switch (a7 * a7 + b7 * b7 == c7 * c7 ||
                a7 * a7 + c7 * c7 == b7 * b7 ||
                b7 * b7 + c7 * c7 == a7 * a7)
        {
            case true:
                Console.WriteLine("Треугольник прямоугольный");
                break;

            case false:
                Console.WriteLine("Треугольник не прямоугольный");
                break;
        }

        break;

    case false:
        Console.WriteLine("Треугольника не существует");
        break;
}