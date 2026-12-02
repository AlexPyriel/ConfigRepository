using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>CR-01: a null key is a missing entry, not an exception.</summary>
    public sealed class NullKeyTests
    {
        private StringKeyRepository _repository;

        [SetUp]
        public void SetUp()
        {
            _repository = ScriptableObject.CreateInstance<StringKeyRepository>();
            ((IConfigWriter<string, StringKeyConfig>)_repository).TrySet("gold", new StringKeyConfig());
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_repository);

        [Test]
        public void TryGet_NullKey_ReturnsFalse()
        {
            Assert.That(_repository.TryGet(null, out StringKeyConfig config), Is.False);
            Assert.That(config, Is.Null);
        }

        [Test]
        public void TryRemove_NullKey_ReturnsFalse()
        {
            Assert.That(((IConfigWriter<string, StringKeyConfig>)_repository).TryRemove(null), Is.False);
            Assert.That(_repository.Count, Is.EqualTo(1));
        }

        [Test]
        public void TrySet_NullKey_ReturnsFalseAndStoresNothing()
        {
            LogAssert.ignoreFailingMessages = true;

            Assert.That(((IConfigWriter<string, StringKeyConfig>)_repository).TrySet(null, new StringKeyConfig()), Is.False);
            Assert.That(_repository.Count, Is.EqualTo(1));
        }
    }
}
