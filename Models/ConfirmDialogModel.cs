namespace StudyApp.Models
{
    public enum DialogType
    {
        danger,
        info,
        success,
        warning
    }
    public class ConfirmDialogModelі
    {
        public string DialogId { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        // danger, warning, info, success
        public DialogType Mode { get; set; } = DialogType.info;
    }
}
