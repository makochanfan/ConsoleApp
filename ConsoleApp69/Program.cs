namespace ConsoleApp69
{
    class Program
    {
        static void Main(string[] args)
          {
            ATM atm = new ATM(); //1
            atm.RunDemo();

            Store store = new Store(); //2
            store.RunDemo();

            UserService userService = new UserService(); //3
            userService.RunDemo();

            Game game = new Game(); //4
            game.RunDemo();

            Library library = new Library(); //5
            library.RunDemo();

            Console.ReadKey();
        }
    }

}
