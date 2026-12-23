using System.Drawing;

namespace WinFormsView
{
    public partial class FactionsForm
    {
        private DataGridView grid = null!;
        private TextBox nameBox = null!;
        private TextBox descriptionBox = null!;
        private Label status = null!;

        private void InitializeComponent()
        {
            Color accent = Color.FromArgb(220, 245, 50);
            Color panel = Color.FromArgb(32, 34, 39);

            Text = "Zenless Zone Zero | Фракции";
            ClientSize = new Size(920, 540);
            MinimumSize = new Size(936, 579);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 19, 22);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label title = new Label
            {
                Text = "ZZZ  //  FACTION ARCHIVE",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = accent,
                AutoSize = true,
                Location = new Point(20, 12)
            };
            Controls.Add(title);

            TableLayoutPanel body = new TableLayoutPanel
            {
                Location = new Point(20, 66),
                Size = new Size(880, 400),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 2,
                RowCount = 1
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(body);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = panel,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 58, 64);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.BackColor = panel;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.RowTemplate.Height = 36;
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", FillWeight = 15 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Фракция", DataPropertyName = "Name", FillWeight = 40 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Описание", DataPropertyName = "Description", FillWeight = 45 });
            grid.SelectionChanged += Grid_SelectionChanged;
            body.Controls.Add(grid, 0, 0);

            FlowLayoutPanel editor = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = panel,
                Padding = new Padding(12),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };
            body.Controls.Add(editor, 1, 0);
            editor.Controls.Add(new Label { Text = "//  ФРАКЦИЯ", AutoSize = true, ForeColor = accent, Font = new Font("Segoe UI", 16, FontStyle.Bold) });
            editor.Controls.Add(new Label { Text = "Название", AutoSize = true });
            nameBox = new TextBox { Width = 305, BackColor = Color.FromArgb(47, 49, 55), ForeColor = Color.White };
            editor.Controls.Add(nameBox);
            editor.Controls.Add(new Label { Text = "Описание", AutoSize = true });
            descriptionBox = new TextBox { Width = 305, Height = 115, Multiline = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.FromArgb(47, 49, 55), ForeColor = Color.White };
            editor.Controls.Add(descriptionBox);

            FlowLayoutPanel actions = new FlowLayoutPanel { Width = 315, Height = 90, WrapContents = true };
            editor.Controls.Add(actions);
            Button newButton = new Button { Text = "Новая", Size = new Size(145, 35), BackColor = accent, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
            newButton.Click += New_Click;
            actions.Controls.Add(newButton);

            Button addButton = new Button { Text = "Добавить", Size = new Size(145, 35), BackColor = accent, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
            addButton.Click += Add_Click;
            actions.Controls.Add(addButton);

            Button updateButton = new Button { Text = "Изменить", Size = new Size(145, 35), BackColor = accent, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
            updateButton.Click += Update_Click;
            actions.Controls.Add(updateButton);

            Button deleteButton = new Button { Text = "Удалить", Size = new Size(145, 35), BackColor = accent, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
            deleteButton.Click += Delete_Click;
            actions.Controls.Add(deleteButton);

            status = new Label { ForeColor = accent, Location = new Point(20, 492), AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Bottom };
            Controls.Add(status);

            Button closeButton = new Button { Text = "Назад", Size = new Size(140, 38), Location = new Point(760, 482), BackColor = accent, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Right | AnchorStyles.Bottom };
            closeButton.Click += Close_Click;
            Controls.Add(closeButton);
        }
    }
}
