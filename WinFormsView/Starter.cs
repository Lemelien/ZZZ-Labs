namespace WinFormsView
{
    /// <summary>Запускает графическое представление из Presenter.</summary>
    public static class Starter
    {
        /// <summary>Настраивает Windows Forms перед запуском.</summary>
        public static void Initialize()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        /// <summary>Запускает цикл обработки событий формы.</summary>
        public static void StartForm(Form form)
        {
            Application.Run(form);
        }
    }
}
