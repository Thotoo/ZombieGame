using Microsoft.Xna.Framework;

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
}