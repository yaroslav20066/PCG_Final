using UnityEngine;

namespace PCG.Mazes
{
    public class MazeTrap : MonoBehaviour
    {
        const float Period = 4.5f;
        const float WarnAt = 2.45f;
        const float StrikeAt = 3.55f;
        SpriteRenderer marker;
        Sprite idle, active;
        float offset;
        float Phase => (Time.timeSinceLevelLoad + offset) % Period;

        public void Configure(SpriteRenderer renderer, Sprite idleSprite, Sprite activeSprite, float phaseOffset)
        {
            marker = renderer;
            idle = idleSprite;
            active = activeSprite;
            offset = phaseOffset;
            marker.sprite = idle;
        }

        void Update()
        {
            if (Items_player.Current.Finished) return;
            float t = Phase;
            marker.sprite = t >= StrikeAt ? active : idle;
            marker.color = t >= WarnAt && t < StrikeAt
                ? Color.Lerp(Color.white, new Color(1f, .50f, .13f), Mathf.PingPong((t - WarnAt) * 5, 1))
                : Color.white;
        }

        void OnTriggerEnter2D(Collider2D other) => CheckContact(other);
        void OnTriggerStay2D(Collider2D other) => CheckContact(other);

        void CheckContact(Collider2D other)
        {
            if (Phase >= StrikeAt && other.CompareTag("Player")) Items_player.Current.Lose();
        }
    }
}
