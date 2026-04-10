// MainForm.cs
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace MaintenanceTracker.WinForms;

public class MainForm : Form
{
    private readonly MaintenanceContext _db = new();
    private readonly ReportService _svc = new();
    private readonly TabControl tabs = new()
    {
        Dock =
    DockStyle.Fill
    };
    private readonly (string Title, Control Content,
    FlowLayoutPanel Bar)[] _pages;
    private readonly DataGridView gridTech = MakeGrid();
    private readonly DataGridView gridStatusOverall = MakeGrid();
    private readonly DataGridView gridStatusPerTech = MakeGrid();
    private readonly DataGridView gridWeekly = MakeGrid();
    private readonly DataGridView gridTop = MakeGrid();
    private readonly DataGridView gridBonus = MakeGrid();
    public MainForm()
    {
        Text = "Maintenance Work Order Tracker s keys
    // Reuse CsvExporter by projecting to a typed
anonymous at runtime(simple approach):
// For simplicity, write a manual CSV here:
var lines = new List<string>();
        var headers = cols.Select(c => c.HeaderText).ToList();
        lines.Add(string.Join(",", headers.Select(Escape)));
        foreach (var r in rows)
            lines.Add(string.Join(",", headers.Select(h =>
            Escape(r.TryGetValue(h, out var v) ? v?.ToString() ?? "" :
            ""))));
        File.WriteAllLines(sfd.FileName, lines);
        MessageBox.Show("Exported: " + sfd.FileName);
    }
    static string Escape(string s)
    {
        if (s.Contains(',') || s.Contains('"') ||
        s.Contains('\n'))
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }
}
}
SeedData.EnsureCreatedAndSeedAsync(_db)
    .Wait();z