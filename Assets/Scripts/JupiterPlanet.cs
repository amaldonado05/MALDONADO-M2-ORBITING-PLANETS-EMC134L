using UnityEngine;

public class JupiterPlanet : CelestialBody
{
    void Start()
    {
        bodyName = "Jupiter";
        mass = 1898f;
        gravityStrength = 24.8f;
        ShowInfo();
    }
}