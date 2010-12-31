using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SprMario
{
    public class ActorSprite
    {
        private readonly Texture2D texture;

        public Vector2 Position { get; set; }

        public ActorSprite(Texture2D texture)
        {
            this.texture = texture;
        }

        public void Draw(SpriteBatch sprite)
        {
            sprite.Draw(texture, Position, Color.White);
        }
    }
}