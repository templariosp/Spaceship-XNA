using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Spaceship
{
    public class Ship
    {
        public int speed = 180;
        public Vector2 position = new Vector2(100, 100);

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            KeyboardState keyState = Keyboard.GetState();

            if (keyState.IsKeyDown(Keys.Right))
                position.X += speed * deltaTime;

            if (keyState.IsKeyDown(Keys.Left))
                position.X -= speed * deltaTime;

            if (keyState.IsKeyDown(Keys.Down))
                position.Y += speed * deltaTime;

            if (keyState.IsKeyDown(Keys.Up))
                position.Y -= speed * deltaTime;
        }
    }
}
