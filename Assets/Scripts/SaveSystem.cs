using UnityEngine;
using System.IO;
using System;
using System.Collections.Generic;
public static class SaveSystem 
{

    private static string SaveDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/CityBuildingGame/";
    private static string FileName = "Save.txt";

    public static void SaveData(CityData[] dataToSave)
    {    
        if ( !Directory.Exists(SaveDirectory) )
        {
            Directory.CreateDirectory(SaveDirectory);
        }

        string totalData = "";
        foreach (CityData data in dataToSave)
        {
            totalData += JsonUtility.ToJson(data);
            totalData += "//";
        }


        File.WriteAllText(SaveDirectory + FileName, totalData);

    }

    public static List<CityData> LoadData()
    {
        List<CityData> loadedCities = new List<CityData>();

        if (File.Exists(SaveDirectory + FileName))
        {
            string dataInJson = File.ReadAllText(SaveDirectory + FileName);
            
            string[] individualData = dataInJson.Split("//");


            foreach(string dataInText in individualData)
            {
                if(dataInText.Contains("cityName") && dataInText.Contains("cityLocation"))
                {
                    CityData city = JsonUtility.FromJson<CityData>(dataInText);
                    loadedCities.Add(city);

                }
    
            }
        }

        return loadedCities;
    }
}
