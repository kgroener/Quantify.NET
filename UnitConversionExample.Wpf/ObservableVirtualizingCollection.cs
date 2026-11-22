using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Windows.Threading;

namespace UnitConversionExample.Wpf
{
    internal class LazyCollectionView<T> : CollectionView
    {
        private readonly int _batchSize;
        private readonly IEnumerator<T> _enumerator;
        private readonly ObservableCollection<T> _items;
        private bool _isExhausted;
        private bool _loadPending;

        public LazyCollectionView(IEnumerable<T> collection, int batchSize = 100)
            : this(collection, batchSize, new ObservableCollection<T>())
        {
        }

        private LazyCollectionView(IEnumerable<T> collection, int batchSize, ObservableCollection<T> items)
            : base(items)
        {
            ArgumentNullException.ThrowIfNull(collection);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize);
            _batchSize = batchSize;
            _items = items;
            _enumerator = collection.GetEnumerator();
            LoadMoreItems();
        }

        public override object GetItemAt(int index)
        {
            object item = base.GetItemAt(index);
            if (index >= _items.Count - Math.Max(1, _items.Count / 5))
            {
                RequestMoreItems();
            }
            return item;
        }

        public void RequestMoreItems()
        {
            if (_isExhausted || _loadPending)
                return;

            _loadPending = true;
            Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            {
                try
                {
                    LoadMoreItems();
                }
                finally
                {
                    _loadPending = false;
                }
            }));
        }

        private void LoadMoreItems()
        {
            for (int i = 0; i < _batchSize; i++)
            {
                if (!_enumerator.MoveNext())
                {
                    _isExhausted = true;
                    _enumerator.Dispose();
                    break;
                }
                _items.Add(_enumerator.Current);
            }
        }
    }
}
