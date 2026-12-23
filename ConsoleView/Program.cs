using BusinessLogic;
using Ninject;

namespace ConsoleView
{
    class Program
    {
        static void Main()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();
            IFactionLogic factionLogic = kernel.Get<IFactionLogic>();
            ConsoleMenu view = new ConsoleMenu(logic, factionLogic);
            view.Run();
            kernel.Dispose();
        }
    }
}
