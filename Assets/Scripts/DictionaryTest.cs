using System.Collections.Generic;
using UnityEngine;

public class DictionaryTest : MonoBehaviour
{
    private Dictionary<string, string> CountryAndCapitals;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CountryAndCapitals = new Dictionary<string, string>();

        //CountryAndCapitals.Add("Brasil", "Brasilia");
        CountryAndCapitals.Add("Canada", "Ottawa");
        CountryAndCapitals.Add("Germany", "Berlin");
        CountryAndCapitals.Add("Italy", "Rome");
        CountryAndCapitals.Add("United States", "Washington DC");
        
        if(!CountryAndCapitals.ContainsKey("Brasil"))
        {
            CountryAndCapitals.Add("Brasil", "Rio de Janeiro");
        }

        CountryAndCapitals["Brasil"] = "Sao Paulo";

        Debug.Log(CountryAndCapitals["Brasil"]);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
