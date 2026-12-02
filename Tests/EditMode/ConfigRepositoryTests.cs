using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace GDF.ConfigRepository.Tests.EditMode
{
    internal sealed class TestConfig : Config<int>
    {
        [SerializeField]
        private string _value = string.Empty;

        public string Value => _value;
    }

    internal sealed class TestRepository : ConfigRepository<int, TestConfig>
    {
    }

    public sealed class ConfigRepositoryTests
    {
        private static readonly BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        private TestRepository _repository;
        private IConfigWriter<int, TestConfig> _writer;

        [SetUp]
        public void SetUp()
        {
            _repository = ScriptableObject.CreateInstance<TestRepository>();
            _writer = _repository;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_repository);

        [Test]
        public void TrySet_StoresConfig_AndSynchronizesId()
        {
            TestConfig config = new TestConfig();

            bool result = _writer.TrySet(10, config);

            Assert.That(result, Is.True);
            Assert.That(_repository.TryGet(10, out TestConfig storedConfig), Is.True);
            Assert.That(storedConfig, Is.SameAs(config));
            Assert.That(config.Id, Is.EqualTo(10));
        }

        [Test]
        public void TryRemove_RemovesStoredConfig()
        {
            _writer.TrySet(20, new TestConfig());

            bool removed = _writer.TryRemove(20);

            Assert.That(removed, Is.True);
            Assert.That(_repository.TryGet(20, out _), Is.False);
        }

        [Test]
        public void Clear_EmptiesRepository()
        {
            _writer.TrySet(30, new TestConfig());
            _writer.Clear();

            Assert.That(_repository.TryGet(30, out _), Is.False);
            Assert.That(_repository.Count, Is.EqualTo(0));
        }

        [Test]
        public void Contains_FindsStoredKeysOnly()
        {
            _writer.TrySet(1, new TestConfig());

            Assert.That(_repository.Contains(1), Is.True);
            Assert.That(_repository.Contains(2), Is.False);
        }

        [Test]
        public void Enumerate_ReturnsStoredEntriesInWriteOrder()
        {
            TestConfig firstConfig = new TestConfig();
            _writer.TrySet(3, firstConfig);
            _writer.TrySet(1, new TestConfig());
            _writer.TrySet(2, new TestConfig());

            List<KeyValuePair<int, TestConfig>> entries = new();
            foreach (KeyValuePair<int, TestConfig> pair in _repository.Enumerate())
            {
                entries.Add(pair);
            }

            Assert.That(entries.ConvertAll(pair => pair.Key), Is.EqualTo(new[] { 3, 1, 2 }));
            Assert.That(entries[0].Value, Is.SameAs(firstConfig));
            Assert.That(_repository.Enumerate().Count, Is.EqualTo(3));
        }

        [Test]
        public void Enumerate_Foreach_DoesNotAllocate()
        {
            _writer.TrySet(1, new TestConfig());
            _writer.TrySet(2, new TestConfig());
            IConfigCatalog<int, TestConfig> catalog = _repository;
            int sum = 0;
            TestDelegate enumerate = () =>
            {
                foreach (KeyValuePair<int, TestConfig> pair in catalog.Enumerate())
                {
                    sum += pair.Key;
                }
            };
            enumerate();

            Assert.That(enumerate, Is.Not.AllocatingGCMemory());
            Assert.That(sum, Is.EqualTo(6));
        }

        [Test]
        public void DefaultEnumerable_IsEmpty()
        {
            int count = 0;
            foreach (KeyValuePair<int, TestConfig> unused in default(ConfigEnumerable<int, TestConfig>))
            {
                count++;
            }

            Assert.That(count, Is.EqualTo(0));
            Assert.That(default(ConfigEnumerable<int, TestConfig>).Count, Is.EqualTo(0));
        }

        [Test]
        public void Count_ReturnsStoredEntryCount()
        {
            _writer.TrySet(1, new TestConfig());
            _writer.TrySet(2, new TestConfig());

            Assert.That(_repository.Count, Is.EqualTo(2));
        }

        [Test]
        public void ReadSurface_HasNoPublicWriteMethods()
        {
            Assert.That(typeof(TestRepository).GetMethod("TrySet", BindingFlags.Instance | BindingFlags.Public), Is.Null);
            Assert.That(typeof(TestRepository).GetMethod("TryRemove", BindingFlags.Instance | BindingFlags.Public), Is.Null);
            Assert.That(typeof(TestRepository).GetMethod("Clear", BindingFlags.Instance | BindingFlags.Public), Is.Null);
        }

        [Test]
        public void OnValidate_ReconcilesMismatchedConfigId()
        {
            TestConfig config = new TestConfig();

            _writer.TrySet(40, config);
            SetPrivateId(config, 999);

            InvokeOnValidate(_repository);

            Assert.That(config.Id, Is.EqualTo(40));
        }

        private static void SetPrivateId(TestConfig config, int id)
        {
            FieldInfo idField = typeof(Config<int>).GetField("_id", PrivateInstance);
            Assert.That(idField, Is.Not.Null);
            idField!.SetValue(config, id);
        }

        private static void InvokeOnValidate(TestRepository repository)
        {
            MethodInfo onValidateMethod = typeof(ConfigRepository<int, TestConfig>).GetMethod("OnValidate", PrivateInstance);
            Assert.That(onValidateMethod, Is.Not.Null);
            onValidateMethod!.Invoke(repository, null);
        }
    }
}
