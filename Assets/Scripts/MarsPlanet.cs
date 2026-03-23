using UnityEngine;

public class MarsPlanet : CelestialBody
{
    void Start()
    {
        bodyName = "Mars";
        mass = 0.64f;
        gravityStrength = 3.7f;
        ShowInfo();
    }
}