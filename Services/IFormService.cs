using FormAdminDashboard.Models;

namespace FormAdminDashboard.Services;

public interface IFormService
{
    DashboardViewModel GetDashboard();
    List<FormItem> SearchRecent(string keyword);
    List<ResponseItem> GetRecentResponses();
    List<FormItem> GetForms(string? status = null);
}
