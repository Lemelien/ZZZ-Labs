using BusinessLogic;
using Model;
using System.Drawing;
namespace WinFormsView;
public partial class MainForm : Form
{
    private readonly ILogic logic = null!;
    private readonly IFactionLogic factionLogic = null!;
    private int selectedId;
    public MainForm()
    {
        InitializeComponent();
        LoadPictures();
    }

    public MainForm(ILogic logic, IFactionLogic factionLogic) : this()
    {
        this.logic = logic;
        this.factionLogic = factionLogic;
        RefreshList();
    }
    private void RefreshList(List<Agent>? items = null)
    {
        grid.DataSource = items ?? logic.ReadAll();
        if (grid.Rows.Count > 0) { grid.Rows[0].Selected = true; ShowAgent(logic.ReadById(((Agent)grid.Rows[0].DataBoundItem).Id)); } else ClearEditor();
        status.Text = $"Агентов: {grid.Rows.Count}";
    }
    private void ShowAgent(Agent? a)
    {
        if (a == null) return;
        selectedId = a.Id; name.Text = a.Name; faction.Text = a.Faction; attribute.Text = a.Attribute;
        specialty.Text = a.Specialty; rank.Text = a.Rank; image.Text = a.ImageFile; ShowPicture(a.ImageFile);
    }
    private void ShowGroups(Dictionary<string, int> groups)
    {
        using var form = new GroupsForm(groups);
        form.ShowDialog(this);
    }
    private void ShowPicture(string file)
    {
        picture.Image?.Dispose(); picture.Image = null;
        if (string.IsNullOrWhiteSpace(file)) return;
        var path = Path.IsPathRooted(file) ? file : Path.Combine(AppContext.BaseDirectory, "Assets", file);
        if (File.Exists(path)) { try { using var source = Image.FromFile(path); picture.Image = new Bitmap(source); } catch (ArgumentException) { } }
    }
    private Agent GetAgent() => new() { Id = selectedId, Name = name.Text.Trim(), Faction = faction.Text.Trim(), Attribute = attribute.Text.Trim(), Specialty = specialty.Text.Trim(), Rank = rank.Text, ImageFile = image.Text.Trim() };
    private void ClearEditor()
    {
        selectedId = 0; grid.ClearSelection(); name.Clear(); faction.Clear(); attribute.Clear(); specialty.Clear(); rank.SelectedIndex = 0; image.Text = ""; ShowPicture("");
    }
    private void RequireSelection() { if (selectedId == 0) throw new InvalidOperationException("Выберите агента."); }


    private void Filter_Click(object? sender, EventArgs e)
    {
        try
        {
            RefreshList(logic.FilterByFaction(filter.Text));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void All_Click(object? sender, EventArgs e)
    {
        filter.Clear();
        try
        {
            RefreshList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void Groups_Click(object? sender, EventArgs e)
    {
        try
        {
            ShowGroups(logic.GroupByAttribute());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.DataBoundItem is Agent agent && grid.SelectedRows.Count > 0)
        {
            try
            {
                ShowAgent(logic.ReadById(agent.Id));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }

    private void Image_TextChanged(object? sender, EventArgs e)
    {
        ShowPicture(image.Text);
    }

    private void ChooseImage_Click(object? sender, EventArgs e)
    {
        using (OpenFileDialog dialog = new OpenFileDialog())
        {
            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
                image.Text = dialog.FileName;
        }
    }

    private void New_Click(object? sender, EventArgs e)
    {
        ClearEditor();
    }

    private void Add_Click(object? sender, EventArgs e)
    {
        try
        {
            logic.Add(GetAgent());
            RefreshList();
            status.Text = "Агент добавлен";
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
            RequireSelection();
            logic.Update(GetAgent());
            RefreshList();
            status.Text = "Агент изменён";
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
            RequireSelection();
            logic.Delete(selectedId);
            RefreshList();
            status.Text = "Агент удалён";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }

    private void LoadPictures()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Assets");
        if (Directory.Exists(folder))
        {
            foreach (string file in Directory.GetFiles(folder, "*.png"))
                image.Items.Add(Path.GetFileName(file));
        }
    }

    private void Factions_Click(object? sender, EventArgs e)
    {
        using (FactionsForm form = new FactionsForm(factionLogic))
        {
            form.ShowDialog(this);
        }
    }
}
