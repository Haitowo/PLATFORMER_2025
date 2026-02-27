using Com.IsartDigital.RainbowRage.Manager;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class RockBall : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private EventReference _BallSFX;

    private EventInstance _BallInstance;

    private SoundManager _SoundManager => SoundManager.Instance;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static; // frozen until event
    }

    public void StartRolling()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        // optional: give it a small nudge if the slope alone isn't enough
        rb.AddForce(new Vector2(100f, 0f), ForceMode2D.Impulse);
        _BallInstance = _SoundManager.PlaySound(_BallSFX, transform.position);
    }
}