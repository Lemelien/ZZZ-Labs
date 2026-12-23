using BusinessLogic;
using Shared;

namespace Presenter
{
    /// <summary>Связывает представление и бизнес-логику через их интерфейсы.</summary>
    public class AgentPresenter
    {
        private readonly IView _view;
        private readonly ILogic _model;

        /// <summary>Получает View и Model и подписывается на их события.</summary>
        public AgentPresenter(IView view, ILogic model)
        {
            _view = view;
            _model = model;

            _view.AddRequested += OnAddRequested;
            _model.AgentAdded += OnAgentAdded;

            _view.DeleteRequested += OnDeleteRequested;
            _model.AgentRemoved += OnAgentRemoved;

            _view.UpdateRequested += OnUpdateRequested;
            _model.AgentUpdated += OnAgentUpdated;

            _view.ListRequested += OnListRequested;
            _view.ReadRequested += OnReadRequested;
            _view.FilterRequested += OnFilterRequested;
            _view.GroupRequested += OnGroupRequested;
        }

        /// <summary>Передаёт запрос добавления агента в бизнес-логику.</summary>
        private void OnAddRequested(object? sender, AgentEventArgs e)
        {
            _model.Add(e.Agent);
        }

        /// <summary>Обновляет представление после добавления агента.</summary>
        private void OnAgentAdded(object? sender, AgentEventArgs e)
        {
            RefreshAll();
            _view.DisplayMessage("Агент добавлен.");
        }

        /// <summary>Передаёт запрос удаления агента и обрабатывает отсутствие записи.</summary>
        private void OnDeleteRequested(object? sender, AgentEventArgs e)
        {
            if (!_model.Delete(e.Agent.Id))
                _view.DisplayError("Агент не найден.");
        }

        /// <summary>Обновляет представление после удаления агента.</summary>
        private void OnAgentRemoved(object? sender, AgentEventArgs e)
        {
            RefreshAll();
            _view.DisplayMessage("Агент удалён.");
        }

        /// <summary>Передаёт запрос изменения агента в бизнес-логику.</summary>
        private void OnUpdateRequested(object? sender, AgentEventArgs e)
        {
            _model.Update(e.Agent);
        }

        /// <summary>Обновляет представление после изменения агента.</summary>
        private void OnAgentUpdated(object? sender, AgentEventArgs e)
        {
            RefreshAll();
            _view.DisplayMessage("Агент изменён.");
        }

        /// <summary>Обрабатывает запрос списка агентов.</summary>
        private void OnListRequested(object? sender, EventArgs e)
        {
            RefreshAll();
        }

        /// <summary>Получает данные агента и передаёт их представлению.</summary>
        private void OnReadRequested(object? sender, AgentEventArgs e)
        {
            _view.DisplayAgent(_model.ReadById(e.Agent.Id));
        }

        /// <summary>Передаёт результаты фильтрации представлению.</summary>
        private void OnFilterRequested(object? sender, AgentEventArgs e)
        {
            _view.DisplayList(_model.FilterByFaction(e.Agent.Faction));
        }

        /// <summary>Передаёт результаты группировки представлению.</summary>
        private void OnGroupRequested(object? sender, EventArgs e)
        {
            _view.DisplayGroups(_model.GroupByAttribute());
        }

        /// <summary>Загружает актуальный список и передаёт его представлению.</summary>
        private void RefreshAll()
        {
            _view.DisplayList(_model.ReadAll());
        }
    }
}
