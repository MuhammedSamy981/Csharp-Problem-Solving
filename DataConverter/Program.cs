/*
using System.Text.Json;
using System.Xml.Serialization;
using System.Xml.XPath;
using Message.Segment;

List<Segment> segments=new List<Segment>();
StreamReader reader=new StreamReader("COARRI_TMT_APA_20260402215814735.EDI");
string [] messages=reader.ReadToEnd().Split("'");
foreach(string message in messages)
{
    if(!string.IsNullOrEmpty(message) && message.Trim().IndexOf("+")==3){
       
          string segmentName=message.Substring(0,message.IndexOf("+")).Trim();
            var elements=GetSegmentElements(segmentName);
            segments.Add(new Segment{Name=segmentName,Elements=elements});
   string [] segmentValues=message.Trim().Split("+");
    for(int i=1;i<segmentValues.Length;i++)
{  
    if(!string.IsNullOrEmpty(segmentValues[i]))
        { 
            if(segments.FirstOrDefault(s=>s.Name==segmentName)!=null)
            {
            var segmentElements=segments.Find(s=>s.Name==segmentName)!.Elements;
            segmentElements[i-1].Value=segmentValues[i];
            }
        }

}
 }
}


    object []objects = segments.Select(s=>new object []{ s.Name, s.Elements.Select(e=>new object []{ e.Name+":"+ e.Value }) }).ToArray();
    var jsonString= JsonSerializer.Serialize(objects, new JsonSerializerOptions {WriteIndented=true});  
    Console.WriteLine(jsonString);
    StreamWriter writer=new StreamWriter("output1.json");
    writer.WriteLine(jsonString);
    writer.Close();

    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Segment>));
    StreamWriter xmlWriter=new StreamWriter("output.xml");
    xmlSerializer.Serialize(xmlWriter, segments);    
    xmlWriter.WriteLine(xmlSerializer);
    StringWriter xmlStringWriter = new StringWriter();
    xmlSerializer.Serialize(xmlStringWriter, segments);
    var xmlstring=xmlStringWriter.ToString();
    Console.WriteLine(xmlstring);


  static List<Element> GetSegmentElements(string segmentName)
    {
        switch (segmentName){
         case "UNB" :
         return new List<Element>
            {
                new Element { Name = "S001" },
                new Element { Name = "S002" },
                new Element { Name = "S003" },
                new Element { Name = "S004" },
                new Element { Name = "0020" },
                new Element { Name = "S005" },
                new Element { Name = "0026" },
                new Element { Name = "0029" },
                new Element { Name = "0031" },
                new Element { Name = "0032" },
                new Element { Name = "0035" }
            };

           case "UNH" :
         return new List<Element>
            {
                new Element { Name = "0062" },
                new Element { Name = "S009" },
                new Element { Name = "S010" },
                new Element { Name = "S016" },
                new Element { Name = "S017" },
                new Element { Name = "S018" }
            };
           case "BGM" :
         return new List<Element>
            {
                new Element { Name = "C002" },
                new Element { Name = "C106" },
                new Element { Name = "1225" },
                new Element { Name = "4343" }
            };
           case "FTX" :
         return new List<Element>
            {
                new Element { Name = "4451" },
                new Element { Name = "4453" },
                new Element { Name = "C107" },
                new Element { Name = "C108" },
                new Element { Name = "3453" },
                new Element { Name = "4447" }
            };
           case "TDT" :
         return new List<Element>
            {
                new Element { Name = "8051" },
                new Element { Name = "8028" },
                new Element { Name = "C220" },
                new Element { Name = "C228" },
                new Element { Name = "C040" },
                new Element { Name = "8101" },
                new Element { Name = "C401" },
                new Element { Name = "C222" },
                new Element { Name = "8281" }
            };
           case "RFF" :
         return new List<Element>
            {
                new Element { Name = "C506" }
            };
           case "DTM" :
         return new List<Element>
            {
                new Element { Name = "C507" }
            };
           case "NAD" :
         return new List<Element>
            {
                new Element { Name = "3035" },
                new Element { Name = "C082" },
                new Element { Name = "C058" },
                new Element { Name = "C080" },
                new Element { Name = "C059" },
                new Element { Name = "3164" },
                new Element { Name = "C819" },
                new Element { Name = "3251" },
                new Element { Name = "3207" }
            };
           case "EQD" :
         return new List<Element>
            {
                new Element { Name = "8053" },
                new Element { Name = "C237" },
                new Element { Name = "C224" },
                new Element { Name = "8077" },
                new Element { Name = "8249" },
                new Element { Name = "8169" }
            };
           case "LOC" :
         return new List<Element>
            {
                new Element { Name = "3227" },
                new Element { Name = "C517" },
                new Element { Name = "C519" },
                new Element { Name = "C553" },
                new Element { Name = "5479" }
            };
           case "MEA" :
         return new List<Element>
            {
                new Element { Name = "6311" },
                new Element { Name = "C502" },
                new Element { Name = "C174" },
                new Element { Name = "7383" }
            };
           case "TMP" :
         return new List<Element>
            {
                new Element { Name = "6245" },
                new Element { Name = "C239" }
            };
           case "UNZ" :
         return new List<Element>
            {
                new Element { Name = "0036" },
                new Element { Name = "0020" }
            };
           case "UNT" :
         return new List<Element>
            {
                new Element { Name = "0074" },
                new Element { Name = "0062" }
            };
           case "CNT" :
         return new List<Element>
            {
                new Element { Name = "C270" }
            };
           case "SEL" :
         return new List<Element>
            {
                new Element { Name = "9308" },
                new Element { Name = "C215" },
                new Element { Name = "4517" },
                new Element { Name = "C208" }
            };

           default:
            return new List<Element>();
        }
        
    }*/



using System.Text.Json;
using System.Xml.Linq;

StreamReader reader = new StreamReader("COARRI_TMT_APA_20260402215814735.EDI");
string[] messages = reader.ReadToEnd().Split("'");

List<XElement> xmlElementList = new List<XElement>();
List<object> jsonObjectList = new List<object>();
foreach (string message in messages)
{
    if (!string.IsNullOrEmpty(message) && message.Trim().IndexOf("+") == 3)
    {
        string segmentName = message.Substring(0, message.IndexOf("+")).Trim();
        var elements = GetSegmentElements(segmentName);
        Dictionary<string, Dictionary<string, string>> segmentDictionary = new Dictionary<string, Dictionary<string, string>>();
        segmentDictionary[segmentName] = elements;

        string[] segmentValues = message.Trim().Split("+");
        for (int i = 1; i < segmentValues.Length; i++)
        {
            if (!string.IsNullOrEmpty(segmentValues[i]))
            {
                if (segmentDictionary.FirstOrDefault(s => s.Key == segmentName).Key != null)
                {
                    var segmentElements = segmentDictionary[segmentName];
                    segmentElements[elements.Keys.ElementAt(i - 1)] = segmentValues[i];
                }
            }

        }

        if (segmentDictionary.Count > 0)
        {
            jsonObjectList.Add(segmentDictionary);
            xmlElementList.Add(new XElement(segmentName, segmentDictionary[segmentName]
            .Select(e => new XElement(Char.IsDigit(e.Key[0]) ? e.Key.Replace(e.Key, "_" + e.Key) : e.Key, e.Value))));
        }
    }
}

using (StreamWriter writer = new StreamWriter("COARRI.json"))
{
    var jsonString = JsonSerializer.Serialize(jsonObjectList, new JsonSerializerOptions { WriteIndented = true });
    //Console.WriteLine(jsonString);
    writer.WriteLine(jsonString);
}

using (StreamWriter xmlWriter = new StreamWriter("COARRI.xml"))
{
    XElement xElement = new XElement("COARRI", xmlElementList);
    //Console.WriteLine(xElement);
    xmlWriter.WriteLine(xElement);
}


static Dictionary<string, string> GetSegmentElements(string segmentName)
{
    switch (segmentName)
    {
        case "UNB":
            return new Dictionary<string, string>
            {
                { "S001" ,""},
                { "S002" ,""},
                { "S003" ,""},
                { "S004" ,""},
                { "0020" ,""},
                { "S005" ,""},
                { "0026" ,""},
                { "0029" ,""},
                { "0031" ,""},
                { "0032" ,""},
                { "0035" ,""}
            };

        case "UNH":
            return new Dictionary<string, string>
            {
                { "0062" ,""},
                { "S009" ,""},
                { "S010" ,""},
                { "S016" ,""},
                { "S017" ,""},
                { "S018" ,""}
            };
        case "BGM":
            return new Dictionary<string, string>
            {
                { "C002" ,""},
                { "C106" ,""},
                { "1225" ,""},
                { "4343" ,""}
            };
        case "FTX":
            return new Dictionary<string, string>
            {
                { "4451" ,""},
                { "4453" ,""},
                { "C107" ,""},
                { "C108" ,""},
                { "3453" ,""},
                { "4447" ,""}
            };
        case "TDT":
            return new Dictionary<string, string>
            {
                { "8051" ,""},
                { "8028" ,""},
                { "C220" ,""},
                { "C228" ,""},
                { "C040" ,""},
                { "8101" ,""},
                { "C401" ,""},
                { "C222" ,""},
                { "8281" ,""}
            };
        case "RFF":
            return new Dictionary<string, string>
            {
                { "C506" ,""}
            };
        case "DTM":
            return new Dictionary<string, string>
            {
                { "C507" ,""}
            };
        case "NAD":
            return new Dictionary<string, string>
            {
                { "3035" ,""},
                { "C082" ,""},
                { "C058" ,""},
                { "C080" ,""},
                { "C059" ,""},
                { "3164" ,""},
                { "C819" ,""},
                { "3251" ,""},
                { "3207" ,""}
            };
        case "EQD":
            return new Dictionary<string, string>
            {
                { "8053" ,""},
                { "C237" ,""},
                { "C224" ,""},
                { "8077" ,""},
                { "8249" ,""},
                { "8169" ,""}
            };
        case "LOC":
            return new Dictionary<string, string>
            {
                { "3227" ,""},
                { "C517" ,""},
                { "C519" ,""},
                { "C553" ,""},
                { "5479" ,""}
            };
        case "MEA":
            return new Dictionary<string, string>
            {
                { "6311" ,""},
                { "C502" ,""},
                { "C174" ,""},
                { "7383" ,""}
            };
        case "TMP":
            return new Dictionary<string, string>
            {
                { "6245" ,""},
                { "C239" ,""}
            };
        case "UNZ":
            return new Dictionary<string, string>
            {
                { "0036" ,""},
                { "0020" ,""}
            };
        case "UNT":
            return new Dictionary<string, string>
            {
                { "0074" ,""},
                { "0062" ,""}
            };
        case "CNT":
            return new Dictionary<string, string>
            {
                { "C270" ,""}
            };
        case "SEL":
            return new Dictionary<string, string>
            {
                { "9308" ,""},
                { "C215" ,""},
                { "4517" ,""},
                { "C208" ,""}
            };

        default:
            return new Dictionary<string, string>();
    }

}