using BusinessLogic;
using Model;

namespace WinFormsView
{
    /// <summary>Окно управления справочником фракций.</summary>
    public partial class FactionsForm : Form
    {
        private readonly IFactionLogic _logic = null!;
        private int _selectedId;

        public FactionsForm()
        {
            InitializeComponent();
        }

        public FactionsForm(IFactionLogic logic) : this()
        {
            _logic = logic;
            RefreshList();
        }

        private void RefreshList()
        {
            grid.DataSource = _logic.ReadAll();
            if (grid.Rows.Count > 0)
            {
                grid.Rows[0].Selected = true;
                Faction selected = (Faction)grid.Rows[0].DataBoundItem;
                DisplayFaction(_logic.ReadById(selected.Id));
            }
            else
            {
                ClearEditor();
            }

            status.Text = "Фракций: " + grid.Rows.Count;
        }

        private void DisplayFaction(Faction? faction)
        {
            if (faction == null)
                return;

            _selectedId = faction.Id;
            nameBox.Text = faction.Name;
            descriptionBox.Text = faction.Description;
        }

        private Faction GetFaction()
        {
            return new Faction
            {
                Id = _selectedId,
                Name = nameBox.Text,
                Description = descriptionBox.Text
            };
        }

        private void ClearEditor()
        {
            grid.ClearSelection();
            _selectedId = 0;
            nameBox.Clear();
            descriptionBox.Clear();
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e)
        {
            if (grid.SelectedRows.Count > 0 && grid.CurrentRow?.DataBoundItem is Faction faction)
            {
                DisplayFaction(_logic.ReadById(faction.Id));
            }
        }

        private void New_Click(object? sender, EventArgs e)
        {
            ClearEditor();
            nameBox.Focus();
        }

        private void Add_Click(object? sender, EventArgs e)
        {
            try
            {
                _logic.Add(GetFaction());
                RefreshList();
                status.Text = "Фракция добавлена";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void Update_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedId == 0)
                    throw new InvalidOperationException("Выберите фракцию.");

                _logic.Update(GetFaction());
                RefreshList();
                status.Text = "Фракция изменена";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void Delete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedId == 0)
                    throw new InvalidOperationException("Выберите фракцию.");

                _logic.Delete(_selectedId);
                RefreshList();
                status.Text = "Фракция удалена";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void Close_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
