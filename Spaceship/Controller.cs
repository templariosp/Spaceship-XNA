using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Spaceship
{
    public class Controller
    {
        public bool inGame = false;
        public int nextSpeed = 240;
        public double timer = 2;
        public double maxTime = 2;
        public double totalTime = 0;
        public List<Asteroid> asteroids = new List<Asteroid>();

        public void Update(GameTime gameTime)
        {
            if (inGame)
            {
                timer -= gameTime.ElapsedGameTime.TotalSeconds;
                totalTime += gameTime.ElapsedGameTime.TotalSeconds;
            }
            else
            { 
                KeyboardState keyboardState = Keyboard.GetState();

                if (keyboardState.IsKeyDown(Keys.Enter))
                {
                    inGame = true;
                    totalTime = 0;
                    timer = 2;
                    maxTime = 2;
                    nextSpeed = 240;
                }
            }

            if (timer <= 0)
            {
                asteroids.Add(new Asteroid(nextSpeed));
                timer = maxTime;

                if (maxTime > 0.5f)
                    maxTime -= 0.1;

                if (nextSpeed < 720)
                    nextSpeed += 4;
            }
        }
    }
}
