namespace ConsoleApp_02_12_2026
{

    internal class Program {
        /*
         * Значимые типы данных:
         * Что хранится? Само значение в выделенной области памяти.
         * Где хранятся данные? Стек. (По идее ещё и куча, если они внутри структуры / класса)
         * byte, sbyte, short, ushort, int, uint, long, ulong, float, double, decimal, bool, char
         * 
         * Ссылочные типы данных:
         * Что хранится? Ссылка на объект в куче.
         * Где хранятся данные? Переменная (ссылка) хранится в стеке, в то время как объект хранится в куче.
         * string, object, int[], string[], class, struct
        */

        static void Main(string[] args) {
            /*      Задание #1      */
            Console.WriteLine( "\t\t Задание 1 \t\t" );

            int[] temps = { -5, 0, 12, 26, 18, -1, 31 };

            foreach (int temperature in temps) {
                if (temperature < 0) Console.WriteLine( "Холодно, наденьте пуховик." );
                else if (temperature <= 15) Console.WriteLine( "Прохладно, нужна куртка." );
                else if (temperature <= 25) Console.WriteLine( "Тепло, хватит кофты." );
                else Console.WriteLine( "Жарко, берите футболку." );
            }

            /*      Задание #2      */
            Console.WriteLine( "\t\t Задание 2 \t\t" );

            for (int i = 1; i <= 30; i++) {
                if (i % 3 == 0 && i % 5 == 0) Console.WriteLine( "FizzBuzz" );
                else if (i % 3 == 0) Console.WriteLine( "Fizz" );
                else if (i % 5 == 0) Console.WriteLine( "Buzz" );
                else Console.WriteLine( i );
            }

            /*      Задание #3      */
            Console.WriteLine( "\t\t Задание 3 \t\t" );

            string secret = "secretpassword";
            
            int tries = 0;
            string guess = "";

            do {
                guess = Console.ReadLine() ?? "";
                tries++;
            } while (tries < 3 && guess != secret);

            if (tries == 3 && guess != secret) Console.WriteLine( "Аккаунт заблокирован" );
            else if (guess == secret) Console.WriteLine( "Добро пожаловать" );

            /*      Задание #4      */
            Console.WriteLine( "\t\t Задание 4 \t\t" );

            int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };

            int maximum = numbers[0];
            int sumOfEven = 0;
            int coolNumbersAmount = 0;

            foreach (int number in numbers) {
                if (number > maximum) maximum = number;
                
                if (number % 2 == 0) sumOfEven += number;

                if (number > 10 && number < 25) coolNumbersAmount++;
            }

            Console.WriteLine( $"Максимальное число: {maximum}." );
            Console.WriteLine( $"Сумма чётных чисел: {sumOfEven}." );
            Console.WriteLine( $"Кол-во крутых чисел: {coolNumbersAmount}." );

            /*      Задание #5      */
            Console.WriteLine( "\t\t Задание 5 \t\t" );

            int balance = 1000;

            while (true) {
                Console.WriteLine( """
                    Управление:
                    1 — показать баланс;
                    2 - пополнить счёт;
                    3 - снять наличные;
                    4 - выход из программы;
                    """ );

                int choice;
                bool canParse = Int32.TryParse( Console.ReadLine(), out choice );

                if (!canParse) { 
                    Console.WriteLine( "Для выбора операции введите число." );
                    continue;
                }

                switch (choice) {
                    case 1:
                        Console.WriteLine( $"Баланс: {balance}" );
                        break;
                    case 2:
                        Console.WriteLine( "Введите сумму пополнения: " );
                        int cashAmount;
                        bool canParseCashAmount = Int32.TryParse( Console.ReadLine(), out cashAmount );

                        if (!canParseCashAmount) {
                            Console.WriteLine( "Сумма должна быть числом!" );
                            break;
                        }

                        if (cashAmount <= 0) {
                            Console.WriteLine( "Сумма должна быть больше нуля!" );
                            break;
                        }

                        balance += cashAmount;

                        break;
                    case 3:
                        Console.WriteLine( "Введите сумму снятия: " );
                        int withdrawalAmount;
                        bool canParseWithdrawalAmount = Int32.TryParse( Console.ReadLine(), out withdrawalAmount );

                        if (!canParseWithdrawalAmount) {
                            Console.WriteLine( "Сумма должна быть числом!" );
                            break;
                        }

                        if (withdrawalAmount <= 0) {
                            Console.WriteLine( "Сумма должна быть больше нуля!" );
                            break;
                        }

                        if (withdrawalAmount > balance) {
                            Console.WriteLine( "Недостаточно средств!" );
                            break;
                        }

                        balance -= withdrawalAmount;

                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine( "Неизвестная операция!" );
                        break;
                }
            }
        }
    }
}
