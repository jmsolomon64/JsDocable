namespace JsDocable;

public enum Parameters
{
    Project,
    Directory,
    Name
}

public class Constants
{
    public const int ParamCount = 3;
    public const string TSFile = ".d.ts";
    public const string CSProj = ".csproj";
    public const string HelpFlag = "-h";
    public const string VerboseFlag = "v";
    public const string DescMsg = "Description:\n  Tool for analyzing classes and creating typescript definitions for working with c# models in JavaScript.";
    public const string UseMsg = "Usage:\n  jsDocable [<DLL | DIRECTORY | NAME>...] [options]";
    public const string OptMsg = "Options:\n  TODO";

    public const string MissingProjMsg = "Failed to run, csproj does not exist.";
    public const string MissingParamMsg = "Failed to run, missing a parameter.";
    public const string BadOptionMsg = "Failed to run, incorrectly formated paramter.";

    public const string BuildProc = "msbuild";
    public const string BuildQuery = "-getProperty:TargetPath";
    public const string BuildConfig = "-p:Configuration=Debug";

    public const string FailedDLLFind = "Cannot find dll for {0}";

    public const string DefinitionStart = "interface {0} ";

    public static Type[] NumericTypes = [ typeof(short), typeof(int), typeof(long), typeof(decimal), typeof(float), typeof(double) ];
    public static Type[] DateTypes = [ typeof(DateOnly), typeof(DateTime) ];

    public const string NumberType = "number";
    public const string StringType = "string";
    public const string DateType = "Date";
    public const string BoolType = "boolean";
    public const string ArrayType = "Array<{0}>";
    public const string DictType = "Record<{0}, {1}>";

    public const int HeaderLength = 30;
    public const string StartMsg = "Starting...";
    public const string EndMsg = "Ended in {0}ms";
}