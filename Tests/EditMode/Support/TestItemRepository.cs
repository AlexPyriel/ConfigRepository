namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>Repository keyed by a typed ID; in its own file so it can be saved as an asset.</summary>
    public sealed class TestItemRepository : ConfigRepository<TestItemId, TestItemConfig>
    {
    }
}
