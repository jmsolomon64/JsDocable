using System.Reflection;
using System.Text;
using JsDocable.IO;

namespace JsDocable.Reflection;

public class TypeDefinition : ITypeDefinition
{
    private Type Type { get; set; }
    private Dictionary<string, string> Properties { get; set; }
    bool Verbose {get; set;}

    public TypeDefinition(Type type, bool verbose)
    {
        Type = type;
        Verbose = verbose;
        Properties = new Dictionary<string, string>();
        PopulatePropertyInfo();
    }

    public string GetDefinition()
    {
        string start = string.Format(Constants.DefinitionStart, Type.Name) + "{\n";
        StringBuilder sb = new StringBuilder(start);
        foreach(KeyValuePair<string, string> info in Properties)
            sb.AppendLine($"  {info.Key}: {info.Value};");
        sb.AppendLine("}");
        return sb.ToString();
    }

    private void PopulatePropertyInfo()
    {
        PropertyInfo[] props = Type.GetProperties();
        foreach(PropertyInfo prop in props)
        {
            if(Verbose)
                Output.PrintEvent(Type.Name, $"Populating property {prop.PropertyType.Name} {prop.Name}");
            Properties[prop.Name] = GetTypeName(prop.PropertyType, Verbose, 0);
        } 
    }

    private static bool IsDictionary(Type type)
    {
        return type.IsGenericType && 
            type.GetGenericTypeDefinition().Name == typeof(Dictionary<,>).Name;
    }

    private static bool IsCollection(Type type)
    {
        string collection = typeof(ICollection<>).Name;
        return type.GetInterfaces()
            .Any(x => x.Name == collection);
    }

    private static string GetArrayType(Type type, bool verbose, ref int level)
    {
        if(verbose)
            Output.PrintEvent(type.Name, $"Getting array type at level {level}");
        level++;
        return string.Format(Constants.ArrayType, GetTypeName(type.GetElementType()!, verbose, level));
    }

    private static string GetCollectionType(Type type, bool verbose, ref int level)
    {
        if(verbose)
            Output.PrintEvent(type.Name, $"Getting collection type at level {level}");
        level++;
        Type element = type.GetGenericArguments().Single();
        return string.Format(Constants.ArrayType, GetTypeName(element, verbose, level));
    }
        

    private static string GetDictType(Type type, bool verbose, ref int level)
    {
        if(verbose)
            Output.PrintEvent(type.Name, $"Getting dict type at level {level}");

        Type key = type.GenericTypeArguments[0];
        Type val = type.GenericTypeArguments[1];

        if(verbose)
            Output.PrintEvent(type.Name, $"Key: {key.Name} val = {val.Name}");

        level++;
        return string.Format(Constants.DictType,
            GetTypeName(type.GenericTypeArguments[0], verbose, level),
            GetTypeName(type.GenericTypeArguments[1], verbose, level));
    }

    protected static string GetTypeName(Type type, bool verbose, int level)
    {
        string typeName = string.Empty;
        if(type.IsGenericType)
        {
            if(verbose)
                Output.PrintEvent(type.Name, $"Is generic type");
            foreach(var i in type.GetInterfaces())
            {
                string iName;
                string msg = "Inherits from";
                if(i.IsGenericType)
                {
                    iName = i.GetGenericTypeDefinition().Name;
                    msg += " Generic type" ;
                }
                else iName = i.Name;
                if(verbose)
                    Output.PrintEvent(type.Name, $"{msg}: {iName}");
            }
        }
        // For some reason, just checking type equality fails, but names work great
        Type? nullType = type.GetNullableUnderlyingType();
        if(nullType != null)
            typeName = $"{GetTypeName(nullType, verbose, level + 1)}?";
        else if(typeof(int).Name == type.Name || typeof(short).Name == type.Name 
        || typeof(long).Name == type.Name ||  typeof(decimal).Name == type.Name 
        || typeof(double).Name == type.Name || typeof(decimal).Name == type.Name)
            typeName = Constants.NumberType;
        else if(typeof(string).Name == type.Name)
            typeName = Constants.StringType;
        else if(typeof(bool).Name == type.Name)
            typeName = Constants.BoolType;
        else if(typeof(DateTime).Name == type.Name || typeof(DateOnly).Name == type.Name)
            typeName = Constants.DateType;
        else if(type.IsArray)
            typeName = GetArrayType(type, verbose, ref level);
        else if(type.IsGenericType)
        {
            if(IsDictionary(type))
                typeName = GetDictType(type, verbose, ref level);
            else if(IsCollection(type))
                typeName = GetCollectionType(type, verbose, ref level);
            else typeName = type.Name;
        }
        else typeName = type.Name;

        if(verbose)
            Output.PrintEvent(type.Name, $"Type name set: {typeName} at level: {level}");
        return typeName;
    }
}