using JsDocable.Attributes;
using Test.Models;

namespace Test;

[JsDocable]
public class Test
{
    public int Id {get; set;}
    public int? Age {get; set;}
    public string Name {get;set;}
    public string? Notes {get; set;}
    public ErrorViewModel MainError {get; set;}
    public ErrorViewModel? OptionalError {get; set;}
    public List<ErrorViewModel> ListOrErrors {get; set;}
    public List<ErrorViewModel?> OptionalErrors {get; set;}
    public Dictionary<string, ErrorViewModel> OrderedErrors {get; set;}
    public Dictionary<string, ErrorViewModel?> OptionalOrderedErrors {get; set;}
    public string? LetsAGooooo {get; set;}

    public void Example()
    {
        
    }
 }

[JsDocable]
 public class NewTest
{
    public int Id {get; set;}
    public string Name {get;set;}
}
