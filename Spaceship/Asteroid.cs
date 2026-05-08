using Microsoft.Xna.Framework;
using System;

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
            Random random = new Random();
            position = new Vector2(1380, random.Next(0, 721));
        }

        public void Update(GameTime gameTime)
        { 
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            position.X -= speed * deltaTime;
        }
    }
}
