using UnityEngine;

public class WorldToScreen : MonoBehaviour
{
    void Update()
    {
        if (Camera.main != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
            Debug.Log("Screen Pos: " + screenPos);
        }
    }
}