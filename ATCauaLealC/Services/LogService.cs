namespace ATCauaLealC.Services;

public class LogService
{
    public List<string> Logs { get; set; } = new();

    public void LogToConsole(string mensagem)
    {
        Console.WriteLine(mensagem);
    }

    public void LogToFile(string mensagem)
    {
        string logMensagem = $"[File] {DateTime.Now} - {mensagem}{Environment.NewLine}";

        File.AppendAllText("logs.txt", logMensagem);
    }

    public void LogToMemory(string mensagem)
    {
        Logs.Add($"[Memory] {DateTime.Now} - {mensagem}");
    }

    public void RegistrarLog(string mensagem)
    {
        Action<string> log = LogToConsole;
        log += LogToFile;
        log += LogToMemory;

        log(mensagem);
    }
}
