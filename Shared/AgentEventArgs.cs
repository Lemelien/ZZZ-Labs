namespace Shared
{
    /// <summary>Аргументы события, передающие DTO агента.</summary>
    public class AgentEventArgs : EventArgs
    {
        /// <summary>Данные агента, связанные с событием.</summary>
        public AgentDto Agent { get; }

        /// <summary>Сохраняет переданный DTO в аргументах события.</summary>
        public AgentEventArgs(AgentDto agent)
        {
            Agent = agent;
        }
    }
}
