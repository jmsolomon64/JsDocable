using System.Diagnostics;

namespace JsDocable.IO;

public static class Output
{
    public static void PrintEvent(string name, string content)
    {
        PrintHeader(name);
        Console.WriteLine(content);
    }

    public static Stopwatch Start()
    {
        string method = GetInvokingMethod();
        PrintEvent(method, Constants.StartMsg);
        return Stopwatch.StartNew();
    }

    public static void End(Stopwatch sw)
    {
        sw.Stop();
        string method = GetInvokingMethod();
        PrintEvent(method, string.Format(Constants.EndMsg, sw.ElapsedMilliseconds));
    }

    public static void PrintHelp()
    {
        Console.WriteLine(Constants.DescMsg);
        Console.WriteLine(Constants.UseMsg);
        Console.WriteLine(Constants.OptMsg);
    }


    private static void PrintHeader(string name, ConsoleColor color = ConsoleColor.White)
    {
        FillSpace(name, Constants.HeaderLength);
        Console.Write('[');
        PrintColoredMessage(name, color);
        Console.Write("]  ");
    }

    private static void PrintColoredMessage(string message, ConsoleColor target, ConsoleColor returnTo = ConsoleColor.White)
    {
        Console.ForegroundColor = target;
        Console.Write(message);
        Console.ForegroundColor = returnTo; 
    }

    private static void FillSpace(string message, int max)
    {
        for(int i = message.Length; i < max; i++) Console.Write(' ');
    }

    private static string GetInvokingMethod() =>
        new StackTrace().GetFrame(2)?.GetMethod()?.Name ?? string.Empty;
}
