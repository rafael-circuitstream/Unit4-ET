using UnityEngine;

public class TileConnection : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    public float distanceBetween;
    public void LinkConnection(GridTile a, GridTile b)
    {
        lineRenderer.SetPosition(0, a.transform.position + new Vector3(0, 0.1f, 0));
        lineRenderer.SetPosition(1, b.transform.position + new Vector3(0, 0.1f, 0));

        distanceBetween = Vector3.Distance(a.transform.position, b.transform.position);

        a.connectedTiles.Add(b);
        b.connectedTiles.Add(a);

        a.ConnectionAndDistance.Add(b, distanceBetween);
        b.ConnectionAndDistance.Add(a, distanceBetween);
    }
}
