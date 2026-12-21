namespace JsDocable.IO;

public class Input
{
    public string DLL { get; private set; }
    public string Directory { get; private set; }
    public string Name { get; private set; }
    public bool NeedHelp  { get; set; } 
    public bool Verbose {get; set;}

    public Input(string[] arguments) 
    { 
        string[] targets = GetValidatedArguments(arguments, 0, Constants.ParamCount, true);
        DLL = targets[(int)Parameters.Project];
        Directory = targets[(int)Parameters.Directory];
        Name = targets[(int)Parameters.Name];
        NeedHelp = arguments.Contains(Constants.HelpFlag);    
        Verbose = arguments.Contains(Constants.VerboseFlag);
    }

    #region Static Methods

    private static string[] GetValidatedArguments(string[] arguments, int start, int max, bool isArg)
    {
        string[] targetArgs = GetArguments(arguments, start, max);
        foreach(string target in targetArgs)
            if(isArg && target.StartsWith('-')) 
                throw new ArgumentException(Constants.MissingParamMsg);
            else if(!isArg && !target.StartsWith('-'))
                throw new ArgumentException(Constants.BadOptionMsg);
        return targetArgs;
    }

    private static string[] GetArguments(string[] arguments, int start, int max)
    {
        int resI = 0;
        string[] results = new string[max - start];

        for(int i = start; i < max; i++)
        {
            results[resI] = arguments[i];
            resI++;
        }

        return results;
    }
    #endregion
}