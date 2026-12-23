using Shared;
using System.Drawing;
namespace WinFormsView;
/// <summary>Графическое представление приложения, реализующее IView.</summary>
public partial class MainForm : Form, IView
{
    /// <summary>Запрос списка всех агентов.</summary>
    public event EventHandler? ListRequested;
    /// <summary>Запрос данных выбранного агента.</summary>
    public event EventHandler<AgentEventArgs>? ReadRequested;
    /// <summary>Запрос добавления нового агента.</summary>
    public event EventHandler<AgentEventArgs>? AddRequested;
    /// <summary>Запрос изменения агента.</summary>
    public event EventHandler<AgentEventArgs>? UpdateRequested;
    /// <summary>Запрос удаления агента.</summary>
    public event EventHandler<AgentEventArgs>? DeleteRequested;
    /// <summary>Запрос фильтрации агентов по фракции.</summary>
    public event EventHandler<AgentEventArgs>? FilterRequested;
    /// <summary>Запрос группировки агентов по атрибутам.</summary>
    public event EventHandler? GroupRequested;
    private int selectedId;
    /// <summary>Инициализирует форму и загружает список изображений.</summary>
    public MainForm()
    {
        InitializeComponent();
        LoadPictures();
    }
    /// <summary>Отображает переданный список агентов.</summary>
    public void DisplayList(List<AgentDto> items)
    {
        grid.DataSource = items;
        if (items.Count > 0) { grid.Rows[0].Selected = true; ReadRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = items[0].Id })); } else ClearEditor();
        status.Text = $"Агентов: {items.Count}";
    }
    /// <summary>Отображает данные одного агента.</summary>
    public void DisplayAgent(AgentDto? a)
    {
        if (a == null) { ClearEditor(); return; }
        selectedId = a.Id; name.Text = a.Name; faction.Text = a.Faction; attribute.Text = a.Attribute;
        specialty.Text = a.Specialty; rank.Text = a.Rank; image.Text = a.ImageFile; ShowPicture(a.ImageFile);
    }
    /// <summary>Отображает сообщение о результате операции.</summary>
    public void DisplayMessage(string text) => status.Text = text;
    /// <summary>Отображает сообщение об ошибке.</summary>
    public void DisplayError(string text) => MessageBox.Show(text, "Ошибка");
    /// <summary>Отображает результаты группировки по атрибутам.</summary>
    public void DisplayGroups(Dictionary<string, int> groups) => ShowGroups(groups);
    /// <summary>Открывает окно статистики.</summary>
    private void ShowGroups(Dictionary<string, int> groups)
    {
        using var form = new GroupsForm(groups);
        form.ShowDialog(this);
    }
    /// <summary>Показывает изображение по имени файла или пути.</summary>
    private void ShowPicture(string file)
    {
        picture.Image?.Dispose(); picture.Image = null;
        if (string.IsNullOrWhiteSpace(file)) return;
        var path = Path.IsPathRooted(file) ? file : Path.Combine(AppContext.BaseDirectory, "Assets", file);
        if (File.Exists(path)) { try { using var source = Image.FromFile(path); picture.Image = new Bitmap(source); } catch (ArgumentException) { } }
    }
    /// <summary>Создаёт DTO из заполненных полей формы.</summary>
    private AgentDto GetAgent() => new() { Id = selectedId, Name = name.Text.Trim(), Faction = faction.Text.Trim(), Attribute = attribute.Text.Trim(), Specialty = specialty.Text.Trim(), Rank = rank.Text, ImageFile = image.Text.Trim() };
    /// <summary>Очищает поля редактора.</summary>
    private void ClearEditor()
    {
        selectedId = 0; grid.ClearSelection(); name.Clear(); faction.Clear(); attribute.Clear(); specialty.Clear(); rank.SelectedIndex = 0; image.Text = ""; ShowPicture("");
    }
    /// <summary>Проверяет, выбран ли агент.</summary>
    private void RequireSelection() { if (selectedId == 0) throw new InvalidOperationException("Выберите агента."); }


    /// <summary>Вызывает событие FilterRequested.</summary>
    private void Filter_Click(object? sender, EventArgs e)
    {
        try
        {
            FilterRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Faction = filter.Text }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    /// <summary>Вызывает событие ListRequested.</summary>
    private void All_Click(object? sender, EventArgs e)
    {
        filter.Clear();
        try
        {
            ListRequested?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    /// <summary>Вызывает событие GroupRequested.</summary>
    private void Groups_Click(object? sender, EventArgs e)
    {
        try
        {
            GroupRequested?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    /// <summary>Запрашивает данные выбранной строки.</summary>
    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is AgentDto agent && grid.SelectedRows.Count > 0)
        {
            try
            {
                ReadRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = agent.Id }));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }

    /// <summary>Обновляет отображаемое изображение.</summary>
    private void Image_TextChanged(object? sender, EventArgs e)
    {
        ShowPicture(image.Text);
    }

    /// <summary>Открывает диалог выбора изображения.</summary>
    private void ChooseImage_Click(object? sender, EventArgs e)
    {
        using (OpenFileDialog dialog = new OpenFileDialog())
        {
            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
                image.Text = dialog.FileName;
        }
    }

    /// <summary>Очищает форму для ввода нового агента.</summary>
    private void New_Click(object? sender, EventArgs e)
    {
        ClearEditor();
    }

    /// <summary>Вызывает событие AddRequested.</summary>
    private void Add_Click(object? sender, EventArgs e)
    {
        try
        {
            AddRequested?.Invoke(this, new AgentEventArgs(GetAgent()));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    /// <summary>Вызывает событие UpdateRequested.</summary>
    private void Update_Click(object? sender, EventArgs e)
    {
        try
        {
            RequireSelection();
            UpdateRequested?.Invoke(this, new AgentEventArgs(GetAgent()));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    /// <summary>Вызывает событие DeleteRequested.</summary>
    private void Delete_Click(object? sender, EventArgs e)
    {
        try
        {
            RequireSelection();
            DeleteRequested?.Invoke(this, new AgentEventArgs(new AgentDto { Id = selectedId }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }


    /// <summary>Запрашивает список агентов при открытии формы.</summary>
    private void MainForm_Shown(object? sender, EventArgs e)
    {
        ListRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Заполняет список доступных изображений.</summary>
    private void LoadPictures()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Assets");
        if (Directory.Exists(folder))
        {
            foreach (string file in Directory.GetFiles(folder, "*.png"))
                image.Items.Add(Path.GetFileName(file));
        }
    }
}
