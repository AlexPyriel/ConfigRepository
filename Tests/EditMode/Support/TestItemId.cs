namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>Typed catalog ID for the tests.</summary>
    [System.Serializable]
    public sealed class TestItemId : ConfigId<TestItemId>
    {
        public TestItemId(string value) : base(value)
        {
        }
    }
}
