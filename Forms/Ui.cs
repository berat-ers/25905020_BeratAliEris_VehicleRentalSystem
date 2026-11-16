namespace VehicleRentalSystem.Forms;

/// <summary>Kod ile arayüz oluşturmayı kısaltan yardımcı sınıf.</summary>
internal static class Ui
{
    public static Label Lbl(Control parent, string text, int x, int y)
    {
        var l = new Label { Text = text, Left = x, Top = y + 3, AutoSize = true };
        parent.Controls.Add(l);
        return l;
    }

    public static T Add<T>(Control parent, T c, int x, int y, int w) where T : Control
    {
        c.Left = x; c.Top = y; c.Width = w;
        parent.Controls.Add(c);
        return c;
    }

    public static Button Btn(Control parent, string text, int x, int y, EventHandler onClick, int w = 110)
    {
        var b = new Button { Text = text, Left = x, Top = y, Width = w, Height = 32 };
        b.Click += onClick;
        parent.Controls.Add(b);
        return b;
    }

    public static DataGridView Grid(Control parent, int x, int y, int w, int h)
    {
        var g = new DataGridView
        {
            Left = x, Top = y, Width = w, Height = h,
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false, BackgroundColor = Color.White,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };
        parent.Controls.Add(g);
        return g;
    }

    public static void Title(Control parent, string text)
    {
        parent.Controls.Add(new Label
        {
            Text = text, Left = 20, Top = 12, AutoSize = true,
            Font = new Font("Segoe UI", 16, FontStyle.Bold)
        });
    }

    public static void Info(string msg) =>
        MessageBox.Show(msg, "Alers", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Error(string msg) =>
        MessageBox.Show(msg, "Alers - Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Confirm(string msg) =>
        MessageBox.Show(msg, "Alers", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
