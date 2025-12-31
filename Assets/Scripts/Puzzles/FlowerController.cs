using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SkinnedMeshRenderer))]
public class FlowerController : MonoBehaviour
{
    [SerializeField] private float duration = 1.0f;

    private SkinnedMeshRenderer m_MeshRenderer;

    private void Awake()
    {
        m_MeshRenderer = GetComponent<SkinnedMeshRenderer>();
    }

    public void SeedToFlower()
    {

        StartCoroutine(C_SeedToFlower());
    }
    public bool IsFlowerActive()
    {
        return m_MeshRenderer.GetBlendShapeWeight(0) == 100;
    }
    private IEnumerator C_SeedToFlower()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float blendValue = Mathf.Lerp(0f, 100f, t);

            m_MeshRenderer.SetBlendShapeWeight(0, blendValue);

            yield return null;
        }

        
        m_MeshRenderer.SetBlendShapeWeight(0, 100f);
    }
}
