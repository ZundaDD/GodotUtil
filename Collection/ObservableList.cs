using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GodotUtil.Collection;

/// <summary>
/// 可订阅变动事件的列表
/// </summary>
public class ObservableList<T> : Collection<T>
{
    public ObservableList() { }

    public ObservableList(IEnumerable<T> collection) : base(new List<T>(collection ?? throw new ArgumentNullException(nameof(collection)))) { }

    public ObservableList(List<T> list) : base(new List<T>(list ?? throw new ArgumentNullException(nameof(list)))) { }

    /// <summary>
    /// Invoked when <see cref="Collection{T}.Clear"/> called
    /// </summary>
    public Action OnCollectionCleared;
    protected override void ClearItems()
    {
        base.ClearItems();
        OnCollectionCleared?.Invoke();
    }

    /// <summary>
    /// Invoked when an item is replaced via indexer (e.g., list[0] = newItem)
    /// Parameters: Index, OldItem, NewItem
    /// </summary>
    public Action<int, T, T> OnCollectionItemChanged;
    protected override void SetItem(int index, T item)
    {
        T oldItem = this[index];
        base.SetItem(index, item);
        OnCollectionItemChanged?.Invoke(index, oldItem, item);
    }

    /// <summary>
    /// Invoked when <see cref="Collection{T}.Remove(T)"/> or <see cref="Collection{T}.RemoveAt(int)"/> called
    /// </summary>

    public Action<int, T> OnCollectionRemoved;
    protected override void RemoveItem(int index)
    {
        T removedItem = this[index];
        base.RemoveItem(index);
        OnCollectionRemoved?.Invoke(index, removedItem);
    }

    /// <summary>
    /// Invoked when <see cref="Collection{T}.Add(T)"/> or <see cref="Collection{T}.Insert(int, T)"/> called
    /// </summary>
    public Action<int, T> OnCollectionInserted;
    protected override void InsertItem(int index, T item)
    {
        base.InsertItem(index, item);
        OnCollectionInserted?.Invoke(index, item);
    }

    public void AddRange(IEnumerable<T> collection)
    {
        if (collection == null) throw new ArgumentNullException(nameof(collection));
        foreach (var item in collection)
        {
            Add(item);
        }
    }

    public int RemoveAll(Predicate<T> match)
    {
        if (match == null) throw new ArgumentNullException(nameof(match));

        int count = 0;
        for (int i = Count - 1; i >= 0; i--)
        {
            if (match(this[i]))
            {
                RemoveAt(i);
                count++;
            }
        }
        return count;
    }

    public void Reset(IEnumerable<T> newItems)
    {
        Clear();
        foreach (var item in newItems)
        {
            Add(item);
        }
    }

    /// <summary>
    /// Invoked when <see cref="Sort()"/> or <see cref="Sort(Comparison{T})"/> or <see cref="Sort(IComparer{T})"/> called
    /// </summary>
    public Action OnCollectionSorted;

    public void Sort() => Sort(Comparer<T>.Default);

    public void Sort(IComparer<T> comparer) => Sort(comparer.Compare);

    public void Sort(Comparison<T> comparison)
    {
        if (comparison == null) throw new ArgumentNullException(nameof(comparison));

        var sortedList = new List<T>(this.Items);
        if (sortedList.Count < 2)
        {
            OnCollectionSorted?.Invoke();
            return;
        }
        sortedList.Sort(comparison);

        for (int i = 0; i < sortedList.Count; i++) this.Items[i] = sortedList[i];

        OnCollectionSorted?.Invoke();
    }

    private List<T> InnerList => (List<T>)this.Items;

    public T Find(Predicate<T> match)
    {
        if (match == null) throw new ArgumentNullException(nameof(match));
        return InnerList.Find(match);
    }

    public List<T> FindAll(Predicate<T> match)
    {
        if (match == null) throw new ArgumentNullException(nameof(match));
        return InnerList.FindAll(match);
    }

    public int FindIndex(Predicate<T> match)
    {
        if (match == null) throw new ArgumentNullException(nameof(match));
        return InnerList.FindIndex(match);
    }

    public bool Exists(Predicate<T> match)
    {
        if (match == null) throw new ArgumentNullException(nameof(match));
        return InnerList.Exists(match);
    }

    public void ForEach(Action<T> action)
    {
        if (action == null) throw new ArgumentNullException(nameof(action));
        InnerList.ForEach(action);
    }
}
