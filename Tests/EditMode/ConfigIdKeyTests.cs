using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>A repository keyed by typed IDs treats a null or empty ID as a missing key.</summary>
    public sealed class ConfigIdKeyTests
    {
        private TestItemRepository _repository;

        [SetUp]
        public void SetUp()
        {
            _repository = ScriptableObject.CreateInstance<TestItemRepository>();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_repository);

        [Test]
        public void TrySet_ThenTryGet_ByEqualId()
        {
            TestItemConfig config = new TestItemConfig { Price = 10 };

            Assert.That(((IConfigWriter<TestItemId, TestItemConfig>)_repository).TrySet(new TestItemId("sword"), config), Is.True);
            Assert.That(_repository.TryGet(new TestItemId("sword"), out TestItemConfig stored), Is.True);
            Assert.That(stored, Is.SameAs(config));
            Assert.That(stored.Id.Value, Is.EqualTo("sword"));
        }

        [Test]
        public void TrySet_EmptyId_ReturnsFalseAndStoresNothing()
        {
            LogAssert.Expect(LogType.Warning, "[TestItemRepository]: Attempted to set a config for a null or empty key.");

            Assert.That(((IConfigWriter<TestItemId, TestItemConfig>)_repository).TrySet(new TestItemId(string.Empty), new TestItemConfig()), Is.False);
            Assert.That(_repository.Count, Is.EqualTo(0));
        }

        [Test]
        public void TryGet_AndTryRemove_EmptyId_ReturnFalse()
        {
            ((IConfigWriter<TestItemId, TestItemConfig>)_repository).TrySet(new TestItemId("sword"), new TestItemConfig());

            Assert.That(_repository.TryGet(new TestItemId(null), out TestItemConfig config), Is.False);
            Assert.That(config, Is.Null);
            Assert.That(((IConfigWriter<TestItemId, TestItemConfig>)_repository).TryRemove(new TestItemId(string.Empty)), Is.False);
            Assert.That(_repository.Contains(new TestItemId(null)), Is.False);
            Assert.That(_repository.Contains(null), Is.False);
            Assert.That(_repository.Contains(new TestItemId("sword")), Is.True);
            Assert.That(_repository.Count, Is.EqualTo(1));
        }
    }
}
