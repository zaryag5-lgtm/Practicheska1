//Ответы на вопросы:
//1.Литералы - фиксированное значение, записанное в коде. Примеры литералов: double a = 34.5 ; string b = "abcd" ; char c = 'A'.
//2.String - по сути обычная строка, в которой можно записать как слово, буквы, так и цифры. Char - это не просто строка, а 16-битная единица кода. То есть примером: char c = 'A'. Может вывестись просто символ А, а может вывестись её номер или точка 65 (если написать ...WriteLine((int)c)
// String - "", Char - ''.
//3.Var по сути присваивает переменной определённое значение, которое видит после =. То есть var a = 5 (тип данных int), var b = "ABC" (string)
// У var x и var y = null не компилируются, потому что во втором случае у пустое значение, а для х ничего не определено.
// Нельзя, тк к переменной n уже присвоен тип данных int.
//4.int.Parse -  преобразование строки в int. (если не числовые значения, а, например АБС). Convert.ToInt32 - тоже преобразует в int, но может позволить преобразовать и null (результатом будет 0)
// int.TryParse - 
//5. a) Первое выведет просто строку "A B\C", а второе выведет количество символом благодаря .Leght
//   b) Выведет просто всё, что в скобках, тк перед ними есть знак @, а второе выведет количество символов.
//   c) Первое выведет 66, тк А = 65, 65+1=66. Второе выведет В, тк число 66 соответсвует В.
//   d) Первое выведет целое значение деления а/b = 3 (целая чать). Второе выведет уже 3.0, тк вычисляется сначала диление, а потом применяется тип данных double. Третье же 3.5.

//Задание 2. Методы.
//4.1
public static class MyMath
{ 
    public static int Square(int x)
    {
        return x * x;
    }
    public static int Max(int a, int b)
    { 
        return a>b ? a : b;
    }
    public static bool IsEven(int n)
    {
        return n%2 == 0;
    }
    public static void PrintLine(string text)
    {
        Console.WriteLine("----");
        Console.WriteLine(text);
        Console.WriteLine("----");
    }
}

//4.2
public class Lamp
{
    bool IsOn = false;
    public void TurnOn()
    {
        IsOn = true;
    }
    public void TurnOff()
    {
        IsOn = false;
    }
    public string Status()
    {
        if (IsOn)
        {
            return "Включена";
        }
        else
        {
            return "Выключена";
        }
    }
}

class Program
{
        static void Main(string[] args)
    {
        //Вывод методов.
        Console.WriteLine(MyMath.Square(6));
        Console.WriteLine(MyMath.Max(3, 7));
        Console.WriteLine(MyMath.IsEven(4));
        MyMath.PrintLine("Привет");

        //Задание 1. Escape-последовательности
        Console.WriteLine("Имя:\tОлег\nПуть:\t\"C:\\Users\\Admin\"\n\u00A9 2026");

        //Проверка 4.2
        Lamp lamp = new Lamp();
        lamp.TurnOn();
        Console.WriteLine("Статус лампы:" + lamp.Status());
        lamp.TurnOff();
        Console.WriteLine("Статус лампы:" + lamp.Status());

        //Массивы и методы массивов.
        int[] nums = { 5, 3, 9, 1, 7 };
        
        //5.1
        Console.WriteLine(nums.Length);
        Console.WriteLine(nums[0]);
        Console.WriteLine(nums[nums.Length - 1]);

        int sum = 0;
        int min = nums[0];
        int max = nums[0];

        for (int i = 0; i < nums.Length; i++)
        {
            sum += nums[i];

            if (nums[i] < min)
                min = nums[i];

            if (nums[i] > max)
                max = nums[i];
        }

        Console.WriteLine($"Сумма: {sum}");
        Console.WriteLine($"Минимум: {min}");
        Console.WriteLine($"Максимум: {max}");

        //5.2
        Array.Sort(nums);
        Console.WriteLine(string.Join(", ", nums));

        Array.Reverse(nums);
        Console.WriteLine(string.Join(", ", nums));

        int index = Array.IndexOf(nums, 9);
        Console.WriteLine(index);
      
        int[] dst = new int[nums.Length];
        Array.Copy(nums, dst, nums.Length);
        Console.WriteLine(string.Join(", ", dst));

        Array.Resize(ref nums, 8);
        Console.WriteLine(string.Join(", ", nums));

        Array.Clear(nums, 0, 2);
        Console.WriteLine(string.Join(", ", nums));

        //5.3
        Console.WriteLine(nums[nums.Length]);
        //По сути программа не может запуститься и выдаёт: System.IndexOutOfRangeException: "Index was outside the bounds of the array."
        //nums[nums.Length] — обращение к несуществующему индексу → IndexOutOfRangeException.

        //5.4
        int[] b = nums;
        b[0] = 100;
        //nums[0] станет равен 100, тк int[] - это ссылочный тип данных. int[] b = nums - здесь мы не создаём новый массив, а по сути привязываем b к nums.
        //Копию можно создать через метод Clone() - возвращает новый объект и через Array.Copy - оно копирует элементы из одного массива в другой.
    }
}

