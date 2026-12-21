# JsDocable
This is an application, written in C#, designed to analyze other C# projects, that generates code in TypeScript, to make writing JavaScript easier. It is was intended to be used as a tool for Asp.NET projects that use JavaScript to interact with C# objects that were sent to the client via JSON.

## How it works
JsDocable is a dotnet tool that is intended to be added as an after build task to a C# project. When the tool is invoked, it will search for any class in the project that is decorated with the JsDocableAttribute. All of those classes will be converted into a TypeScript definition file, allowing for intellisense to give hints while writing JavaScript. The only way to make use of these TypeScript definitions though is to add JsDoc strings to JavaScript functions so that intellisense knows what paramaters and return types of functions are

## Quick Start
### Package the tool
```language=bash
    // From JsDocable's project directory
    dotnet pack
```

### Install the tool
```language=bash
    // From project directory to be analyzed
    dotnet tool install --add-source (directory to JsDocable)/nupkg/ jsdocable
```

### Adding tool to build tasks
```language=xml
    <Target Name="RunToolAfterBuild" AfterTargets="Build">
        <Exec Command="dotnet jsdocable $(TargetPath) $(MSBuildProjectDirectory)/wwwroot/js Definitions" ConsoleToMSBuild="true" />
    </Target>
```

### Add attribute to class
```language=CS
    [JsDocable]
    public class NewTest
    {
        public int Id {get; set;}
        public string Name {get;set;}
    }
```

After running the project, you should see something like this in the TypeScript file:
```language=TypeScript
    interface NewTest {
        Id: number;
        Name: string;
    }
```