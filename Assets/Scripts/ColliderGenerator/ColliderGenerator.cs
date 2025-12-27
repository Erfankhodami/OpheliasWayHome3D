using UnityEngine;

public class ColliderGenerator : MonoBehaviour
{
    void Start()
        {
            MeshFilter[] meshes = GetComponentsInChildren<MeshFilter>();
    
            foreach (MeshFilter mf in meshes)
            {
                if (!mf.gameObject.GetComponent<Collider>())
                {
                    BoxCollider col = mf.gameObject.AddComponent<BoxCollider>();
                    col.center = mf.sharedMesh.bounds.center;
                    col.size = mf.sharedMesh.bounds.size;
                }
            }
        }
}
