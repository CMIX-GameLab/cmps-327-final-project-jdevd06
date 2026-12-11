using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class AlphaButtonFix : MonoBehaviour
{
    [Range(0f, 1f)]
    public float alphaThreshold = 0.1f;

    void Start()
    {
        // Ignores raycasts on pixels with an alpha value below the threshold
        GetComponent<Image>().alphaHitTestMinimumThreshold = alphaThreshold;
    }
}
