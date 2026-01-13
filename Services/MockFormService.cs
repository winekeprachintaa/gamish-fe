using FormAdminDashboard.Models;

namespace FormAdminDashboard.Services;

public class MockFormService : IFormService
{
    private readonly List<FormItem> _forms;
    private readonly List<ResponseItem> _responses;

    public MockFormService()
    {
        _forms = new List<FormItem>
        {
            new FormItem
            {
                Id = 1,
                Title = "Event Registration",
                ResponseCount = 105,
                Status = "Active",
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new FormItem
            {
                Id = 2,
                Title = "Customer Feedback Survey",
                ResponseCount = 72,
                Status = "Active",
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new FormItem
            {
                Id = 3,
                Title = "Internal Training Quiz",
                ResponseCount = 23,
                Status = "Closed",
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            }
        };

        _responses = new List<ResponseItem>
        {
            new ResponseItem
            {
                Id = 1,
                FormTitle = "Event Registration",
                Name = "Lala",
                Email = "Lala@pertamina.com",
                Date = new DateTime(2025, 1, 1, 1, 0, 0)
            },
            new ResponseItem
            {
                Id = 2,
                FormTitle = "Customer Feedback Survey",
                Name = "Budi",
                Email = "budi@email.com",
                Date = DateTime.UtcNow.AddDays(-1)
            }
        };

    }

    public DashboardViewModel GetDashboard()
    {
        var stats = new DashboardStats
        {
            Forms = _forms.Count,
            Responses = _forms.Sum(x => x.ResponseCount),
            Active = _forms.Count(x => x.Status == "Active"),
            Closed = _forms.Count(x => x.Status == "Closed"),
        };

        var recent = _forms
            .OrderByDescending(x => x.CreatedAt)
            .Take(5)
            .ToList();

        return new DashboardViewModel
        {
            Stats = stats,
            RecentForms = recent
        };
    }

    public List<FormItem> SearchRecent(string keyword)
    {
        keyword = (keyword ?? "").Trim().ToLowerInvariant();

        var query = _forms.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(x => x.Title.ToLower().Contains(keyword));
        }

        return query
            .OrderByDescending(x => x.CreatedAt)
            .Take(10)
            .ToList();
    }

    public List<ResponseItem> GetRecentResponses()
    {
        return _responses
            .OrderByDescending(x => x.Date)
            .Take(20)
            .ToList();
    }

    public List<FormItem> GetForms(string? status = null)
    {
        var query = _forms.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderByDescending(x => x.ResponseCount) 
            .ToList();
    }

}
