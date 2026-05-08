using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Spaceship
{
    public class Ship
    {
        public static Vector2 DEFAULT_POSITION = new Vector2(640, 360);

        public int speed = 180;
        public int radius = 30;
        public Vector2 position = DEFAULT_POSITION;

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            KeyboardState keyState = Keyboard.GetState();

            if (keyState.IsKeyDown(Keys.Right) && position.X < 1280)
                position.X += speed * deltaTime;

            if (keyState.IsKeyDown(Keys.Left) && position.X > 0)
                position.X -= speed * deltaTime;

            if (keyState.IsKeyDown(Keys.Down) && position.Y < 720)
                position.Y += speed * deltaTime;

            if (keyState.IsKeyDown(Keys.Up) && position.Y > 0)
                position.Y -= speed * deltaTime;
        }
    }
}
