namespace FormAdminDashboard.Models;

public class FormItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ResponseCount { get; set; }
    public string Status { get; set; } = "Active"; // Active / Closed
    public DateTime CreatedAt { get; set; }
}
