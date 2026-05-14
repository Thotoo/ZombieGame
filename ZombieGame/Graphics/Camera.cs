using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ZombieGame;

public static class Camera2D
{
    public static Vector2 Position = new Vector2(0,0);
    public static float Zoom = 5f;

    public static Matrix GetViewMatrix()
    {
        return Matrix.CreateTranslation(
            new Vector3(-Position, 0f)) * Matrix.CreateScale(Zoom, Zoom, 1f);
    }
    public static Rectangle GetVisibleArea(Viewport viewport)
    {
        int width = (int)(viewport.Width / Zoom);
        int height = (int)(viewport.Height / Zoom);

        return new Rectangle(
            (int)(Position.X - width / 2),
            (int)(Position.Y - height / 2),
            width,
            height
        );
    }
}