
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;




public class Sprite
{

    public TextureRegion Region { get; set; }
    public Vector2 Position;
    public Vector2 PreviousPosition;
    public Color Color { get; set; } = Color.White;
    public float Rotation { get; set; } = 0.0f;
    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Origin { get; set; } = Vector2.Zero;
    public SpriteEffects Effects { get; set; } = SpriteEffects.None;
    public float LayerDepth { get; set; }
    public float Width => Region.Width;
    public float Height => Region.Height;
    public Vector2 Velocity = Vector2.Zero;
    public int BaseMovementSpeed = 1;
    public int CurrentMovementSpeed = 1;
    public int BoundsPadding = 0;
    public Direction LookDirection { get; set; } = Direction.Down;
    public bool CanCollide = false;
    public Map map;
    public Sprite() { }
    public Sprite(TextureRegion region)
    {
        Region = region;
    }
    public void CenterOrigin()
    {
        Origin = new Vector2(Region.Width, Region.Height) * 0.5f;
    }
    public virtual void Draw(SpriteBatch spriteBatch)
    {
        Region.Draw(spriteBatch, Position, Color, Rotation, Origin, Scale, Effects, LayerDepth);
    }

    public virtual void Update(GameTime gameTime)
    {
        
        Vector2 newPosition = Position + Velocity * CurrentMovementSpeed;
        if (CanCollide)
        {
            if(map == null){
                throw new System.Exception("you need to set the map when use collision");
            }
            Rectangle newBounds = new Rectangle(
            (int)newPosition.X,
            (int)newPosition.Y,
            (int)Width,
            (int)Height);
            bool collided = false;

            foreach (var bound in map.Colliders)
            {
                if (bound.Intersects(newBounds))
                {
                    collided = true;
                    break;
                }
            }
            if (!collided)
            {
                PreviousPosition = Position;
                Position = newPosition;
            }
        }
        else
        {
            Position = newPosition;
        }
    }

    public Vector2 WorldOrigin => Position * 0.5f;
}