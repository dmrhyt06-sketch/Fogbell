using UnityEngine;

/// <summary>
/// Game state: hull damage from rocks, win/lose, and the lighthouse foghorn
/// that tells the player where the harbour is.
/// </summary>
public class FogbellGame : MonoBehaviour
{
    public static FogbellGame Instance { get; private set; }

    public int maxHull = 3;
    public AudioSource hullHitSource;   // wood crack on collision
    public AudioSource winSource;       // harbour arrival stinger
    public AudioSource loseSource;      // boat sinking

    int hull;
    bool gameOver;

    void Awake()
    {
        Instance = this;
        hull = maxHull;
    }

    public void HitRock()
    {
        if (gameOver) return;
        hull--;
        if (hullHitSource != null) hullHitSource.Play();
        if (hull <= 0) Lose();
    }

    public void Win()
    {
        if (gameOver) return;
        gameOver = true;
        if (winSource != null) winSource.Play();
        Debug.Log("Fogbell: reached the harbour!");
    }

    void Lose()
    {
        gameOver = true;
        if (loseSource != null) loseSource.Play();
        Debug.Log("Fogbell: the boat sank.");
    }
}
