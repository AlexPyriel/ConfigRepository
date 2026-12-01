using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>A repository with typed-ID keys, ID fields and retired keys survives a save to disk and a reload.</summary>
    public sealed class IdRepositoryAssetTests
    {
        private const string PATH = "Assets/GdfConfigRepositoryIdTest.asset";

        [TearDown]
        public void TearDown() => AssetDatabase.DeleteAsset(PATH);

        [Test]
        public void SaveAndReload_KeepsIdKeysIdFieldsAndRetiredKeys()
        {
            TestItemRepository repository = ScriptableObject.CreateInstance<TestItemRepository>();
            IConfigImportTarget target = repository;
            repository.TrySet(new TestItemId("sword"), new TestItemConfig { Price = 10, UpgradesTo = new TestItemId("sword_2") });
            repository.TrySet(new TestItemId("sword_2"), new TestItemConfig { Price = 20 });
            target.TrySetRenamed(new TestItemId("old_sword"), new TestItemId("sword"));
            target.TrySetRemoved(new TestItemId("lamp"));
            AssetDatabase.CreateAsset(repository, PATH);
            AssetDatabase.SaveAssets();
            Resources.UnloadAsset(repository);
            AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);

            TestItemRepository loaded = AssetDatabase.LoadAssetAtPath<TestItemRepository>(PATH);

            Assert.That(loaded, Is.Not.SameAs(repository));
            Assert.That(loaded.TryGet(new TestItemId("sword"), out TestItemConfig sword), Is.True);
            Assert.That(sword.Price, Is.EqualTo(10));
            Assert.That(sword.Id.Value, Is.EqualTo("sword"));
            Assert.That(sword.UpgradesTo.Value, Is.EqualTo("sword_2"));
            Assert.That(loaded.TryGet(new TestItemId("sword_2"), out TestItemConfig second), Is.True);
            Assert.That(second.UpgradesTo, Is.Not.Null);
            Assert.That(second.UpgradesTo.IsEmpty, Is.True);
            Assert.That(loaded.Resolve(new TestItemId("old_sword"), out TestItemId current), Is.EqualTo(EConfigKeyState.Renamed));
            Assert.That(current.Value, Is.EqualTo("sword"));
            Assert.That(loaded.Resolve(new TestItemId("lamp"), out _), Is.EqualTo(EConfigKeyState.Removed));
        }
    }
}
