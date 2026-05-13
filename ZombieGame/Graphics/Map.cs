

using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using MonoGameLibrary.Xml;
namespace MonoGameLibrary.Graphics;


public class Map
{
    private Dictionary<int, TileSet> tileSets = new Dictionary<int, TileSet>();
    private int TileWidth;
    private int TileHeight;
    private int TilesInWidth;
    private int TilesInHeight;
    public Map(ContentManager content, string FileName)
    {
        LoadFromFile(content, FileName);
    }

    private void LoadFromFile(ContentManager content, string FileName)
    {
        string FilePath = Path.Combine(content.RootDirectory, FileName);
        using (Stream stream = TitleContainer.OpenStream(FilePath))
        {
            using (XmlReader reader = XmlReader.Create(stream))
            {
                System.Xml.Linq.XDocument doc = System.Xml.Linq.XDocument.Load(reader);
                var _map = doc.Root;
                SetMapProp(_map);
            }
        }
    }
    private void SetMapProp(XElement _map)
    {
        TileWidth = XmlHelpers.ParseIntAttribute(_map, "tileHeight");
        TileHeight = XmlHelpers.ParseIntAttribute(_map, "tileWidth");
        TilesInHeight = XmlHelpers.ParseIntAttribute(_map, "Height");
        TilesInWidth = XmlHelpers.ParseIntAttribute(_map, "Width");
    }

    private void CreateTileSets(XElement _map, ContentManager content)
    {
        var TileSets = _map.Elements("tileset");
        foreach (var tileSet in TileSets)
        {
            string tileSetFile = Path.ChangeExtension(XmlHelpers.ParseStringAttribute(tileSet, "source"), ".xml");
            string FilePath = Path.Combine(content.RootDirectory, tileSetFile);
            using (Stream stream = TitleContainer.OpenStream(FilePath))
            {
                using (XmlReader reader = XmlReader.Create(stream))
                {
                    System.Xml.Linq.XDocument doc = System.Xml.Linq.XDocument.Load(reader);
                    
                }
            }
        }
    }


}