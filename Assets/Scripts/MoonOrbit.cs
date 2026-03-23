using UnityEngine;

public class MoonOrbit : MonoBehaviour
{
    public Transform planet;
    public float orbitSpeed = 80f;
    public float orbitDistance = 2f;

    private float angle = 0f;

    void Update()
    {
        if (planet == null) return;

        angle += orbitSpeed * Time.deltaTime;

        float x = Mathf.Cos(angle * Mathf.Deg2Rad) * orbitDistance;
        float z = Mathf.Sin(angle * Mathf.Deg2Rad) * orbitDistance;

        transform.position = planet.position + new Vector3(x, 0, z);
    }
}