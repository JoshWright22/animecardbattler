using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class API : MonoBehaviour
{
    private string ApiLink = "https://animebattleapi.azurewebsites.net/api/";
    private bool gettingTeam = false;
    private int attempts = 0;

    // Start is called before the first frame update
    void Start()
    {
        
        
    }

    public void PostCurrentTeam()
    {
        StartCoroutine(PostTeamRequest(ApiLink));
    }

    public void GetNewEnemyTeam(int round)
    {
        if(!gettingTeam && CardData.currentEnemyTeam == null && attempts < 3)
        {
            StartCoroutine(GetTeamRequest(ApiLink, round));
        }
    }

    IEnumerator PostTeamRequest(string uri)
    {
        string json = Team.GetJson(CardData.currentTeam);
        Debug.Log("API: " + json);
        using (UnityWebRequest webRequest = UnityWebRequest.Post(uri + "PostTeam", json, "application/json"))
        {
            yield return webRequest.SendWebRequest();
            switch (webRequest.result)
            {
                    case UnityWebRequest.Result.Success:
                    Debug.Log("API: Upload Succeeded");
                    break;  
                default:
                    Debug.Log("API: Conncetion failed");
                    Debug.LogError(webRequest.error);
                    break; 
            }
        }
         
    }

    IEnumerator GetTeamRequest(string uri, int round)
    {
        gettingTeam = true;
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri + "GetTeam?round=" + round.ToString()))
        {
            Debug.Log("API: Tryed to connect to " + uri + "GetTeam?round=" + round.ToString());
            yield return webRequest.SendWebRequest();
            switch (webRequest.result)
            {
                case UnityWebRequest.Result.Success:
                    Debug.Log("API: Connection Succeded " + webRequest.downloadHandler.text);
                    CardData.currentEnemyTeam = Team.GetObject(webRequest.downloadHandler.text);
                    Debug.Log("API: Enemy team set to: " + CardData.currentEnemyTeam);
                    break;  
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.Log("API: No Data Available");
                    Debug.LogError(webRequest.error);
                    break;
                default:
                    Debug.Log("API: Conncetion failed");
                    Debug.LogError(webRequest.error);
                    break; 
            }
        }
        yield return new WaitForSeconds(5);
        gettingTeam = false;
        attempts++;
    }
}
