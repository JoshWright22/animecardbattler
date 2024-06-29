using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ApiHandler : MonoBehaviour
{

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Root
    {
        public string number;
        public string language;
        public string insult;
        public string created;
        public string shown;
        public string createdby;
        public string active;
        public string comment;
    }



    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(GetRequest("https://evilinsult.com/generate_insult.php?lang=en&type=json"));
    }

    public void GetNewEnemyTeam()
    {
        //CardData.currentEnemyTeam = 
    }

    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            yield return webRequest.SendWebRequest();

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.Log("Conncetion failed");
                    break;
                case UnityWebRequest.Result.Success:
                    Root insult = JsonUtility.FromJson<Root>(webRequest.downloadHandler.text);
                    Debug.Log(webRequest.downloadHandler.text);
                    Debug.Log(insult.insult);
                    break;           
            }
        }
    }
}
