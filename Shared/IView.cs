namespace Shared
{
    /// <summary>Общий интерфейс представлений в архитектуре MVP.</summary>
    public interface IView
    {
        /// <summary>Запрос списка всех агентов.</summary>
        event EventHandler? ListRequested;
        /// <summary>Запрос данных выбранного агента.</summary>
        event EventHandler<AgentEventArgs>? ReadRequested;
        /// <summary>Запрос добавления нового агента.</summary>
        event EventHandler<AgentEventArgs>? AddRequested;
        /// <summary>Запрос изменения агента.</summary>
        event EventHandler<AgentEventArgs>? UpdateRequested;
        /// <summary>Запрос удаления агента.</summary>
        event EventHandler<AgentEventArgs>? DeleteRequested;
        /// <summary>Запрос фильтрации агентов по фракции.</summary>
        event EventHandler<AgentEventArgs>? FilterRequested;
        /// <summary>Запрос группировки агентов по атрибутам.</summary>
        event EventHandler? GroupRequested;

        /// <summary>Отображает переданный список агентов.</summary>
        void DisplayList(List<AgentDto> agents);
        /// <summary>Отображает данные одного агента.</summary>
        void DisplayAgent(AgentDto? agent);
        /// <summary>Отображает сообщение о результате операции.</summary>
        void DisplayMessage(string text);
        /// <summary>Отображает сообщение об ошибке.</summary>
        void DisplayError(string text);
        /// <summary>Отображает результаты группировки по атрибутам.</summary>
        void DisplayGroups(Dictionary<string, int> groups);
    }
}
