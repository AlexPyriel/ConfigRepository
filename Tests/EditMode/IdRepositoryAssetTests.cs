using System.Collections.Generic;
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
        public void SaveAndReload_KeepsIdKeysIdFieldsRetiredKeysAndOrder()
        {
            TestItemRepository repository = ScriptableObject.CreateInstance<TestItemRepository>();
            IConfigImportTarget target = repository;
            IConfigWriter<TestItemId, TestItemConfig> writer = repository;
            writer.TrySet(new TestItemId("sword"), new TestItemConfig { Price = 10, UpgradesTo = new TestItemId("sword_2") });
            writer.TrySet(new TestItemId("sword_2"), new TestItemConfig { Price = 20 });
            target.TrySetRenamed(new TestItemId("old_sword"), new TestItemId("sword"));
            target.TrySetRemoved(new TestItemId("lamp"));
            writer.TrySet(new TestItemId("axe"), new TestItemConfig { Price = 5 });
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

            List<string> order = new();
            foreach (KeyValuePair<TestItemId, TestItemConfig> pair in loaded.Enumerate())
                order.Add(pair.Key.Value);
            Assert.That(order, Is.EqualTo(new[] { "sword", "sword_2", "axe" }), "Enumerate keeps the order the entries were written in.");
        }
    }
}
