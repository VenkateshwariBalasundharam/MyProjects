namespace AngularApp2.Server.Models;

public class ProcessResult
{
    public string FileName { get; set; } = "";
    public string Status { get; set; } = ""; // Success / Error
    public int InsertedCount { get; set; }
    public string MovedTo { get; set; } = "";
    public List<string> Errors { get; set; } = new();
}