using UnityEngine;

public class EarthPlanet : CelestialBody
{
    void Start()
    {
        bodyName = "Earth";
        mass = 5.97f;
        gravityStrength = 9.8f;
        ShowInfo();
    }
}