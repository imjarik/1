using System;
using System.Drawing;
using System.Windows.Forms;

namespace Exam;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new NamesForm());
    }
}

internal sealed class NamesForm : Form
{
    private readonly ListBox namesList = new();
    private readonly TextBox nameBox = new();

    public NamesForm()
    {
        Text = "Білет № 30 — Список імен";
        ClientSize = new Size(380, 260);
        StartPosition = FormStartPosition.CenterScreen;

        var names = new[] { "Олена", "Ігор", "Марія" };
        namesList.SetBounds(20, 20, 340, 150);
        namesList.Items.AddRange(names);

        var label = new Label
        {
            Text = "Введіть ім’я",
            Location = new Point(20, 180),
            AutoSize = true
        };

        nameBox.SetBounds(20, 205, 225, 30);

        var addButton = new Button
        {
            Text = "Додати",
            Location = new Point(255, 203),
            Size = new Size(105, 30)
        };

        addButton.Click += AddButton_Click;
        Controls.AddRange(new Control[] { namesList, label, nameBox, addButton });

        ActiveControl = nameBox;
        AcceptButton = addButton;
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        string name = nameBox.Text.Trim();

        if (name.Length == 0)
        {
            ShowInputError("Введіть ім’я.");
            return;
        }

        foreach (string existingName in namesList.Items)
        {
            if (string.Equals(existingName, name, StringComparison.OrdinalIgnoreCase))
            {
                ShowInputError("Таке ім’я вже є у списку.");
                return;
            }
        }

        namesList.SelectedIndex = namesList.Items.Add(name);
        nameBox.Clear();
        nameBox.Focus();
    }

    private void ShowInputError(string message)
    {
        MessageBox.Show(this, message, "Перевірка введення",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);

        nameBox.Focus();
        nameBox.SelectAll();
    }
}