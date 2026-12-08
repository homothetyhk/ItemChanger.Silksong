using UnityEngine;

namespace ItemChanger.Silksong.Extensions;

public static class Tk2dExtensions
{
    extension(tk2dSpriteAnimator self)
    {
        public void ShowLastFrame(string clip)
        {
            tk2dSpriteAnimationFrame frame = self.GetClipByName(clip).frames[^1];
            self.Stop();
            tk2dBaseSprite sprite = self.GetComponent<tk2dBaseSprite>();
            sprite.SetSprite(frame.spriteCollection, frame.spriteId);
            sprite.color = Color.white;
            self.GetComponent<MeshRenderer>().enabled = true;
        }
    }
}
