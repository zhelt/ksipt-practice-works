namespace ZheltovChimitsarievPractice15_12_2026;

internal class Program {
    enum httpStatus : short {
        Ok = 200,
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404
    }

    [Flags]
    enum Roles {
        None = 0,
        User = 1 << 0,
        Moderator = 1 << 1,
        Admin = 1 << 2
    }

    private static void Main( string[] args ) {
        // 1
        Console.WriteLine( httpStatus.NotFound.ToString() );
        Console.WriteLine( (httpStatus)401 );

        // 2

        Roles userRoles = Roles.User | Roles.Moderator;
        Console.WriteLine( userRoles.ToString() );

        Console.WriteLine( userRoles.HasFlag(Roles.Admin) );
        Console.WriteLine( userRoles.HasFlag(Roles.Moderator) );

        // 3

        bool adminParsed = Enum.TryParse( "Admin", out Roles adminRole );
        bool superAdminParsed = Enum.TryParse( "SuperAdmin", out Roles superAdminRole ); // None

        Console.WriteLine( adminRole );
        Console.WriteLine( superAdminRole );

        foreach ( Roles role in Enum.GetValues<httpStatus>() ) Console.WriteLine( role );
        
        Console.WriteLine( Enum.IsDefined<httpStatus>( (httpStatus)999 ) ); // False. В enum Roles не определено имя со значением 999.

        // 4

        Roles myRole = Roles.User | Roles.Moderator;
        // 001 | 010 = 011

        if ( myRole.HasFlag(Roles.Admin) || myRole.HasFlag(Roles.Moderator) )
            Console.WriteLine( "Admin message" );
        else
            Console.WriteLine( "User Message" );

        // myRole == Roles.Admin сравнивает числовое значение. В случае, если myRole = Roles.User | Roles.Moderator, идёт сравнение значения 3 в переменной и значения 4, соответствующего Roles.Admin.
        // Enum.HasFlag(Roles.Admin) проверяет установлен ли бит, соответствующий Admin. В случае с значением User | Moderator, он не установлен.
    }
}