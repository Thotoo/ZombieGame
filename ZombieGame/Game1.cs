using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;

namespace ZombieGame;

public class Game1 : Core
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private TextureAtlas playerAtlas;
    private KeyboardInfo keyboardInfo;
    private MouseInfo mouseInfo;
    private Map _map;
    private List<AnimatedSprite> inWorldSprites = new List<AnimatedSprite>();
    public Game1() : base("Zombie Game", 1920, 1080, false)
    {
        _map = new Map(Content, "World.xml");
        Texture2D PlayerSheet = Content.Load<Texture2D>("SpriteSheets/Sheet");
        Texture2D hands = Content.Load<Texture2D>("SpriteSheets/Hands");
        playerAtlas = new TextureAtlas(PlayerSheet);
        playerAtlas.LoadAnimationsFromFile(Content, "Animations.xml");

        keyboardInfo = new KeyboardInfo();
        mouseInfo = new MouseInfo();
        Player player = new Player(keyboardInfo, playerAtlas, hands, mouseInfo, _map);
        inWorldSprites.Add(player);

    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {


        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        keyboardInfo.Update();
        mouseInfo.Update();
        foreach (AnimatedSprite animatedSprite in inWorldSprites)
        {
            animatedSprite.Update(gameTime);
        }
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        SpriteBatch.Begin(
            sortMode: SpriteSortMode.FrontToBack,
            samplerState: SamplerState.PointClamp,
            transformMatrix: Camera2D.GetViewMatrix()
        );
        
        foreach (AnimatedSprite animatedSprite in inWorldSprites)
        {
            animatedSprite.Draw(SpriteBatch);
        }

        _map.Draw(SpriteBatch);
        SpriteBatch.End();
        base.Draw(gameTime);
    }
}
