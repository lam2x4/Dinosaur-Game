using UnityEngine;

public class ParallaxMenu : MonoBehaviour
{
    private Material material;
    [SerializeField]
    private float parallaxFactor = 0.01f;
    private float offset;

    // Start is called once before the first execution of Update after
    void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        ParallaxScroll();
    }

    private void ParallaxScroll()
    {
       
        offset += Time.deltaTime * 0.1f;
        material.SetTextureOffset("_MainTex", Vector2.right * offset);
    }
}
