using System.Collections.Generic;
using UnityEngine;

public class CarAI : MonoBehaviour
{
    [SerializeField] private Transform nodeToGo;
    [SerializeField] private float speed;

    public GridTile currentNodeAt;
    [SerializeField] private GridTile destination;

    [SerializeField] private List<GridTile> pathFound = new List<GridTile>();

    private DijkstraAlgorithm dijkstra;

    private void Start()
    {
        dijkstra = FindAnyObjectByType<DijkstraAlgorithm>();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(1))
        {
            RaycastHit hitInfo;

            if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hitInfo))
            {
                GridTile tileComponent = hitInfo.collider.GetComponent<GridTile>();
                if (tileComponent && tileComponent.occupied)
                {
                    destination = tileComponent;

                    dijkstra.CalculatePath(currentNodeAt, tileComponent);
                    
                    pathFound = dijkstra.PathOfCities;
                
                }

            }
        }




        if (pathFound.Count > 0)
        {
            nodeToGo = pathFound[0].transform;

            if(Vector3.Distance(transform.position, nodeToGo.position) > 0.1f )
            {
                Vector3 directionToNodeToGo = nodeToGo.position - transform.position;

                transform.forward = directionToNodeToGo.normalized;

                transform.position += directionToNodeToGo.normalized * Time.deltaTime * speed;
            }
            else
            {
                currentNodeAt = pathFound[0];
                pathFound.RemoveAt(0);
            }

        }
    }
}
