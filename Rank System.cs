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

    private Dictionary<string, string> rankItems = new Dictionary<string, string>()
    {
        //Playfab ID First and What you want to display second
        { "OwnerBadge", "OWNER" },
        { "DevBadge", "DEV" },
        { "ModBadge", "MOD" },
        { "T-ModBadge", "TRIAL MOD" },
        { "BetaTester", "BETA TESTER " },
        { "ContentCreatorBadge", "CONTENT CREATOR" },
        { "ArtistBadge", "ARTIST" }
    };

    private List<string> rankPriority = new List<string>()
    {
        // List of item IDs in order of priority
        "OwnerBadge",
        "DevBadge",
        "ModBadge",
        "T-ModBadge",
        "BetaTester",
        "ContentCreatorBadge",
        "ArtistBadge"
    };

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
        //Default Rank
        string foundRank = "MEMBER";

        foreach (string rankItem in rankPriority)
        {
            if (result.Inventory.Exists(item => item.ItemId == rankItem))
            {
                foundRank = rankItems[rankItem];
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
