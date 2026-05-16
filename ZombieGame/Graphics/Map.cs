

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Xml;
namespace MonoGameLibrary.Graphics;


public class Map
{
    private Dictionary<int, TileSet> tileSets = new Dictionary<int, TileSet>();
    private List<TileLayer> tileLayers = new List<TileLayer>();
    private int TileWidth;
    private int TileHeight;
    private int TilesInWidth;
    private int TilesInHeight;
    public List<Rectangle> Colliders { get; private set; } = new List<Rectangle>();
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
                CreateTileSets(_map, content);
                LoadMapData(_map);
                LoadBounds(_map);
            }
        }
    }
    private void SetMapProp(XElement _map)
    {
        TileWidth = XmlHelpers.ParseIntAttribute(_map, "tilewidth");
        TileHeight = XmlHelpers.ParseIntAttribute(_map, "tileheight");
        TilesInHeight = XmlHelpers.ParseIntAttribute(_map, "height");
        TilesInWidth = XmlHelpers.ParseIntAttribute(_map, "width");
    }

    private void LoadBounds(XElement _map){
        var objectGroup = _map.Element("objectgroup");
        if(XmlHelpers.ParseStringAttribute(objectGroup, "name") != "Colliders"){
            return;
        }
        var objects = objectGroup.Elements("object");
        foreach (var bound in objects)
        {
            int x = XmlHelpers.ParseIntAttribute(bound, "x");
            int y = XmlHelpers.ParseIntAttribute(bound, "y");
            int width = XmlHelpers.ParseIntAttribute(bound, "width");
            int height = XmlHelpers.ParseIntAttribute(bound, "height");
            Colliders.Add(new Rectangle(x, y, width, height));
            System.Console.WriteLine("added collider");
        }
    }

    private void CreateTileSets(XElement _map, ContentManager content)
    {
        var TileSets = _map.Elements("tileset");
        foreach (var tileSet in TileSets)
        {

            string tileSetFile = Path.ChangeExtension(XmlHelpers.ParseStringAttribute(tileSet, "source"), ".xml");
            tileSetFile = Path.Combine("Tiles", tileSetFile);
            string FilePath = Path.Combine(content.RootDirectory, tileSetFile);
            int firstId = XmlHelpers.ParseIntAttribute(tileSet, "firstgid");
            using (Stream stream = TitleContainer.OpenStream(FilePath))
            {
                using (XmlReader reader = XmlReader.Create(stream))
                {
                    System.Xml.Linq.XDocument doc = System.Xml.Linq.XDocument.Load(reader);
                    var tile_set = doc.Root;
                    string name = XmlHelpers.ParseStringAttribute(tile_set, "name");
                    int tileWidth = XmlHelpers.ParseIntAttribute(tile_set, "tilewidth");
                    int tileHeight = XmlHelpers.ParseIntAttribute(tile_set, "tileheight");
                    int tileCount = XmlHelpers.ParseIntAttribute(tile_set, "tilecount");
                    int columns = XmlHelpers.ParseIntAttribute(tile_set, "columns");

                    var image = tile_set.Element("image");
                    System.Console.WriteLine(Path.ChangeExtension(XmlHelpers.ParseStringAttribute(image, "source"), null));
                    string fileName = Path.ChangeExtension(XmlHelpers.ParseStringAttribute(image, "source"), null);
                    Texture2D texture2D = content.Load<Texture2D>(fileName);
                    TileSet newTileSet = new TileSet(name, tileCount, columns, tileWidth, tileHeight, firstId, texture2D);
                    System.Console.WriteLine($"created new {name}");
                    tileSets.Add(firstId, newTileSet);
                }
            }
        }
    }
    private void LoadMapData(XElement map){
        var layers = map.Elements("layer");
        foreach (var layer in layers)
        {
            int id = XmlHelpers.ParseIntAttribute(layer, "id");
            string name = XmlHelpers.ParseStringAttribute(layer, "name");

            TileLayer newLayer = new TileLayer();
            newLayer.Id = id;
            newLayer.Name = name;
            var chunks = layer.Element("data").Elements("chunk");
            foreach (var chunk in chunks)
            {
                int x = XmlHelpers.ParseIntAttribute(chunk, "x");
                int y = XmlHelpers.ParseIntAttribute(chunk, "y");
                int width = XmlHelpers.ParseIntAttribute(chunk, "width");
                int height = XmlHelpers.ParseIntAttribute(chunk, "height");

                string csv = chunk.Value;

                int[] tiles = csv
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(int.Parse)
                    .ToArray();
                TileChunk newChunk = new TileChunk
                {
                    Position = new Point(x, y),
                    Width = width,
                    Height = height,
                    Tiles = tiles
                };
                newLayer.Chunks.Add(newChunk);
            }

            tileLayers.Add(newLayer);
        }
    }
    private TextureRegion GetById(int id)
    {
        foreach (var tileSet in tileSets.Values)
        {
            if (id >= tileSet.FirstGlobalId &&
                id < tileSet.FirstGlobalId + tileSet.TileCount)
            {
                return tileSet.GetTile(id);
            }
        }

        return null;
    }

    public void Draw(SpriteBatch spriteBatch){
        foreach(TileLayer tileLayer in tileLayers){
            foreach(TileChunk tileChunk in tileLayer.Chunks){
                for (int y = 0; y < tileChunk.Height; y++)
                {
                    for (int x = 0; x < tileChunk.Width; x++)
                    {
                        int index = x + y * tileChunk.Width;
                        int gid = tileChunk.Tiles[index];

                        if (gid == 0)
                            continue;
                        TextureRegion region = GetById(gid);
                        region.Draw(
                            spriteBatch,
                            new Vector2((x * TileWidth) + (tileChunk.Position.X * TileWidth), (y * TileHeight) + (tileChunk.Position.Y * TileHeight)),
                            Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, tileLayer.Id / 10
                        );
                    }
                }
            }
        }
    }
}