namespace PbxManager.Infrastructure.FreeSwitch;

public sealed class FreeSwitchOptions
{
    public bool Enabled { get; set; } = true;
    public string Host { get; set; } = "freeswitch";
    public int EventSocketPort { get; set; } = 8021;
    public string Password { get; set; } = "ClueCon";
    public int ReconnectSeconds { get; set; } = 5;
    public string RecordingsRoot { get; set; } = "/recordings";
}
