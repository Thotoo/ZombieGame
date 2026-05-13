using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using ZombieGame;

namespace MonoGameLibrary.Input;

public class MouseInfo
{
    public MouseInfo()
    {
        PreviousState = new MouseState();
        CurrentState = Mouse.GetState();
    }

    /// <summary>
    /// The state of mouse input during the previous update cycle.
    /// </summary>
    public MouseState PreviousState { get; private set; }

    /// <summary>
    /// The state of mouse input during the current update cycle.
    /// </summary>
    public MouseState CurrentState { get; private set; }
    /// <summary>
    /// Gets or Sets the current position of the mouse cursor in screen space.
    /// </summary>
    public Point Position
    {
        get => CurrentState.Position;
    }

    public Vector2 WorldPosition
    {
        get => Vector2.Transform(new Vector2(X, Y),Matrix.Invert(Camera2D.GetViewMatrix()));
    }

    /// <summary>
    /// Gets or Sets the current x-coordinate position of the mouse cursor in screen space.
    /// </summary>
    public int X
    {
        get => CurrentState.X;
    }

    /// <summary>
    /// Gets or Sets the current y-coordinate position of the mouse cursor in screen space.
    /// </summary>
    public int Y
    {
        get => CurrentState.Y;
    }
    public Point PositionDelta => CurrentState.Position - PreviousState.Position;

    /// <summary>
    /// Gets the difference in the mouse cursor x-position between the previous and current frame.
    /// </summary>
    public int XDelta => CurrentState.X - PreviousState.X;

    /// <summary>
    /// Gets the difference in the mouse cursor y-position between the previous and current frame.
    /// </summary>
    public int YDelta => CurrentState.Y - PreviousState.Y;

    /// <summary>
    /// Gets a value that indicates if the mouse cursor moved between the previous and current frames.
    /// </summary>
    public bool WasMoved => PositionDelta != Point.Zero;
    public void Update()
    {
        PreviousState = CurrentState;
        CurrentState = Mouse.GetState();
    }
}
