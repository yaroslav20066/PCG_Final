using System.Collections.Generic;

// Scene-independent rules for one expedition. Scene loads and player positioning live in Items_player.
public sealed class ExpeditionProgress
{
    readonly HashSet<string> recovered = new HashSet<string>();
    public int Count => recovered.Count;
    public bool Lost { get; private set; }
    public bool Won { get; private set; }
    public bool Finished => Lost || Won;
    public bool HasStar(string scene) => recovered.Contains(scene);

    public bool CanEnter(string scene)
    {
        bool dungeon = scene == Items_player.Cave || scene == Items_player.Mine || scene == Items_player.Garden;
        return dungeon && !Finished && !HasStar(scene);
    }

    public void Collect(string scene)
    {
        if (CanEnter(scene)) recovered.Add(scene);
    }

    public bool CanReturn(string scene) => !Finished && HasStar(scene);

    public void ArriveInWorld()
    {
        if (!Lost && Count == 3) Won = true;
    }

    public void Lose()
    {
        if (!Won) Lost = true;
    }
}
