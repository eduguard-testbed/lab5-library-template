namespace Library;

public static class Program
{
    public static void Main()
    {
        // TODO: створити сховище й сервіс, завантажити дані.
        while (true)
        {
            Console.WriteLine("1. Книги");
            Console.WriteLine("2. Читачі");
            Console.WriteLine("3. Видача й повернення");
            Console.WriteLine("4. Пошук");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("0. Вихід");
            Console.Write("> ");
            var choice = Console.ReadLine();
            if (choice == "0")
            {
                break;
            }

            // TODO: обробити вибір.
        }
    }
}
