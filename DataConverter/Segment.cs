namespace Message.Segment;
public class Segment
{
    public string Name {get; set;}=string.Empty;
    public List<Element> Elements {get; set;}=new List<Element>();
}
public class Element
{
    public string Name {get; set;}=string.Empty;
    public string Value {get; set;}=string.Empty;
}