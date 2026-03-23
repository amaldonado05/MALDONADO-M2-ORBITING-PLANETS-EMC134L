using UnityEngine;

public abstract class CelestialBody : MonoBehaviour
{
    public string bodyName;
    public float mass;
    public float gravityStrength;

    public virtual void ShowInfo()
    {
        Debug.Log("Name: " + bodyName + " | Mass: " + mass + " | Gravity: " + gravityStrength);
    }
}