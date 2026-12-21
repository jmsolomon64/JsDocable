using JsDocable.Attributes;

namespace Models;

[JsDocable]
public class Class1
{
    public string Name {get; set;}
    public int Id {get; set;}
    public bool IsGood {get; set;}
    public decimal Rate {get; set;}
}

[JsDocable]
public class Class2
{
    public string Name {get; set;}
    public int Id {get; set;}
    public bool IsGood {get; set;}
    public decimal Rate {get; set;}
    public Class1 Test {get; set;}
}

[JsDocable]
public class Class3
{
    public Class1 Item {get; set;}
    public List<Class2> ComplexList {get; set;}
    public List<int> BasicList {get; set;}
    public string[] BasicArray {get; set;}
    public Class2[] ComplexArray {get; set;}

    public Dictionary<string, string> Dict {get; set;} //should be Record<K, V>

}