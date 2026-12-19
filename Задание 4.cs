using System.Net;
class Program
{
    //1
    enum HttpStatus : short
    {
        Ok = 200,
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404
    }

    //2
    [Flags]
    enum Role
    {
        None = 0,
        User = 1 << 0,
        Moderator = 1 << 1,
        Admin = 1 << 2
    }



    static void Main(string[] args)
    {
        //от 1го
        string name = HttpStatus.NotFound.ToString();
        Console.WriteLine(name);

        int www = (int)HttpStatus.Unauthorized;
        Console.WriteLine(www);
        //от 2го
        var userRoles = Role.User | Role.Moderator;
        string fuke = userRoles.ToString();
        Console.WriteLine(fuke);

        bool hasAdmin = userRoles.HasFlag(Role.Admin);
        bool hasModerator = userRoles.HasFlag(Role.Moderator);
        Console.WriteLine(hasAdmin);
        Console.WriteLine(hasModerator);
        //от 3.1 
        Enum.TryParse<Role>("Admin", true, out var s);
        Console.WriteLine(s);
        //при выводе SuperAdmin, возвращается  none, так как такого значения нет в ролях

        //от 3.2
        foreach (var d in Enum.GetValues<HttpStatus>())
            Console.WriteLine(d);
        //от 3.3
        if (!Enum.IsDefined((HttpStatus)999))
            Console.WriteLine(false);
        else Console.WriteLine(true);
        //нет, 999 не является допустимым значением, потому что такого значения нет в нашем enum
        //4
        Role myRole = Role.User | Role.Moderator;
        if (myRole == Role.Admin) //консоль выдает user masssege(false), потому что моя роль теперь не является админом
            Console.WriteLine("Admiin massege");
        else Console.WriteLine("User message");

        bool hasRole = myRole.HasFlag(Role.Admin);
        if (hasRole)
            Console.WriteLine("Admiin massege");
        else Console.WriteLine("User message");

        //В комбинации User | Moderator бит, соответствующий роли Admin, не установлен. Поэтому HasFlag(Roles.Admin) возвращает false.
    }

}
