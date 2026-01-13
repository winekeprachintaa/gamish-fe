namespace FormAdminDashboard.Models;

public class ResponseItem
{
    public int Id { get; set; }
    public string FormTitle { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime Date { get; set; }
}
