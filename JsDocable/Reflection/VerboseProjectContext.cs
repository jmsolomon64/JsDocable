using System.Diagnostics;
using JsDocable.IO;
using JsDocable.Reflection;

namespace JsDocable;

public class VerboseProjectContext : ProjectContext
{
    public VerboseProjectContext(Input input) : base(input){}

    public override void LoadMetaData()
    {
        base.LoadMetaData();
        PrintFoundTypes("Type Found", FoundTypes);
        PrintFoundTypes("Type Loaded", LoadedTypes.ToArray());
    }

    public override void CreateDefinitions()
    {
        Stopwatch sw = Output.Start();
        using(StreamWriter stream = new StreamWriter(GetFileName()))
        {
            foreach(Type type in LoadedTypes!)
            {
                Output.PrintEvent(type.Name, "Creating definition...");
            }
            stream.Close();
        }
        Output.End(sw);
    }

    private static void PrintFoundTypes(string msg, Type[] types)
    {
        foreach(Type type in types) Output.PrintEvent(msg, type.Name);
    }
}