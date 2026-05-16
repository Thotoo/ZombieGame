

using System.Data;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;

namespace MonoGameLibrary;


public class PlayerController
{
    private AnimatedSprite _animatedSprite;
    private KeyboardInfo _keyboardInfo;
    private Animation walkRight, walkLeft, walkUp, walkDown;
    private Animation idleRight, idleLeft, idleUp, idleDown;

    private int SprintMultiplier = 3;
    public PlayerController(AnimatedSprite animatedSprite, KeyboardInfo keyboardInfo, TextureAtlas textureAtlas)
    {
        _animatedSprite = animatedSprite;
        _animatedSprite.CanCollide = true;
        _keyboardInfo = keyboardInfo;
        walkRight = textureAtlas.Animations["walk-right"];
        walkLeft  = textureAtlas.Animations["walk-left"];
        walkUp    = textureAtlas.Animations["walk-upward"];
        walkDown  = textureAtlas.Animations["walk-forward"];

        idleRight = textureAtlas.Animations["idle-right"];
        idleLeft  = textureAtlas.Animations["idle-left"];
        idleUp    = textureAtlas.Animations["idle-upward"];
        idleDown  = textureAtlas.Animations["idle-forward"];
    }
    public void Update(TextureAtlas textureAtlas)
    {
        Vector2 movement = Vector2.Zero;
        if (_keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.D))
        {
            movement = new Vector2(1, 0);
            _animatedSprite.LookDirection = Direction.Right;
        }
        else if (_keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.A))
        {
            movement = new Vector2(-1, 0);
            _animatedSprite.LookDirection = Direction.Left;
        }
        else if (_keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.W))
        {
            movement = new Vector2(0, -1);
            _animatedSprite.LookDirection = Direction.Up;
        }
        else if (_keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S))
        {
            movement = new Vector2(0, 1);
            _animatedSprite.LookDirection = Direction.Down;
        }
        
        if(_keyboardInfo.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftShift)){
            int speed = _animatedSprite.BaseMovementSpeed * SprintMultiplier;
            if(_animatedSprite.CurrentMovementSpeed != speed){
                _animatedSprite.CurrentMovementSpeed = speed;
                _animatedSprite.CurrentDelay = _animatedSprite.BaseDelay / SprintMultiplier;
            }
        } else {
            if(_animatedSprite.CurrentMovementSpeed != _animatedSprite.BaseMovementSpeed){
                _animatedSprite.CurrentMovementSpeed = _animatedSprite.BaseMovementSpeed;
                _animatedSprite.CurrentDelay = _animatedSprite.BaseDelay;
            }
        }

        _animatedSprite.Velocity = movement;
        if (movement != Vector2.Zero)
        {
            switch (_animatedSprite.LookDirection)
            {
                case Direction.Right:
                    _animatedSprite.Animation = walkRight;
                    break;

                case Direction.Left:
                    _animatedSprite.Animation = walkLeft;
                    break;

                case Direction.Up:
                    _animatedSprite.Animation = walkUp;
                    break;

                case Direction.Down:
                    _animatedSprite.Animation = walkDown;
                    break;
            }
        }
        else
        {
            switch (_animatedSprite.LookDirection)
            {
                case Direction.Right:
                    _animatedSprite.Animation = idleRight;
                    break;

                case Direction.Left:
                    _animatedSprite.Animation = idleLeft;
                    break;

                case Direction.Up:
                    _animatedSprite.Animation = idleUp;
                    break;

                case Direction.Down:
                    _animatedSprite.Animation = idleDown;
                    break;
            }
        }
    }
}