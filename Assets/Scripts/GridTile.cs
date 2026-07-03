using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class GridTile : MonoBehaviour
{
    public bool occupied;
    
    public List<GridTile> connectedTiles = new List<GridTile>();
    [SerializeField] private float connectionRange;
    [SerializeField] private TileConnection connectionPrefab;
    [SerializeField] private TextMeshPro tileNameText;

    private string[] cityNames = {"Toronto", "Montreal", "Ottawa", "Vancouver", "Calgary", "Edmonton", "Quebec City" };

    public Dictionary<GridTile, float> ConnectionAndDistance = new Dictionary<GridTile, float>();

    public CityData cityData;
    public Vector2 coordinates;

    private void OnMouseDown()
    {

        //Debug.Log("testing");
        //FindAnyObjectByType<GridCreator>().SpawnHouseOnTile(this);
    }

    public void LoadHouse(GameObject house)
    {
        if (!occupied)
        {
            GameObject clonedHouse = Instantiate(house);

            clonedHouse.transform.parent = transform;
            clonedHouse.transform.localPosition = Vector3.zero;
            //clonedHouse.name = clonedHouse.name.Replace("(Clone)", "");

            tileNameText.gameObject.SetActive(true);

            tileNameText.text = cityData.cityName;

            gameObject.name = tileNameText.text;

            cityData.cityName = gameObject.name;

            occupied = true;

            BuildConnections();
        }
    }
    public void SpawnHouse(GameObject house)
    {
        if(!occupied)
        {
            cityData = new CityData();

            //gameObject.name = house.name;

            GameObject clonedHouse = Instantiate(house);

            clonedHouse.transform.parent = transform;
            clonedHouse.transform.localPosition = Vector3.zero;
            //clonedHouse.name = clonedHouse.name.Replace("(Clone)", "");
            
            tileNameText.gameObject.SetActive(true);

            tileNameText.text = cityNames[Random.Range(0, cityNames.Length)] + Random.Range(0, 100);

            gameObject.name = tileNameText.text;

            cityData.cityName = gameObject.name;

            occupied = true;
            cityData.cityLocation = coordinates;

            BuildConnections();
        }

    }

    private void BuildConnections()
    {
        Collider[] allFoundColliders = Physics.OverlapSphere(transform.position, connectionRange);

        foreach(Collider colliderFound in allFoundColliders)
        {
            GridTile tileFound = colliderFound.GetComponent<GridTile>();
            
            if(tileFound != null && tileFound != this && tileFound.occupied )
            {
                
                Instantiate(connectionPrefab).LinkConnection(this, tileFound);


                //ConnectToTile(tileFound);
            }

        }
    }

    //public void ConnectToTile(GridTile newConnection)
    //{
    //    if (!connectedTiles.Contains(newConnection))
    //    {
    //        connectedTiles.Add(newConnection);
    //        newConnection.ConnectToTile(this);
    //    }

    //}

}
