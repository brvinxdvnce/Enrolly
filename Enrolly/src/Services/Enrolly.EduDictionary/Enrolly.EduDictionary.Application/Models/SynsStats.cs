namespace Enrolly.EduDictionary.Application.Models;

public sealed class SyncStats(int recieved = 0)
{
    public int Received { get; set; } = recieved;
    public int Added    { get; private set; }
    public int Updated  { get; private set; }
    public int Deleted  { get; private set; }

    public void AddReceived(int count) => Received += count;
    public void CountAdded()   => Added++;
    public void CountUpdated() => Updated++;
    public void CountDeleted() => Deleted++;

    public override string ToString() =>
        $"Received: {Received}, Added: {Added}, Updated: {Updated}, Deleted: {Deleted}";
}