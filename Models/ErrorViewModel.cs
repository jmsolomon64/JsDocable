using JsDocable.Attributes;

namespace Test.Models;

[JsDocable]
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    // public bool bruh {get;set;}
    public double Test {get; set;}
    public int[][] TestArrayArray {get; set;}
    public List<string> List {get; set;}
    public List<List<string>> ListList {get; set;}

    public Dictionary<int, List<string>> AintNoWayBruh {get; set;}
}
