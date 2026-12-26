using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
#if NET9_0_OR_GREATER
using System.Threading;
#endif
using OutWit.Common.Interfaces;

namespace OutWit.Common.MVVM.Collections
{
    /// <summary>
    /// Sorted collection that observes property changes of its items.
    /// When any item's property changes, CollectionContentChanged event is raised.
    /// </summary>
    /// <typeparam name="TKey">The type of keys in the collection</typeparam>
    /// <typeparam name="TValue">The type of values in the collection (must implement INotifyPropertyChanged)</typeparam>
    public class ObservableSortedCollection<TKey, TValue> : SortedCollection<TKey, TValue>, INotifyCollectionContentChanged
        where TKey : notnull
        where TValue : class, INotifyPropertyChanged
    {
        #region Events
        
        public event NotifyCollectionContentChangedEventHandler? CollectionContentChanged;

        #endregion

        #region Fields

#if NET9_0_OR_GREATER
        private readonly Lock m_subscriptionLock = new Lock();
#else
        private readonly object m_subscriptionLock = new object();
#endif

        #endregion

        #region Constructors

        public ObservableSortedCollection(Func<TValue, TKey> keyGetter) : base(keyGetter)
        {
        }

        public ObservableSortedCollection(Func<TValue, TKey> keyGetter, IEnumerable<TValue> values) : 
            base(keyGetter)
        {
            if (values != null)
                Reset(values);
        }

        #endregion

        #region Functions

        /// <summary>
        /// Puts other items in the place of those the collection holds, and observes them from now on
        /// in the place of the others.
        /// </summary>
        /// <param name="values">The items to hold from now on.</param>
        /// <exception cref="ArgumentNullException"><paramref name="values"/> is null.</exception>
        /// <exception cref="ArgumentException">Two items have one key. The collection stays as it was.</exception>
        public override void Reset(IEnumerable<TValue> values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            // once: what is made anew at every pass would be observed in one copy and held in another
            var items = values.ToList();
            var before = Values;

            SubscribeToItems(items);

            try
            {
                base.Reset(items);
            }
            finally
            {
                UnsubscribeFromAbsent(before.Concat(items));
            }
        }

        public override void Add(TValue value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            SubscribeToItems(new[] { value });

            try
            {
                base.Add(value);
            }
            catch
            {
                UnsubscribeFromAbsent(new[] { value });
                throw;
            }
        }

        public override void Add(IReadOnlyCollection<TValue> items)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            foreach (var value in items)
            {
                if (value == null)
                    throw new ArgumentException("Item cannot be null", nameof(items));
            }

            SubscribeToItems(items);

            try
            {
                base.Add(items);
            }
            catch
            {
                UnsubscribeFromAbsent(items);
                throw;
            }
        }

        public override void Clear()
        {
            var values = Values;

            lock (m_subscriptionLock)
            {
                foreach (var value in values)
                {
                    if (value != null)
                        value.PropertyChanged -= OnItemPropertyChanged;
                }
            }

            base.Clear();
        }

        public override TValue? Remove(TKey key)
        {
            var value = base.Remove(key);

            if (value != null)
            {
                lock (m_subscriptionLock)
                {
                    value.PropertyChanged -= OnItemPropertyChanged;
                }
            }

            return value;
        }

        public override TValue RemoveAt(int index)
        {
            var value = base.RemoveAt(index);

            if (value != null)
            {
                lock (m_subscriptionLock)
                {
                    value.PropertyChanged -= OnItemPropertyChanged;
                }
            }

            return value;
        }

        public override void Remove(IReadOnlyCollection<TValue> values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            lock (m_subscriptionLock)
            {
                foreach (var value in values)
                {
                    if (value != null)
                        value.PropertyChanged -= OnItemPropertyChanged;
                }
            }

            base.Remove(values);
        }

        private void SubscribeToItems(IEnumerable<TValue> items)
        {
            if (items == null)
                return;

            lock (m_subscriptionLock)
            {
                foreach (var item in items)
                {
                    if (item == null)
                        continue;

                    // once for an item, also when the same one is offered again
                    item.PropertyChanged -= OnItemPropertyChanged;
                    item.PropertyChanged += OnItemPropertyChanged;
                }
            }
        }

        /// <summary>
        /// Lets go of those of the items that the collection does not hold: what an addition that
        /// failed left outside, and what a reset put out. What it holds stays observed: the part of
        /// a batch taken before the refusal, and an item that was in it already.
        /// </summary>
        private void UnsubscribeFromAbsent(IEnumerable<TValue> items)
        {
            var held = new HashSet<TValue>(Values, EqualityComparerReference<TValue>.Instance);

            lock (m_subscriptionLock)
            {
                foreach (var item in items)
                {
                    if (item != null && !held.Contains(item))
                        item.PropertyChanged -= OnItemPropertyChanged;
                }
            }
        }

        #endregion

        #region Event Handlers

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            CollectionContentChanged?.Invoke(sender, e);
        }

        #endregion
    }
}
