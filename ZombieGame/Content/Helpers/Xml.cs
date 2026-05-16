using System;
using System.Xml.Linq;

namespace MonoGameLibrary.Xml;

public static class XmlHelpers
{
    public static string ParseStringAttribute(XElement element, string attribute)
    {
        return element.Attribute(attribute).Value;
    }

    public static int ParseIntAttribute(XElement element, string attribute)
    {
        string value = element.Attribute(attribute).Value;

        float number = float.Parse(value);

        return (int)MathF.Round(number);
    }

    public static bool ParseBoolAttribute(XElement element, string attribute)
    {
        return bool.Parse(element.Attribute(attribute).Value);
    }

    public static float ParseFloatAttribute(XElement element, string attribute)
    {
        return float.Parse(element.Attribute(attribute).Value);
    }
}