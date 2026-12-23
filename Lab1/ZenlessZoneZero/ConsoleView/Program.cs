using BusinessLogic;

namespace ConsoleView
{
    class Program
    {
        static void Main()
        {
            ILogic logic = new Logic();
            ConsoleMenu view = new ConsoleMenu(logic);
            view.Run();
        }
    }
}
