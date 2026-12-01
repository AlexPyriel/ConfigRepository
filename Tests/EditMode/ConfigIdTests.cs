using System.Collections.Generic;
using NUnit.Framework;

namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>Equality of typed IDs: by text, with null and empty as the same empty ID.</summary>
    public sealed class ConfigIdTests
    {
        [Test]
        public void SameText_IsEqual_AndFindsInHashSet()
        {
            HashSet<TestItemId> set = new HashSet<TestItemId> { new TestItemId("sword") };

            Assert.That(new TestItemId("sword") == new TestItemId("sword"), Is.True);
            Assert.That(new TestItemId("sword").Equals(new TestItemId("sword")), Is.True);
            Assert.That(set.Contains(new TestItemId("sword")), Is.True);
        }

        [Test]
        public void DifferentText_IsNotEqual()
        {
            Assert.That(new TestItemId("sword") != new TestItemId("Sword"), Is.True);
        }

        [Test]
        public void NullReference_NullText_AndEmptyText_AreTheSameEmptyId()
        {
            TestItemId nullText = new TestItemId(null);
            TestItemId emptyText = new TestItemId(string.Empty);

            Assert.That(nullText == emptyText, Is.True);
            Assert.That(nullText == null, Is.True);
            Assert.That(nullText.Equals(null), Is.True);
            Assert.That(nullText.GetHashCode(), Is.EqualTo(emptyText.GetHashCode()));
            Assert.That(nullText.Value, Is.EqualTo(string.Empty));
            Assert.That(nullText.IsEmpty, Is.True);
        }

        [Test]
        public void IsNullOrEmpty_CoversNullReferenceAndEmptyId()
        {
            Assert.That(TestItemId.IsNullOrEmpty(null), Is.True);
            Assert.That(TestItemId.IsNullOrEmpty(new TestItemId(string.Empty)), Is.True);
            Assert.That(TestItemId.IsNullOrEmpty(new TestItemId("sword")), Is.False);
        }

        [Test]
        public void ToString_ReturnsText()
        {
            Assert.That(new TestItemId("sword").ToString(), Is.EqualTo("sword"));
        }
    }
}
