using System.Diagnostics;
using System.Reflection;
using JsDocable.IO;
using JsDocable.Attributes;
using System.Runtime.InteropServices;

namespace JsDocable.Reflection;

public class ProjectContext : IProjectContext
{
    protected MetadataLoadContext _ctx {get; private set;}
    protected Input Input { get; }
    protected List<Type> LoadedTypes { get; set; }
    protected Type[] FoundTypes {get; set;}

    public ProjectContext(Input input)
    {
        Input = input;
        LoadedTypes = new List<Type>();
        _ctx = new MetadataLoadContext(GetResolver());
    }

    public virtual void LoadMetaData()
    {
        Stopwatch sw = Output.Start();
        GetTypesFromAssembly();
        FindJsDocableTypes();
        Output.End(sw);
    }

    public virtual void CreateDefinitions()
    {
        Stopwatch sw = Output.Start();
        using(StreamWriter stream = new StreamWriter(GetFileName()))
        {
            foreach(Type type in LoadedTypes!) PrintTypeDef(stream, type);
            stream.Close();
        }
        Output.End(sw);
    }

    private void GetTypesFromAssembly()
    {
        Assembly asm = _ctx.LoadFromAssemblyPath(Input.DLL);
        Assembly[] dependencies = asm.GetReferencedAssemblies()
            .Select(x => _ctx.LoadFromAssemblyName(x.Name)).ToArray();
        FoundTypes = asm.GetTypes();
    }

    private void FindJsDocableTypes()
    {
        Type jsDoc = typeof(JsDocableAttribute);
        foreach(Type type in FoundTypes)
        {
            foreach(CustomAttributeData attrs in type.GetCustomAttributesData())
            {
                if(attrs.AttributeType.Name == jsDoc.Name)
                {
                    LoadedTypes.Add(type);
                }   
            }
        }
    }

    protected void PrintTypeDef(StreamWriter stream, Type type)
    {
        TypeDefinition def = new TypeDefinition(type, Input.Verbose);
        stream.WriteLine(def.GetDefinition());
        stream.WriteLine();
    }

    protected virtual PathAssemblyResolver GetResolver() =>
        new PathAssemblyResolver(GetAssemblyPaths());

    protected List<string> GetAssemblyPaths()
    {
        string aspPath = RuntimeEnvironment.GetRuntimeDirectory().Replace("NETCore", "AspNetCore");
        List<string> paths = [
            ..Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll"), 
            ..Directory.GetFiles(aspPath, "*.dll"), Input.DLL,];
        
        paths.AddRange(Dependencies(paths));
        return paths;
    } 

    protected virtual string[] Dependencies(IEnumerable<string> loaded)
    {
        IEnumerable<string?> names = Assembly.LoadFrom(Input.DLL).GetReferencedAssemblies()
            .Select(x => x.Name);
        string path = Input.DLL.Substring(0, Input.DLL.LastIndexOf('/'));
        return names.Where(x => !loaded.Any(y => y.EndsWith($"{x}.dll")))
            .Select(y => Path.Combine(path, $"{y}.dll")).ToArray();
    }

    protected string GetFileName() =>
        Path.Combine(Input.Directory, Input.Name + Constants.TSFile);
}