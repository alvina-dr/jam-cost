using EasyTransition;
using PrimeTween;
using System.Collections.Generic;
using UnityEngine;

public class Intro_ScavengeManager : MonoBehaviour
{
    #region Singleton
    public static Intro_ScavengeManager Instance { get; private set; }

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    #endregion

    [SerializeField] private int _itemNumber;
    [SerializeField] private Vector2 _spawnZone;
    [SerializeField] private Vector2 _offset;
    [SerializeField] private List<ItemBehavior> _itemList = new();

    [SerializeField] private float _firstDialogDelay;
    [SerializeField] private float _secondDialogDelay;
    [SerializeField] private float _endSceneDelay;
    [SerializeField] private TransitionSettings _transitionSettings;

    //[SerializeField] private int _firstDialogItemMovedNumber;
    //private int _itemMovedNumber;

    public int TopLayer;

    public void Start()
    {
        SpawnItems();

        Tween.Delay(_firstDialogDelay, () =>
        {
            DialogueManager.Instance.DialogueRunner.StartDialogue("Onboarding_Scavenge_1");
            DialogueManager.Instance.EndDialogueEvent += PlayAgain;
            Time.timeScale = 0;
        });

        Tween.Delay(_secondDialogDelay, () =>
        {
            DialogueManager.Instance.DialogueRunner.StartDialogue("Onboarding_Scavenge_2");
            DialogueManager.Instance.EndDialogueEvent += PlayAgain;
            Time.timeScale = 0;
        });

        Tween.Delay(_endSceneDelay, () =>
        {
            SaveManager.Instance.ChangeScene("Clock", _transitionSettings, 0);
        });
    }

    public void PlayAgain()
    {
        Time.timeScale = 1;
    }

    public void SpawnItems()
    {
        List<ItemData> itemDataList = ItemDirector.Instance.GetRandomItemDataList(_itemNumber);

        for (int i = 0; i < itemDataList.Count; i++)
        {
            ItemBehavior itemBehavior = Instantiate(itemDataList[i].Prefab, transform);
            itemBehavior.Setup(itemDataList[i]); // actualize item with instantiated item data
            itemBehavior.transform.position = new Vector3(Random.Range(-_spawnZone.x / 2 + _offset.x, _spawnZone.x / 2 + _offset.x), Random.Range(-_spawnZone.y / 2 + _offset.y, _spawnZone.y / 2 + _offset.y), i * -0.001f);
            itemBehavior.transform.position += transform.position;
            itemBehavior.transform.eulerAngles = new Vector3(0, 0, Random.Range(-70, 70));
            itemBehavior.SetSortingOrder(TopLayer + 2);
            TopLayer += 2;
            _itemList.Add(itemBehavior);
        }

        Random.InitState(SaveManager.CurrentSave.CurrentRun.RandomSeed);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(_offset, new Vector3(_spawnZone.x, _spawnZone.y, 0));
    }
}
