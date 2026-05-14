using System.Collections.Generic;

namespace MonoGameLibrary.Graphics;

public class TileLayer
{
    public string Name { get; private set; }
    public int Id {get; private set;}
    public List<TileChunk> Chunks = [];
}