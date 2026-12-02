using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GDF.ConfigRepository.Tests.EditMode
{
    /// <summary>Keyless sheets: a table keeps rows in sheet order, settings take exactly one row.</summary>
    public sealed class ConfigTableTests
    {
        private TestRowTable _table;
        private TestSettingsAsset _settings;

        [SetUp]
        public void SetUp()
        {
            _table = ScriptableObject.CreateInstance<TestRowTable>();
            _settings = ScriptableObject.CreateInstance<TestSettingsAsset>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_table);
            Object.DestroyImmediate(_settings);
        }

        [Test]
        public void Table_StartsEmpty()
        {
            Assert.That(_table.Count, Is.EqualTo(0));
            Assert.That(_table.Rows, Is.Empty);
        }

        [Test]
        public void Table_TrySetRows_KeepsSheetOrder()
        {
            IConfigRowsImportTarget target = _table;
            TestRow first = new TestRow { Weight = 3 };
            TestRow second = new TestRow { Weight = 1 };

            Assert.That(target.TrySetRows(new object[] { first, second }), Is.True);

            Assert.That(_table.Count, Is.EqualTo(2));
            Assert.That(_table[0], Is.SameAs(first));
            Assert.That(_table[1], Is.SameAs(second));
            Assert.That(target.Rows, Is.EqualTo(new object[] { first, second }));
            Assert.That(target.IsSingleRow, Is.False);
            Assert.That(target.RowType, Is.EqualTo(typeof(TestRow)));
        }

        [Test]
        public void Table_TrySetRows_RejectsNullAndForeignRows_AndKeepsOldRows()
        {
            IConfigRowsImportTarget target = _table;
            TestRow kept = new TestRow();
            target.TrySetRows(new object[] { kept });

            Assert.That(target.TrySetRows(new object[] { new TestRow(), null }), Is.False);
            Assert.That(target.TrySetRows(new object[] { "row" }), Is.False);
            Assert.That(target.TrySetRows(null), Is.False);
            Assert.That(_table.Rows, Is.EqualTo(new[] { kept }));
        }

        [Test]
        public void Settings_HasDefaultValue()
        {
            Assert.That(_settings.Value, Is.Not.Null);
            Assert.That(((IConfigRowsImportTarget)_settings).IsSingleRow, Is.True);
        }

        [Test]
        public void Settings_TrySetRows_TakesExactlyOneRow()
        {
            IConfigRowsImportTarget target = _settings;
            TestRow row = new TestRow { Weight = 7 };

            Assert.That(target.TrySetRows(new object[0]), Is.False);
            Assert.That(target.TrySetRows(new object[] { new TestRow(), new TestRow() }), Is.False);
            Assert.That(target.TrySetRows(new List<object> { row }), Is.True);

            Assert.That(_settings.Value, Is.SameAs(row));
            Assert.That(target.Rows, Is.EqualTo(new object[] { row }));
        }
    }
}
