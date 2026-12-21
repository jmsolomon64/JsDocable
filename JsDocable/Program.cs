using JsDocable.Reflection;
using JsDocable.IO;
using JsDocable;

internal class Program
{
    private static void Main(string[] args)
    {
        Input input = new Input(args);
        if(input.NeedHelp)
        {
            Output.PrintHelp();
            return;
        }

        IProjectContext ctx = new ProjectContext(input);
        
        ctx.LoadMetaData();
        ctx.CreateDefinitions();
    }
}