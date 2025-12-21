using UnityEngine;
using TMPro;
using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;

public class ItemBasedRankDisplay : MonoBehaviour
{
    [Header("References")]
    public Playfablogin playfabloginscript;
    public TextMeshPro rankText;

    [System.Serializable]
    public class RankEntry
    {
        public string playfabItemID;
        public string displayName;
    }

    [Header("Rank Table (Top = Highest Priority)")]
    public List<RankEntry> rankTable = new List<RankEntry>();

    private bool hasFetchedRank = false;

    void Update()
    {
        if (!hasFetchedRank && !string.IsNullOrEmpty(playfabloginscript.MyPlayFabID))
        {
            hasFetchedRank = true;
            GetInventoryAndSetRank();
        }
    }

    void GetInventoryAndSetRank()
    {
        PlayFabClientAPI.GetUserInventory(new GetUserInventoryRequest(),
            OnInventoryReceived,
            OnError);
    }

    void OnInventoryReceived(GetUserInventoryResult result)
    {
        string foundRank = "MEMBER"; // Default Rank


        foreach (RankEntry entry in rankTable)
        {
            if (result.Inventory.Exists(item => item.ItemId == entry.playfabItemID))
            {
                foundRank = entry.displayName;
                break;
            }
        }

        rankText.text = $"RANK: {foundRank}";
    }

    void OnError(PlayFabError error)
    {
        Debug.LogError("Inventory error: " + error.GenerateErrorReport());
        rankText.text = "Rank: Error";
    }
}
