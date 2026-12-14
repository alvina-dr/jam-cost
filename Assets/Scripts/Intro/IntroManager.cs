using UnityEngine;

public class IntroManager : MonoBehaviour
{
    #region Singleton
    public static IntroManager Instance { get; private set; }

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

    public GameObject Scene1;
    public Intro_Scene2 Scene2;
    public Intro_Scene3 Scene3;
    public Intro_Scene4 Scene4;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Scene2.StartScene();
            Scene1.gameObject.SetActive(false);
        }
    }
}
