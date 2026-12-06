using UnityEngine;
using UnityEngine.SceneManagement;

public class Items_player : MonoBehaviour
{
    public const string World = "SampleScene";
    public const string Cave = "CA_location";
    public const string Mine = "Mine_location";
    public const string Garden = "Garden_location";

    public static Items_player Instance { get; private set; }
    public static Items_player Current => Instance != null
        ? Instance : new GameObject("Expedition").AddComponent<Items_player>();

    ExpeditionProgress progress = new ExpeditionProgress();
    Vector2? returnPoint;
    public int Seed { get; private set; }
    public bool Lost => progress.Lost;
    public bool Won => progress.Won;
    public bool Finished => progress.Finished;
    public int GetStar() => progress.Count;
    public bool HasStar(string location) => progress.HasStar(location);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Seed = Random.Range(0, int.MaxValue);
        DontDestroyOnLoad(gameObject);
    }

    public static string Title(string scene)
    {
        switch (scene)
        {
            case Cave: return "Crystal Caverns";
            case Mine: return "Survey Mine";
            case Garden: return "Walled Garden";
            default: return "Overworld";
        }
    }

    public void Enter(string scene, Vector2 position)
    {
        if (!progress.CanEnter(scene) || SceneManager.GetActiveScene().name != World) return;
        returnPoint = position;
        if (PN_generate.Instance != null) PN_generate.Instance.gameObject.SetActive(false);
        SceneManager.LoadScene(scene);
    }

    public void IncreaseStar()
    {
        string scene = SceneManager.GetActiveScene().name;
        progress.Collect(scene);
    }

    public void Return()
    {
        if (!progress.CanReturn(SceneManager.GetActiveScene().name)) return;
        SceneManager.LoadScene(World);
    }

    public void ArriveInWorld(Rigidbody2D player)
    {
        if (returnPoint.HasValue) player.position = returnPoint.Value;
        returnPoint = null;
        if (PN_generate.Instance != null)
        {
            PN_generate.Instance.gameObject.SetActive(true);
            PN_generate.Instance.RefreshPortals();
        }
        progress.ArriveInWorld();
    }

    public void Lose()
    {
        progress.Lose();
    }

    public void Restart()
    {
        if (!Finished) return;
        progress = new ExpeditionProgress();
        returnPoint = null;
        Seed = Random.Range(0, int.MaxValue);
        if (PN_generate.Instance != null) PN_generate.Instance.Discard();
        SceneManager.LoadScene(World);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
