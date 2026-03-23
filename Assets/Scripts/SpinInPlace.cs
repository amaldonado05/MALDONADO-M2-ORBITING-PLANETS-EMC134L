using UnityEngine;

public class SpinInPlace : MonoBehaviour
{
    public Vector3 spinDirection = new Vector3(0f, 1f, 0f);
    public float spinSpeed = 20f;

    void Update()
    {
        transform.Rotate(spinDirection * spinSpeed * Time.deltaTime);
    }
}