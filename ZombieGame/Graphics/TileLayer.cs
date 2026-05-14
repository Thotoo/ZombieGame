using System.Collections.Generic;

namespace MonoGameLibrary.Graphics;

public class TileLayer
{
    public string Name { get; set; }
    public float Id {get; set;}
    public List<TileChunk> Chunks = [];
}