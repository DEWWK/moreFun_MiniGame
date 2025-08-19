using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleGlitch : PoolObject
{
    // public Transform target { get; private set; }
    public string GlitchCenter = "_Center";
    public string GlitchRadius = "_Radius";
    public string GlitchSeed = "_Seed";
    public string GlitchMaxRadius = "_MaxRadius";
    
    [Header("Settings")]
    public float scaleSpeed = 3f;
    public Vector2 offsetRange = new Vector2(-1f, 1f);
    public Vector2 radiusRange = new Vector2(-2f, -0.5f);
    public Vector2 maxRadiusRange = new Vector2(4f, 6f);
    public Vector2 seedRange = new Vector2(0f, 100f);

    private Renderer rend;
    private MaterialPropertyBlock mpb;
    public float radius = 0f;
    public float maxRadius = 5f;
    private int seed;
    private Vector2 offset;

    void Awake()
    {
        // target = GameObject.FindWithTag("Pacman").transform;
        rend = GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
    }

    public override void OnSpawn()
    {
        offset = new Vector2(
            Random.Range(offsetRange.x, offsetRange.y),
            Random.Range(offsetRange.x, offsetRange.y)
        );
        seed = Mathf.RoundToInt(Random.Range(seedRange.x, seedRange.y));
        radius = Random.Range(radiusRange.x, radiusRange.y);
        maxRadius = Random.Range(maxRadiusRange.x, maxRadiusRange.y);

        Vector3 pos = transform.position + new Vector3(offset.x, 0, offset.y);
        rend.GetPropertyBlock(mpb);
        mpb.SetVector(GlitchCenter, new Vector4(pos.x, 0, pos.z, 0));
        mpb.SetFloat(GlitchRadius, radius); 
        mpb.SetFloat(GlitchMaxRadius, maxRadius);
        mpb.SetFloat(GlitchSeed, seed);
        rend.SetPropertyBlock(mpb);
        
        // StopAllCoroutines();
        StartCoroutine(ExpandRadius());

        StartCoroutine(returnAfterTime());
    }

    private IEnumerator ExpandRadius()
    {   
        // Debug.Log("scale circle !");
        while (radius < maxRadius)
        {
            radius += scaleSpeed * Time.deltaTime;
            rend.GetPropertyBlock(mpb);
            mpb.SetFloat(GlitchRadius, radius);
            rend.SetPropertyBlock(mpb);

            yield return null;
        }
        
        rend.GetPropertyBlock(mpb);
        mpb.SetFloat(GlitchRadius, radius);
        rend.SetPropertyBlock(mpb);
    }
    
    private IEnumerator returnAfterTime()
    {
        yield return new WaitForSeconds(5f);
        PoolManager.Instance.Return(this);
    }
}
