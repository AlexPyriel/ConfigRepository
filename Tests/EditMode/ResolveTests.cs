using NUnit.Framework;
using UnityEngine;

namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>Resolving a stored key: current, renamed, removed or unknown.</summary>
    public sealed class ResolveTests
    {
        private TestItemRepository _repository;
        private IConfigImportTarget _target;

        [SetUp]
        public void SetUp()
        {
            _repository = ScriptableObject.CreateInstance<TestItemRepository>();
            _target = _repository;
            ((IConfigWriter<TestItemId, TestItemConfig>)_repository).TrySet(new TestItemId("iron_sword"), new TestItemConfig());
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_repository);

        [Test]
        public void KeyInRepository_IsCurrent()
        {
            Assert.That(_repository.Resolve(new TestItemId("iron_sword"), out TestItemId current), Is.EqualTo(EConfigKeyState.Current));
            Assert.That(current.Value, Is.EqualTo("iron_sword"));
        }

        [Test]
        public void RenamedKey_ResolvesToFinalKey()
        {
            Assert.That(_target.TrySetRenamed(new TestItemId("sword"), new TestItemId("iron_sword")), Is.True);

            Assert.That(_repository.Resolve(new TestItemId("sword"), out TestItemId current), Is.EqualTo(EConfigKeyState.Renamed));
            Assert.That(current.Value, Is.EqualTo("iron_sword"));
        }

        [Test]
        public void RenamedKey_WhoseTargetIsGone_IsUnknown()
        {
            _target.TrySetRenamed(new TestItemId("sword"), new TestItemId("gold_sword"));

            Assert.That(_repository.Resolve(new TestItemId("sword"), out TestItemId current), Is.EqualTo(EConfigKeyState.Unknown));
            Assert.That(current, Is.Null);
        }

        [Test]
        public void RemovedKey_IsRemoved()
        {
            Assert.That(_target.TrySetRemoved(new TestItemId("lamp")), Is.True);

            Assert.That(_repository.Resolve(new TestItemId("lamp"), out _), Is.EqualTo(EConfigKeyState.Removed));
        }

        [Test]
        public void UnknownAndEmptyKeys_AreUnknown()
        {
            Assert.That(_repository.Resolve(new TestItemId("ghost"), out _), Is.EqualTo(EConfigKeyState.Unknown));
            Assert.That(_repository.Resolve(new TestItemId(string.Empty), out _), Is.EqualTo(EConfigKeyState.Unknown));
            Assert.That(_repository.Resolve(null, out _), Is.EqualTo(EConfigKeyState.Unknown));
        }

        [Test]
        public void ClearRetired_ForgetsRenamedAndRemovedKeys_ClearKeepsThem()
        {
            _target.TrySetRemoved(new TestItemId("lamp"));
            ((IConfigWriter<TestItemId, TestItemConfig>)_repository).Clear();
            Assert.That(_repository.Resolve(new TestItemId("lamp"), out _), Is.EqualTo(EConfigKeyState.Removed));

            _target.ClearRetired();
            Assert.That(_repository.Resolve(new TestItemId("lamp"), out _), Is.EqualTo(EConfigKeyState.Unknown));
        }

        [Test]
        public void TrySetRenamed_AndTrySetRemoved_RejectEmptyOrForeignKeys()
        {
            Assert.That(_target.TrySetRenamed(new TestItemId(string.Empty), new TestItemId("iron_sword")), Is.False);
            Assert.That(_target.TrySetRenamed(new TestItemId("sword"), new TestItemId(null)), Is.False);
            Assert.That(_target.TrySetRenamed("sword", "iron_sword"), Is.False);
            Assert.That(_target.TrySetRemoved(new TestItemId(null)), Is.False);
            Assert.That(_target.TrySetRemoved(42), Is.False);
        }

        [Test]
        public void ImportTargetRetiredKeys_ListsRenamedWithTargetAndRemovedWithNull()
        {
            _target.TrySetRenamed(new TestItemId("sword"), new TestItemId("iron_sword"));
            _target.TrySetRemoved(new TestItemId("lamp"));

            System.Collections.Generic.Dictionary<object, object> retired = new System.Collections.Generic.Dictionary<object, object>();
            foreach (System.Collections.Generic.KeyValuePair<object, object> pair in _target.RetiredKeys)
            {
                retired.Add(pair.Key, pair.Value);
            }

            Assert.That(retired[new TestItemId("sword")], Is.EqualTo(new TestItemId("iron_sword")));
            Assert.That(retired[new TestItemId("lamp")], Is.Null);
        }

        [Test]
        public void ImportTargetKeys_ListsStoredKeys()
        {
            ((IConfigWriter<TestItemId, TestItemConfig>)_repository).TrySet(new TestItemId("lamp"), new TestItemConfig());

            Assert.That(_target.Keys, Is.EquivalentTo(new object[] { new TestItemId("iron_sword"), new TestItemId("lamp") }));
        }
    }
}
