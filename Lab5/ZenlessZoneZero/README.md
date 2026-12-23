# Работа №5 — MVVM, ViewModelFirst
Windows, Visual Studio 2022 (17.8 или новее), SDK .NET 8, компонент «Разработка классических приложений .NET». Откройте ZenlessZoneZero.sln, восстановите пакеты NuGet.
START: AppWork (F5). Для прежнего MVP можно запустить Presenter, а для консоли dotnet run --project Presenter -- --console.
Model, DataAccessLayer, BusinessLogic и Shared полностью совпадают с работой 4. В AppWork/StartProgram.cs создаются Ninject, модель, Application, ViewManager.
В AppWork/App.xaml только пустой Resources, App.xaml.cs пустой класс.
ViewModels: ViewModel (INotifyPropertyChanged), AgentViewModel, StatisticsViewModel, RelayCommand и ViewModelManager.
WpfView: View (Window), ViewManager (Register<TViewModel,TView>(), ShowView, CloseView), MainWindow, StatisticsWindow. ViewModelManager создаёт и инициализирует VM через callback, ViewManager получает ViewModelReady и показывает зарегистрированное окно. Рефлексия не используется.
Func<bool> в RelayCommand и Func<View> в регистрации окон — как в проверенном примере. Других Func в проекте нет.
Выбор файла портрета и подтверждение удаления — только работа с диалогами в MainWindow.xaml.cs. Логика добавления, изменения, удаления, фильтрации — в именованных методах VM. Группировка отображается в главном окне и отдельном окне.
Для Dapper в BusinessLogic/SimpleConfigModule.cs — _isEntityFramework = false, пересобрать.

База: %LOCALAPPDATA%/ZZZAgentArchive/agents.db. При первом запуске создаются шесть агентов. EF Core и Dapper работают с одним файлом SQLite.

Оформление главной формы, цвета и все изображения сохранены из прежнего ZZZ.
