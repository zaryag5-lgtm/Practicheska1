//Второе задание.
using System.ComponentModel.DataAnnotations;

int[] tems = { -5, 0, 12, 26, 18, -1, 31 };
//Проходимся по циклу foreach.
foreach (int item in tems)
{
    string recommendation;
    //Теперь для каждого дня выведем температуру и рукомендации по одежде.
    if (item < 0)
    {
        recommendation = "Холодно, наденьте пуховик";
    }
    else if (item >= 0 && item <= 15)
    {
        recommendation = "Прохладно, нужна куртка";
    }
    else if (item >= 16 && item <= 25)
    {
        recommendation = "Ткпло, хватит кофты";
    }
    else { recommendation = "Жарко, берите футболку"; }
    //Выводим знвчения. 
    Console.WriteLine($"Температура {item} - {recommendation}");
}

//Третье задание: логика и остаток от деления.
for (int num = 0; num <= 30; num++) //состовляем цикл for.
{
    if (num % 3 == 0) { Console.WriteLine("Fizz"); }
    else if (num % 5 == 0) { Console.WriteLine("Buzz"); }
    else if (num % 3 == 0 && num % 5 == 0) { Console.WriteLine("FizzBuzz"); }
    else { Console.WriteLine(num); } //пишем условия и выводим их.
}

//Пятое задание: Поиск максимума и подсчёт чётных
int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };
int max = numbers[0];
int f = 0;
int n = 0;
foreach (int number in numbers)
{
    if (number > numbers[0]) { max = number; }
    if (number % 2 == 0) { f += 1; }
    if ((number > 10) && (number < 25)) { n++; }
}
Console.WriteLine($"Максимальное число:{max}");
Console.WriteLine($"Количество чётных чисел:{f}");
Console.WriteLine($"Количество чисел:{n}");

//Четвёртое задание: Ввод данных с проверкой
string secret = "csharp123";
int x = 0;
string slovo = "";
do
{
    Console.Write("Введите пароль:");
    slovo = Console.ReadLine();
    if (slovo == secret) { Console.WriteLine("Доступ разрешён"); }
    x++;
    break;
} while (x <= 3);
if (slovo != secret) { Console.WriteLine("Аккаунт заблокирован"); }
