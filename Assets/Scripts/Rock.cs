using UnityEngine;

/// <summary>
/// A rock hidden in the fog. It carries a looping 3D "waves crashing" sound
/// so the player can hear danger before hitting it.
/// </summary>
public class Rock : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponent<BoatController>() != null)
            FogbellGame.Instance?.HitRock();
    }
}
