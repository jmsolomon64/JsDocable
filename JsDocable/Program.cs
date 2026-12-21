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

        IProjectContext ctx = input.Verbose ?
            new VerboseProjectContext(input) :
            new ProjectContext(input);
        
        ctx.LoadMetaData();
        ctx.CreateDefinitions();
    }
}