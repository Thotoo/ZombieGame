

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices.Swift;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;

public class TextureAtlas
{
    public Dictionary<string, TextureRegion> Textures = new Dictionary<string, TextureRegion>();
    public Dictionary<string, Animation> Animations = new Dictionary<string, Animation>();
    private Texture2D Texture;

    public TextureAtlas(Texture2D texture2D){
        Texture = texture2D;
    }

    public void AddAnimation(string name, Animation animation){
        Animations.Add(name, animation);
    }

    public AnimatedSprite CreateAnimatedSprite(string animationName){
        if(Animations.ContainsKey(animationName)){
            return new AnimatedSprite(Animations[animationName]);
        }
        System.Console.WriteLine("Animation doesnt exist");
        return null;
    }

    public void LoadAnimationsFromFile(ContentManager content, string FileName)
    {
        string FilePath = Path.Combine(content.RootDirectory, FileName);
        using (Stream stream = TitleContainer.OpenStream(FilePath))
        {
            using (XmlReader reader = XmlReader.Create(stream))
            {
                System.Xml.Linq.XDocument doc = System.Xml.Linq.XDocument.Load(reader);
                System.Xml.Linq.XElement texture = doc.Root;
                
                var Animations = texture.Element("Animations").Elements("Animation");
                if(Animations != null){
                    foreach (var animation in Animations)
                    {
                        Animation animation1 = new Animation();
                        string name = animation.Attribute("name").Value;
                        double delay = double.Parse(animation.Attribute("delay").Value, System.Globalization.CultureInfo.InvariantCulture);
                        animation1.BaseDelay = TimeSpan.FromSeconds(delay);
                        animation1.Name = name;
                        var regions = animation.Elements("Region");
                        foreach (var region in regions)
                        {
                            int x = int.Parse(region.Attribute("x").Value);
                            int y = int.Parse(region.Attribute("y").Value);
                            int width = int.Parse(region.Attribute("width").Value);
                            int height = int.Parse(region.Attribute("height").Value);
                            animation1.Frames.Add(new TextureRegion(Texture, x, y, width, height));
                        }
                        System.Console.WriteLine($"Added animation {animation1.Name} with {animation1.Frames.Count} frames");
                        AddAnimation(name, animation1);
                    }
                }
            }
            
        }
    }

    public void LoadTextureRegionFromFile(ContentManager content, string FileName){
        string FilePath = Path.Combine(content.RootDirectory, FileName);
        using (Stream stream = TitleContainer.OpenStream(FilePath))
        {
            using (XmlReader reader = XmlReader.Create(stream))
            {
                
            }
        }
    }
}