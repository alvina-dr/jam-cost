using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MND_Scavenge_Classic", menuName = "Scriptable Objects/MapNode/MND_Scavenge_Classic")]
public class MND_Scavenge_Classic : MapNodeData
{
    public int ScoreGoal;
    public int RoundNumber;
    public int DiscardNumber;
    public SpawnItemParameters SpawnItemParameters;

    public virtual void SpawnItems(int number)
    {
        ItemManager itemManager = GameManager.Instance.ItemManager;

        List<ItemData> itemDataList = ItemDirector.Instance.GetRandomItemDataList(number, GameManager.Instance.ItemManager.TrashedItemList.Count);

        Random.InitState(SaveManager.CurrentSave.CurrentRun.RandomSeed + SaveManager.CurrentSave.CurrentRun.CurrentNode + GameManager.Instance.ItemManager.TrashedItemList.Count);
        for (int i = 0; i < itemDataList.Count; i++)
        {
            ItemBehavior itemBehavior = Instantiate(itemDataList[i].Prefab, GameManager.Instance.CrateOverCheck.transform);
            itemBehavior.Setup(itemDataList[i]); // actualize item with instantiated item data
            int random = Random.Range(1, 100);
            if (random < 50) itemBehavior.SetTag(ItemTagDirector.Instance.GetRandomItemTagData());
            itemBehavior.transform.position = new Vector3(Random.Range(-itemManager.SpawnZone.x / 2 + itemManager.Offset.x, itemManager.SpawnZone.x / 2 + itemManager.Offset.x), Random.Range(-itemManager.SpawnZone.y / 2 + itemManager.Offset.y, itemManager.SpawnZone.y / 2 + itemManager.Offset.y), i * -0.001f);
            itemBehavior.transform.position += GameManager.Instance.CrateOverCheck.transform.position;
            itemBehavior.transform.eulerAngles = new Vector3(0, 0, Random.Range(-70, 70));
            itemBehavior.SetSortingOrder(itemManager.TopLayer + 2);
            itemManager.TopLayer += 2;
            itemManager.ItemList.Add(itemBehavior);
        }

        GameManager.Instance.UpdateCrateItemCount();
        Random.InitState(SaveManager.CurrentSave.CurrentRun.RandomSeed);
    }

    public virtual void RerollCrateEnd()
    {

    }

    public virtual void NewRound()
    {

    }

    public virtual void ExitScoreCount()
    {
        if (GameManager.Instance.ItemManager.ItemList.Count <= 0) GameManager.Instance.SetGameState(GameManager.Instance.GameOverState);
        else GameManager.Instance.SetGameState(GameManager.Instance.ScavengingState);
    }

    public virtual void Victory()
    {
        GameManager.Instance.SetGameState(GameManager.Instance.WinState);
    }

    public virtual void Defeat()
    {
        GameManager.Instance.SetGameState(GameManager.Instance.GameOverState);
    }
}
