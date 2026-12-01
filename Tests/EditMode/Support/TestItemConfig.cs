namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>Config keyed by a typed ID, with a reference to another item.</summary>
    [System.Serializable]
    public sealed class TestItemConfig : Config<TestItemId>
    {
        public int Price;

        public TestItemId UpgradesTo;
    }
}
