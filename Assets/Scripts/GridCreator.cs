using System.Collections.Generic;
using UnityEngine;

public class GridCreator : MonoBehaviour
{
    [SerializeField] private GridTile tilePrefab;
    [SerializeField] private int sizeOfGrid;
    [SerializeField] private float spacingBetweenTiles;

    [SerializeField] private GameObject[] housesToSpawn;

    private GridTile[,] gridTiles2D;

    public List<GridTile> occupiedTiles = new List<GridTile>();
    [SerializeField] private Transform car;

    void Start()
    {
        CreateGrid();
        
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hitInfo;

            if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hitInfo))
            {
                GridTile tileComponent = hitInfo.collider.GetComponent<GridTile>();
                if (tileComponent)
                {

                    SpawnHouseOnTile(tileComponent);
                }

            }
        }

        if(Input.GetKeyDown(KeyCode.P))
        {
            CityData[] dataToSend = new CityData[occupiedTiles.Count];
            
            for(int index = 0; index < dataToSend.Length; index++)
            {
                dataToSend[index] = occupiedTiles[index].cityData;
            }

            SaveSystem.SaveData(dataToSend);
        }

        if(Input.GetKeyDown(KeyCode.L))
        {
            List<CityData> citiesToLoad = SaveSystem.LoadData();
            foreach(CityData city in citiesToLoad)
            {
                LoadHouseOnTile(city);
            }
        }

    }


    public void LoadHouseOnTile(CityData data)
    {
        gridTiles2D[(int)data.cityLocation.y, (int)data.cityLocation.x].cityData = data;

        GameObject houseSpawned = housesToSpawn[data.cityPrefabIndex];

        gridTiles2D[(int)data.cityLocation.y, (int)data.cityLocation.x].LoadHouse(houseSpawned);
        

    }

    public void SpawnHouseOnTile(GridTile toPopulate)
    {
        if(!occupiedTiles.Contains(toPopulate))
        {
            int houseIndex = Random.Range(0, housesToSpawn.Length);

            GameObject randomHouse = housesToSpawn[houseIndex];

            toPopulate.SpawnHouse(randomHouse);
            occupiedTiles.Add(toPopulate);

            if(occupiedTiles.Count == 1)
            {
                car.GetComponent<CarAI>().currentNodeAt = toPopulate;
                car.position = toPopulate.transform.position;
            }

            toPopulate.cityData.cityPrefabIndex = houseIndex;
        }
    }

    void CreateGrid()
    {
        gridTiles2D = new GridTile[sizeOfGrid, sizeOfGrid];

        Vector3 positionToSpawn = Vector3.zero;

        for (int row = 0; row < sizeOfGrid; row++)
        {

            for (int collumn = 0; collumn < sizeOfGrid; collumn++)
            {
                positionToSpawn.x = spacingBetweenTiles * collumn;
                positionToSpawn.z = spacingBetweenTiles * row;


                GridTile clonedTile = Instantiate(tilePrefab);
                clonedTile.transform.position = positionToSpawn;

                clonedTile.name = collumn.ToString();
                gridTiles2D[row, collumn] = clonedTile;

                clonedTile.coordinates.x = collumn;
                clonedTile.coordinates.y = row;
            }
        }
    }

}
