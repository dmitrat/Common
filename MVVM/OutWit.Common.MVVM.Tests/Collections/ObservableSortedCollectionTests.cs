using NUnit.Framework;
using OutWit.Common.MVVM.Collections;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OutWit.Common.MVVM.Tests.Collections
{
    [TestFixture]
    public class ObservableSortedCollectionTests
    {
        #region Test Data

        private class ObservableItem : INotifyPropertyChanged
        {
            private int m_id;
            private string m_name = "";

            public int Id
            {
                get => m_id;
                set
                {
                    m_id = value;
                    OnPropertyChanged();
                }
            }

            public string Name
            {
                get => m_name;
                set
                {
                    m_name = value;
                    OnPropertyChanged();
                }
            }

            public event PropertyChangedEventHandler? PropertyChanged;

            protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion

        #region Constructor Tests

        [Test]
        public void ConstructorSubscribesToItemsTest()
        {
            var items = new[]
            {
                new ObservableItem { Id = 1, Name = "Item1" },
                new ObservableItem { Id = 2, Name = "Item2" }
            };

            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id, items);
            var eventRaised = false;

            collection.CollectionContentChanged += (_, _) => eventRaised = true;

            items[0].Name = "Modified";

            Assert.That(eventRaised, Is.True);
        }

        #endregion

        #region Add Tests

        [Test]
        public void AddSubscribesToItemPropertyChangedTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "Test" };
            var eventRaised = false;

            collection.Add(item);
            collection.CollectionContentChanged += (_, _) => eventRaised = true;

            item.Name = "Modified";

            Assert.That(eventRaised, Is.True);
        }

        [Test]
        public void AddMultipleSubscribesToAllItemsTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var items = new[]
            {
                new ObservableItem { Id = 1, Name = "Item1" },
                new ObservableItem { Id = 2, Name = "Item2" }
            };
            var eventCount = 0;

            collection.Add(items);
            collection.CollectionContentChanged += (_, _) => eventCount++;

            items[0].Name = "Modified1";
            items[1].Name = "Modified2";

            Assert.That(eventCount, Is.EqualTo(2));
        }

        [Test]
        public void CollectionContentChangedProvidesCorrectSenderTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "Test" };
            object? eventSender = null;

            collection.Add(item);
            collection.CollectionContentChanged += (sender, _) => eventSender = sender;

            item.Name = "Modified";

            Assert.That(eventSender, Is.EqualTo(item));
        }

        [Test]
        public void CollectionContentChangedProvidesCorrectPropertyNameTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "Test" };
            string? propertyName = null;

            collection.Add(item);
            collection.CollectionContentChanged += (_, e) => propertyName = e.PropertyName;

            item.Name = "Modified";

            Assert.That(propertyName, Is.EqualTo(nameof(ObservableItem.Name)));
        }

        #endregion

        #region Refusal Tests

        [Test]
        public void ItemRefusedForItsKeyIsNotObservedTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var held = new ObservableItem { Id = 1, Name = "held" };
            var refused = new ObservableItem { Id = 1, Name = "refused" };
            var senders = new List<object?>();
            collection.Add(held);
            collection.CollectionContentChanged += (sender, _) => senders.Add(sender);

            Assert.That(() => collection.Add(refused), Throws.ArgumentException);

            refused.Name = "changed";
            held.Name = "changed";

            Assert.That(senders, Is.EqualTo(new object[] { held }));
        }

        [Test]
        public void ItemOfferedAgainIsStillObservedOnceTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "item" };
            var raised = 0;
            collection.Add(item);
            collection.CollectionContentChanged += (_, _) => raised++;

            Assert.That(() => collection.Add(item), Throws.ArgumentException);

            item.Name = "changed";

            Assert.That(raised, Is.EqualTo(1));
        }

        [Test]
        public void BatchThatIsRefusedIsObservedAsFarAsItIsHeldTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var held = new ObservableItem { Id = 1, Name = "held" };
            var taken = new ObservableItem { Id = 2, Name = "taken" };
            var refused = new ObservableItem { Id = 1, Name = "refused" };
            var never = new ObservableItem { Id = 3, Name = "never reached" };
            var senders = new List<object?>();
            collection.Add(held);
            collection.CollectionContentChanged += (sender, _) => senders.Add(sender);

            Assert.That(() => collection.Add(new[] { taken, refused, never }), Throws.ArgumentException);

            foreach (var item in new[] { held, taken, refused, never })
                item.Name = "changed";

            Assert.That(senders, Is.EqualTo(collection.Values));
        }

        [Test]
        public void BatchWithANullIsNotObservedAtAllTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "item" };
            var raised = 0;
            collection.CollectionContentChanged += (_, _) => raised++;

            Assert.That(() => collection.Add(new[] { item, null! }), Throws.ArgumentException);

            item.Name = "changed";

            Assert.That(raised, Is.Zero);
        }

        #endregion

        #region Reset Tests

        [Test]
        public void ResetObservesTheNewItemsTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "item" };
            var senders = new List<object?>();
            collection.CollectionContentChanged += (sender, _) => senders.Add(sender);

            collection.Reset(new[] { item });
            item.Name = "changed";

            Assert.That(senders, Is.EqualTo(new object[] { item }));
        }

        [Test]
        public void ResetLetsGoOfTheOldItemsTest()
        {
            var stays = new ObservableItem { Id = 1, Name = "stays" };
            var goes = new ObservableItem { Id = 2, Name = "goes" };
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id, new[] { stays, goes });
            var senders = new List<object?>();
            collection.CollectionContentChanged += (sender, _) => senders.Add(sender);

            collection.Reset(new[] { stays });
            goes.Name = "changed";
            stays.Name = "changed";

            Assert.That(senders, Is.EqualTo(new object[] { stays }));
        }

        [Test]
        public void ResetThatIsRefusedLeavesTheOldItemsObservedTest()
        {
            var held = new ObservableItem { Id = 1, Name = "held" };
            var first = new ObservableItem { Id = 2, Name = "first" };
            var second = new ObservableItem { Id = 2, Name = "second" };
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id, new[] { held });
            var senders = new List<object?>();
            collection.CollectionContentChanged += (sender, _) => senders.Add(sender);

            Assert.That(() => collection.Reset(new[] { first, second }), Throws.ArgumentException);

            foreach (var item in new[] { first, second, held })
                item.Name = "changed";

            Assert.That(collection.Values, Is.EqualTo(new[] { held }));
            Assert.That(senders, Is.EqualTo(new object[] { held }));
        }

        [Test]
        public void ConstructorObservesWhatItHoldsWhenItemsAreMadeAnewAtEveryPassTest()
        {
            var items = Enumerable.Range(1, 2).Select(id => new ObservableItem { Id = id, Name = "item" });
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id, items);
            var raised = 0;
            collection.CollectionContentChanged += (_, _) => raised++;

            foreach (var item in collection.Values)
                item.Name = "changed";

            Assert.That(raised, Is.EqualTo(2));
        }

        #endregion

        #region Remove Tests

        [Test]
        public void RemoveUnsubscribesFromItemTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "Test" };
            var eventRaised = false;

            collection.Add(item);
            collection.Remove(1);
            collection.CollectionContentChanged += (_, _) => eventRaised = true;

            item.Name = "Modified";

            Assert.That(eventRaised, Is.False);
        }

        [Test]
        public void RemoveAtUnsubscribesFromItemTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item = new ObservableItem { Id = 1, Name = "Test" };
            var eventRaised = false;

            collection.Add(item);
            collection.RemoveAt(0);
            collection.CollectionContentChanged += (_, _) => eventRaised = true;

            item.Name = "Modified";

            Assert.That(eventRaised, Is.False);
        }

        [Test]
        public void RemoveMultipleUnsubscribesFromAllItemsTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var items = new[]
            {
                new ObservableItem { Id = 1, Name = "Item1" },
                new ObservableItem { Id = 2, Name = "Item2" }
            };
            var eventCount = 0;

            collection.Add(items);
            collection.Remove(items);
            collection.CollectionContentChanged += (_, _) => eventCount++;

            items[0].Name = "Modified1";
            items[1].Name = "Modified2";

            Assert.That(eventCount, Is.EqualTo(0));
        }

        #endregion

        #region Clear Tests

        [Test]
        public void ClearUnsubscribesFromAllItemsTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var items = new[]
            {
                new ObservableItem { Id = 1, Name = "Item1" },
                new ObservableItem { Id = 2, Name = "Item2" }
            };
            var eventCount = 0;

            collection.Add(items);
            collection.Clear();
            collection.CollectionContentChanged += (_, _) => eventCount++;

            items[0].Name = "Modified1";
            items[1].Name = "Modified2";

            Assert.That(eventCount, Is.EqualTo(0));
        }

        #endregion

        #region Multiple Items Tests

        [Test]
        public void MultipleItemsCanRaiseEventsIndependentlyTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);
            var item1 = new ObservableItem { Id = 1, Name = "Item1" };
            var item2 = new ObservableItem { Id = 2, Name = "Item2" };
            var eventCount = 0;

            collection.Add(item1);
            collection.Add(item2);
            collection.CollectionContentChanged += (_, _) => eventCount++;

            item1.Name = "Modified1";
            item1.Id = 10;
            item2.Name = "Modified2";

            Assert.That(eventCount, Is.EqualTo(3));
        }

        #endregion

        #region Backward Compatibility Tests

        [Test]
        public void ObservableSortedCollectionWorksCorrectlyTest()
        {
            var collection = new ObservableSortedCollection<int, ObservableItem>(x => x.Id);

            var item = new ObservableItem { Id = 1, Name = "Test" };
            var eventRaised = false;

            collection.Add(item);
            collection.CollectionContentChanged += (_, _) => eventRaised = true;

            item.Name = "Modified";

            Assert.That(eventRaised, Is.True);
        }

        #endregion
    }
}
