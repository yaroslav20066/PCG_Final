using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Counter_stars : MonoBehaviour
{
    Moving player;
    string scene;
    GUIStyle title, detail;
    static readonly string[] Compass = { "E", "NE", "N", "NW", "W", "SW", "S", "SE" };

    void Awake()
    {
        // This is the existing HUD on each player prefab.
        GetComponent<TextMeshProUGUI>().enabled = false;
        player = GetComponentInParent<Moving>();
        scene = gameObject.scene.name;
    }

    void OnGUI()
    {
        if (player == null) return;
        var run = Items_player.Current;
        if (title == null)
        {
            title = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold };
            title.normal.textColor = new Color(.98f, .88f, .64f);
            detail = new GUIStyle(GUI.skin.label) { fontSize = 14 };
            detail.normal.textColor = new Color(.93f, .95f, .9f);
        }
        float scale = Mathf.Clamp(Mathf.Min(Screen.width / 900f, Screen.height / 580f), .5f, 2f);
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        if (run.Finished)
        {
            float x = (Screen.width / scale - 368) / 2;
            float y = (Screen.height / scale - 114) / 2;
            Panel(x, y, 368, 114);
            GUI.Label(new Rect(x + 16, y + 8, 340, 26), run.Won ? "All three stars recovered" : "Expedition lost", title);
            GUI.Label(new Rect(x + 16, y + 38, 340, 24), run.Won ? "You made it back to the overworld." : "The trap caught your explorer.", detail);
            if (GUI.Button(new Rect(x + 16, y + 72, 196, 28), "New expedition  [R]")) run.Restart();
        }
        else
        {
            Panel(12, 12, 340, 80);
            GUI.Label(new Rect(24, 17, 315, 26), Items_player.Title(scene) + "     " + run.GetStar() + " / 3 stars", title);
            GUI.Label(new Rect(24, 44, 315, 22), Hint(run), detail);
            GUI.Label(new Rect(24, 65, 315, 20), scene == Items_player.World ? "WASD / arrows to move    E to enter" :
                scene == Items_player.Cave ? "The exit is at your starting point." : "Flashing plate: wait for the spikes to retract.", detail);
        }
        GUI.matrix = previous;
    }

    string Hint(Items_player run)
    {
        if (scene != Items_player.World)
            return run.HasStar(scene) ? "Star secured. Return to the entrance." : "Find the star to unlock the exit.";
        if (player.Portal != null) return "Enter " + Items_player.Title(player.Portal.Destination) + "  [E]";
        var portal = PN_generate.Instance != null ? PN_generate.Instance.Nearest(player.transform.position) : null;
        if (portal == null) return "Find the three marked entrances.";
        Vector2 delta = portal.transform.position - player.transform.position;
        int direction = (Mathf.RoundToInt(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg / 45) + 8) % 8;
        return Items_player.Title(portal.Destination) + "   " + Compass[direction] + "   " +
               Mathf.RoundToInt(delta.magnitude) + " m";
    }

    static void Panel(float x, float y, float width, float height)
    {
        Color previous = GUI.color;
        GUI.color = new Color(.055f, .10f, .13f, .93f);
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
        GUI.color = new Color(.87f, .68f, .32f);
        GUI.DrawTexture(new Rect(x, y, 3, height), Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
