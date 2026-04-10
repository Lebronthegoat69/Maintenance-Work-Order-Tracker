using Microsoft.EntityFrameworkCore;

namespace MaintenanceTracker.WinForms;

public class ReportService
{
    private readonly MaintenanceContext _db = new();

    public object GetTechnicianSummary()
    {
        return _db.WorkOrders
            .Include(w => w.Technician)
            .GroupBy(w => w.Technician!.Name)
            .Select(g => new
            {
                Technician = g.Key,
                TotalOrders = g.Count(),
                AvgHours = g.Average(w => w.HoursWorked)
            })
            .ToList();
    }

    public object GetAverageCompletionTime()
    {
        return _db.WorkOrders
            .Include(w => w.Technician)
            .Where(w => w.Status == "Closed" && w.CompletionDate != null)
            .GroupBy(w => w.Technician!.Name)
            .Select(g => new
            {
                Technician = g.Key,
                AvgDays = g.Average(w =>
                    (w.CompletionDate!.Value - w.RequestDate).TotalDays)
            })
            .ToList();
    }

    public object GetStatusSummary()
    {
        return _db.WorkOrders
            .GroupBy(w => w.Status)
            .Select(g => new
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToList();
    }

    public object GetWeeklyHours()
    {
        return _db.WorkOrders
            .Where(w => w.CompletionDate != null)
            .GroupBy(w => w.CompletionDate!.Value.Date.AddDays(
                -(int)w.CompletionDate.Value.DayOfWeek))
            .Select(g => new
            {
                WeekStart = g.Key,
                TotalHours = g.Sum(w => w.HoursWorked)
            })
            .ToList();
    }

    public object GetTopPerformer()
    {
        return _db.WorkOrders
            .Include(w => w.Technician)
            .Where(w => w.Status == "Closed" && w.CompletionDate != null)
            .GroupBy(w => w.Technician!.Name)
            .Select(g => new
            {
                Technician = g.Key,
                AvgDays = g.Average(w =>
                    (w.CompletionDate!.Value - w.RequestDate).TotalDays)
            })
            .OrderBy(x => x.AvgDays)
            .Take(1)
            .ToList();
    }
}