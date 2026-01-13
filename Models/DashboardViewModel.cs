namespace FormAdminDashboard.Models;

public class DashboardViewModel
{
    public DashboardStats Stats { get; set; } = new DashboardStats();
    public List<FormItem> RecentForms { get; set; } = new List<FormItem>();
}
