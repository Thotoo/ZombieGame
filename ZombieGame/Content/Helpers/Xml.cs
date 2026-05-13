using System.Xml.Linq;

namespace MonoGameLibrary.Xml;

public static class XmlHelpers
{
    public static string ParseStringAttribute(XElement element, string attribute)
    {
        return element.Attribute(attribute)?.Value ?? string.Empty;
    }

    public static int ParseIntAttribute(XElement element, string attribute)
    {
        return int.Parse(element.Attribute(attribute)?.Value);
    }

    public static bool ParseBoolAttribute(XElement element, string attribute)
    {
        return bool.Parse(element.Attribute(attribute)?.Value);
    }

    public static float ParseFloatAttribute(XElement element, string attribute)
    {
        return float.Parse(element.Attribute(attribute)?.Value);
    }
}