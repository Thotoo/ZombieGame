

using System.Collections.Generic;
using System.Dynamic;
using System.Reflection.Metadata.Ecma335;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;

public class TileSet{
    public Texture2D Texture { get; private set; }
    public int TileCount { get; set; }
    public int Columns { get; private set; }
    public int TileHeight {get; private set; }
    public int TileWidth {get; private set; }
    public int FirstGlobalId {get; private set;}
    public TextureRegion[] Tiles {get; private set;}
    public string Name { get; private set;}

    public TileSet(string name, int tileCount, int columns, int tileWidth, int tileHeight, int firstId, Texture2D texture2D){
        TileCount = tileCount;
        Columns = columns;
        TileHeight = tileHeight;
        TileWidth = tileWidth;
        FirstGlobalId = firstId;
        Texture = texture2D;
        Tiles = new TextureRegion[tileCount];
        Name = name;
        SetTiles();
    }

    private void SetTiles(){
        for (int i = 0; i < TileCount; i++)
        {
            int x = i % Columns;
            int y = i / Columns;

            Tiles[i] = new TextureRegion(
                Texture,
                x * TileWidth,
                y * TileHeight,
                TileWidth,
                TileHeight
            );
        }
    }

    public TextureRegion GetTile(int globalId)
    {
        int localId = globalId - FirstGlobalId;
        return Tiles[localId];
    }


}