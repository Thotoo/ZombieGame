
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace MonoGameLibrary.Graphics;

public static class SpriteAtlas{
    public static Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
    public static Dictionary<string, AnimatedSprite> AnimatedSprites = new Dictionary<string, AnimatedSprite>();
    public static void LoadFromFile(ContentManager content, string FileName, TextureAtlas textureAtlas){
        string FilePath = Path.Combine(content.RootDirectory, FileName);
        using (Stream stream = TitleContainer.OpenStream(FilePath))
        {
            using (XmlReader reader = XmlReader.Create(stream)){
                System.Xml.Linq.XDocument doc = System.Xml.Linq.XDocument.Load(reader);
                System.Xml.Linq.XElement _content = doc.Root;
                var animatedSprites = _content.Element("AnimatedSprites").Elements("AnimatedSprite");
                if(animatedSprites != null){
                    foreach(var AnimatedSprite in animatedSprites){
                        AnimatedSprite animatedSprite1 = new AnimatedSprite();
                        string defaultAnimation = AnimatedSprite.Attribute("default").Value;
                        string name = AnimatedSprite.Attribute("name").Value;
                        int x = int.Parse(AnimatedSprite.Attribute("x").Value);
                        int y = int.Parse(AnimatedSprite.Attribute("y").Value);
                        int scale = int.Parse(AnimatedSprite.Attribute("scale").Value);
                        int speed = int.Parse(AnimatedSprite.Attribute("speed").Value);
                        int boundsPadding = int.Parse(AnimatedSprite.Attribute("boundsPadding").Value);
                        if(textureAtlas.Animations.ContainsKey(defaultAnimation)){
                            animatedSprite1.Animation = textureAtlas.Animations[defaultAnimation];
                            animatedSprite1.Position = new Vector2(x, y);
                            animatedSprite1.BoundsPadding = boundsPadding;
                            animatedSprite1.Scale = new Vector2(scale, scale);
                            animatedSprite1.BaseMovementSpeed = speed;
                            AnimatedSprites.Add(name, animatedSprite1);
                            System.Console.WriteLine($"added {name} as Animated Sprite");
                        } else {
                            System.Console.WriteLine("Animation doesn't exist (yet)");
                        }
                    }
                }
            }
        }
    }
}