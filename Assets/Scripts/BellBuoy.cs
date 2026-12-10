using UnityEngine;

/// <summary>
/// A buoy in the fog that rings its bell every few seconds as a 3D sound.
/// Each buoy has its own pitch so the player can tell them apart by ear.
/// When the boat reaches the active buoy, a confirmation chime plays and
/// the next buoy in the route starts ringing.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BellBuoy : MonoBehaviour
{
    public AudioClip bellClip;
    public AudioClip reachedChime;
    [Range(0.5f, 2f)] public float bellPitch = 1f;
    public float ringInterval = 3f;
    public BellBuoy nextBuoy;
    public bool isActive;

    AudioSource source;
    float timer;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.spatialBlend = 1f;               // fully 3D
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = 3f;
        source.maxDistance = 80f;
        source.playOnAwake = false;
    }

    void Update()
    {
        if (!isActive || bellClip == null) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            // tiny random variation keeps the bell from sounding robotic
            source.pitch = bellPitch * Random.Range(0.97f, 1.03f);
            source.PlayOneShot(bellClip);
            timer = ringInterval;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isActive || other.GetComponent<BoatController>() == null) return;

        isActive = false;
        if (reachedChime != null) AudioSource.PlayClipAtPoint(reachedChime, transform.position);

        if (nextBuoy != null) nextBuoy.isActive = true;
        else FogbellGame.Instance?.Win();
    }
}
