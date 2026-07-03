using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DijkstraAlgorithm : MonoBehaviour
{
    public Dictionary<GridTile, float> TownAndDistanceTo = new Dictionary<GridTile, float>();
    public Dictionary<GridTile, GridTile> TownAndPreviousTownToGo = new Dictionary<GridTile, GridTile>();

    public List<GridTile> UnvisitedCities = new List<GridTile>();

    public List<GridTile> PathOfCities = new List<GridTile>();

    GridCreator gridCreator;

    private void Start()
    {
        gridCreator = GetComponent<GridCreator>();
    }

    public void CalculatePath(GridTile origin, GridTile destination)
    {
        UnvisitedCities.Clear();
        TownAndDistanceTo.Clear();
        TownAndPreviousTownToGo.Clear();
        PathOfCities.Clear();

        List<GridTile> allTiles = gridCreator.occupiedTiles;

        foreach(GridTile tile in allTiles)
        {

            if(tile == origin)
            {
                TownAndDistanceTo.Add(tile, 0); //Initialize distance as 0 to origin
            }
            else
            {
                TownAndDistanceTo.Add(tile, Mathf.Infinity); //Initialize distance as "UNKNOWN"/"Infinity" to other cities
                
            }

            UnvisitedCities.Add(tile); //Set city as unvisited
            TownAndPreviousTownToGo.Add(tile, null); //Register city in the second spreadsheet

        }

        while(UnvisitedCities.Count > 0)
        {
            GridTile tileWithLowestDistance = GetCityWithLowestDistanceOnRecord(); //Super Mario stepping into the city and checking its connections

            foreach (GridTile connectedTile in tileWithLowestDistance.connectedTiles)  //cities connected to the city we are visiting
            {
                float distanceToConnectedTile = tileWithLowestDistance.ConnectionAndDistance[connectedTile] + TownAndDistanceTo[tileWithLowestDistance]; //distance to the city connected to the citiy we are visiting

                if (distanceToConnectedTile < TownAndDistanceTo[connectedTile]) //comparing distance to registered values on my virtual spreadsheet
                {
                    TownAndDistanceTo[connectedTile] = distanceToConnectedTile; //if its a better value, I update the virtual spreadsheet
                    TownAndPreviousTownToGo[connectedTile] = tileWithLowestDistance; //Update previous tile to go to so I can have this distance value
                }
            }

            UnvisitedCities.Remove(tileWithLowestDistance);
        }

        
        PathOfCities.Add(destination);

        while(  PathOfCities[0] != origin)
        {

            PathOfCities.Insert(0, TownAndPreviousTownToGo[PathOfCities[0]   ]);
        }
        

    }


    public GridTile GetCityWithLowestDistanceOnRecord()
    {
        GridTile closestCity = null;
        float distanceToClosestCity = Mathf.Infinity;

        foreach(GridTile tile in UnvisitedCities)
        {
            if( TownAndDistanceTo[tile] < distanceToClosestCity )
            {
                distanceToClosestCity = TownAndDistanceTo[tile];
                closestCity = tile;
            }
        }


        return closestCity;
    }
}
