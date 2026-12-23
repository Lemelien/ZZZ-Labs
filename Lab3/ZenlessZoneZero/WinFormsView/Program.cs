using BusinessLogic;
using Ninject;

namespace WinFormsView
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();
            IFactionLogic factionLogic = kernel.Get<IFactionLogic>();
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm(logic, factionLogic));
            kernel.Dispose();
        }
    }
}
