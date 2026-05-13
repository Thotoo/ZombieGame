
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary.Graphics;


public class AnimatedSprite : Sprite
{
    private int _currentFrame;
    private TimeSpan _elapsed;
    private Animation _animation;
    public TimeSpan CurrentDelay { get; set; }
    public TimeSpan BaseDelay;
    public Animation Animation
    {
        get => _animation;
        set
        {
            if (_animation == value)
                return;
            _animation = value;
            Region = _animation.Frames[0];
            _currentFrame = 0;
            BaseDelay = _animation.BaseDelay;
            CurrentDelay = _animation.BaseDelay; // help
        }
    }
    public AnimatedSprite() { }
    public AnimatedSprite(Animation animation)
    {
        Animation = animation;
    }

    public virtual void Update(GameTime gameTime)
    {
        _elapsed += gameTime.ElapsedGameTime;

        if (_elapsed >= CurrentDelay)
        {
            _elapsed -= CurrentDelay;
            _currentFrame++;

            if (_currentFrame >= _animation.Frames.Count)
            {
                _currentFrame = 0;
            }

        }
        Region = Animation.Frames[_currentFrame];
        Vector2 newPosition = Position + Velocity * CurrentMovementSpeed;
        Position = newPosition;
        return;

        // Rectangle newBounds = new Rectangle(
        //     (int)newPosition.X + BoundsPadding,
        //     (int)newPosition.Y + BoundsPadding,
        //     (int)Width - BoundsPadding * 2,
        //     (int)Height - BoundsPadding * 2
        // );

        // bool collided = false;

        // foreach (var bound in bounds)
        // {
        //     if (bound.Intersects(newBounds))
        //     {
        //         collided = true;
        //         System.Console.WriteLine("banaan");
        //         break;
        //     }
        // }

        // if (!collided)
        // {
        //     PreviousPosition = Position;
        //     Position = newPosition;
        // }

    }
}