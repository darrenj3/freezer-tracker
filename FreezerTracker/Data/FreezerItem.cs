namespace FreezerTracker.Data;

public sealed record FreezerItem(string Id, string Name, ItemState State = ItemState.InFreezer, int Quantity = 1);
