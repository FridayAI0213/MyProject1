
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SimulationManager : MonoBehaviour
{
    public string apiUrl = "http://127.0.0.1:8000/";

    void Start()
    {
        StartCoroutine(PollSimulation());
    }

    IEnumerator PollSimulation()
    {
        while (true)
        {
            UnityWebRequest www = UnityWebRequest.Get(apiUrl);
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
                Debug.LogError("Error: " + www.error);
            else
                Debug.Log("Data: " + www.downloadHandler.text);

            yield return new WaitForSeconds(2f);
        }
    }
}
