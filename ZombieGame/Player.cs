using System.Net.Mime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;

namespace ZombieGame;


public class Player : AnimatedSprite
{
    private KeyboardInfo keyboardInfo;
    private Animation walkRight, walkLeft, walkUp, walkDown;
    private Animation idleRight, idleLeft, idleUp, idleDown;
    private MouseInfo mouseInfo;
    private Sprite Hands;
    private const int HANDS_DISTANCE = 5;
    public Player(KeyboardInfo _keyboardInfo, TextureAtlas playerAtlas, Texture2D handsTexture, MouseInfo _mouseInfo, Map _map)
    {
        Position = new Vector2(10, 10);
        keyboardInfo = _keyboardInfo;
        map = _map;
        idleDown = playerAtlas.Animations["character_down_idle_no-hands"];
        idleLeft = playerAtlas.Animations["character_left_idle_no-hands"];
        idleRight = playerAtlas.Animations["character_right_idle_no-hands"];
        idleUp = playerAtlas.Animations["character_up_idle_no-hands"];

        walkRight = playerAtlas.Animations["character_right_walk_no-hands"];
        walkDown = playerAtlas.Animations["character_down_walk_no-hands"];
        walkUp = playerAtlas.Animations["character_up_walk_no-hands"];
        walkLeft = playerAtlas.Animations["character_left_walk_no-hands"];
        Animation = idleDown;
        LookDirection = Direction.Down;
        LayerDepth = 0f;
        Hands = new Sprite(new TextureRegion(handsTexture, 0, 0, handsTexture.Width, handsTexture.Height)); 
        CanCollide = true;
        Hands.LayerDepth = 0.5f;
        mouseInfo = _mouseInfo;
        LayerDepth = 0.5f;
        CenterOrigin();
        Hands.CenterOrigin();
    }

    public override void Update(GameTime gameTime)
    {
        Vector2 movement = Vector2.Zero;
        if (keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.A))
        {
            movement = new Vector2(-1, 0);
            LookDirection = Direction.Left;
        }
        else if (keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.W))
        {
            movement = new Vector2(0, -1);
            LookDirection = Direction.Up;
        }
        else if (keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S))
        {
            movement = new Vector2(0, 1);
            LookDirection = Direction.Down;
        }
        else if (keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.D))
        {
            movement = new Vector2(1, 0);
            LookDirection = Direction.Right;
        }
        Velocity = movement;
        if (movement == Vector2.Zero)
        {
            switch (LookDirection)
            {
                case Direction.Down:
                    Animation = idleDown;
                    break;
                case Direction.Left:
                    Animation = idleLeft;
                    break;
                case Direction.Up:
                    Animation = idleUp;
                    break;
                case Direction.Right:
                    Animation = idleRight;
                    break;
            }
        }
        else
        {
            switch (LookDirection)
            {
                case Direction.Down:
                    Animation = walkDown;
                    break;
                case Direction.Left:
                    Animation = walkLeft;
                    break;
                case Direction.Up:
                    Animation = walkUp;
                    break;
                case Direction.Right:
                    Animation = walkRight;
                    break;
            }
        }
        HandleHands();
        base.Update(gameTime);
    }

    private void HandleHands()
    {
        Vector2 mousePosition = new Vector2(mouseInfo.X, mouseInfo.Y);

        Vector2 direction = mouseInfo.WorldPosition - Position;

        if (direction != Vector2.Zero)
            direction.Normalize();

        Hands.Position = Position + direction * HANDS_DISTANCE;

    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        Hands.Draw(spriteBatch);
        base.Draw(spriteBatch);
    }
}