using UnityEngine;

// Slides a material's texture so arrows on a boost pad seem to move.
public class ScrollTexture : MonoBehaviour
{
    public Vector2 speed = new Vector2(0f, -0.8f);
    Material mat;

    void Start() { mat = GetComponent<Renderer>().material; }

    void Update()
    {
        if (mat == null) return;
        Vector2 o = mat.GetTextureOffset("_BaseMap") + speed * Time.deltaTime;
        mat.SetTextureOffset("_BaseMap", o);
        mat.SetTextureOffset("_EmissionMap", o);
    }
}
