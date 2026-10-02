using UnityEngine;

public class WorldPerformance : MonoBehaviour
{
    [SerializeField] float maxDistance = 95f;

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (!cam) return;

        Vector3 cameraPosition = cam.transform.position;
        Transform[] children = GetComponentsInChildren<Transform>(true);

        for (int i = 1; i < children.Length; i++)
        {
            Transform t = children[i];
            if (!t || !t.gameObject.activeSelf) continue;

            float distanceSqr = (t.position - cameraPosition).sqrMagnitude;
            if (distanceSqr > maxDistance * maxDistance)
            {
                Renderer r = t.GetComponent<Renderer>();
                if (r && !r.isPartOfStaticBatch) r.enabled = false;
            }
            else
            {
                Renderer r = t.GetComponent<Renderer>();
                if (r && !r.isPartOfStaticBatch) r.enabled = true;
            }
        }
    }
}
