using Microsoft.Xna.Framework;

namespace Spaceship
{
    public class Asteroid
    {
        public int speed;
        public int radius = 59;
        public Vector2 position = new Vector2(600, 300);

        public Asteroid(int newSpeeed)
        {
            speed = newSpeeed;
        }

        public void Update(GameTime gameTime)
        { 
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            position.X -= speed * deltaTime;
        }
    }
}
