using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Dastardly.Data;

public class IndexedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ILisque<KeyValuePair<TKey, TValue>>, IEquatable<IDictionary<TKey, TValue>> where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> _dict;
    private readonly Lisque<KeyValuePair<TKey, TValue>> _lisque;

    public IndexedDictionary(IEqualityComparer<TKey>? comparer = null)
    {
        _dict = new Dictionary<TKey, TValue>(comparer);
        _lisque = new Lisque<KeyValuePair<TKey, TValue>>();
    }
    
    public IndexedDictionary(int capacity, IEqualityComparer<TKey>? comparer = null)
    {
        _dict = new Dictionary<TKey, TValue>(capacity, comparer);
        _lisque = new Lisque<KeyValuePair<TKey, TValue>>(capacity);
    }

    public IndexedDictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey>? comparer = null) :
        this(dictionary.Count, comparer)
    {
        foreach (var pair in dictionary)
        {
            TryAdd(pair);
        }
    }

    /// <summary>
    /// Creates an IndexedDictionary using a pair of IReadOnlyList s (one for keys, one for values), and optionally an
    /// IEqualityComparer.
    /// </summary>
    /// <param name="keys">Often an array of TKey items.</param>
    /// <param name="values">Often an array of TValue items.</param>
    /// <param name="comparer">The IEqualityComparer implementation to use when comparing keys, or null (the default) to
    /// use the default EqualityComparer for the type of the key.</param>
    public IndexedDictionary(IReadOnlyList<TKey> keys, IReadOnlyList<TValue> values, IEqualityComparer<TKey>? comparer = null) :
        this(Math.Min(keys.Count, values.Count), comparer)
    {
        var len = Math.Min(keys.Count, values.Count);
        for (var i = 0; i < len; i++)
        {
            TryAdd(keys[i], values[i]);
        }
    }

    public IndexedDictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection,
        IEqualityComparer<TKey>? comparer = null) :
        this((collection as ICollection<KeyValuePair<TKey, TValue>>)?.Count ?? 0, comparer)
    {
        foreach (var pair in collection)
        {
            TryAdd(pair);
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return _lisque.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_lisque).GetEnumerator();
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        if(_dict.TryAdd(item.Key, item.Value))
            _lisque.Add(item);
    }

    public bool TryAdd(KeyValuePair<TKey, TValue> item)
    {
        if (!_dict.TryAdd(item.Key, item.Value)) return false;
        _lisque.Add(item);
        return true;
    }

    public bool TryAdd(TKey key, TValue value)
    {
        if (!_dict.TryAdd(key, value)) return false;
        _lisque.Add(new KeyValuePair<TKey, TValue>(key, value));
        return true;
    }

    public void Clear()
    {
        _dict.Clear();
        _lisque.Clear();
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        return _dict.TryGetValue(item.Key, out var o) && ((o is not null && o.Equals(item.Value)) || o is null && item.Value is null);
        
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        _lisque.CopyTo(array, arrayIndex);
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        return _dict.Remove(item.Key) && _lisque.Remove(item);
    }

    public int Count => _lisque.Count;

    public bool IsReadOnly => _lisque.IsReadOnly;

    public int IndexOf(KeyValuePair<TKey, TValue> item)
    {
        return _lisque.IndexOf(item);
    }

    public void Insert(int index, KeyValuePair<TKey, TValue> item)
    {
        if(_dict.TryAdd(item.Key, item.Value)) 
            _lisque.Insert(index, item);
    }

    public void Insert(int index, TKey key, TValue value)
    {
        if(_dict.TryAdd(key, value)) 
            _lisque.Insert(index, new KeyValuePair<TKey, TValue>(key, value));
    }

    public void RemoveAt(int index)
    {
        var pair = _lisque.PopAt(index);
        _dict.Remove(pair.Key);
    }

    KeyValuePair<TKey, TValue> IList<KeyValuePair<TKey, TValue>>.this[int index]
    {
        get => _lisque[index];
        set => _lisque[index] = value;
    }

    public void PushFirst(KeyValuePair<TKey, TValue> item)
    {
        if(_dict.TryAdd(item.Key, item.Value)) 
            _lisque.PushFirst(item);
    }

    public void PushLast(KeyValuePair<TKey, TValue> item)
    {
        if(_dict.TryAdd(item.Key, item.Value))
            _lisque.PushLast(item);
    }

    public void PushFirst(TKey key, TValue value)
    {
        if(_dict.TryAdd(key, value)) 
            _lisque.PushFirst(new KeyValuePair<TKey, TValue>(key, value));
    }

    public void PushLast(TKey key, TValue value)
    {
        if(_dict.TryAdd(key, value)) 
            _lisque.PushLast(new KeyValuePair<TKey, TValue>(key, value));
    }

    public KeyValuePair<TKey, TValue> PopFirst()
    {
        KeyValuePair<TKey, TValue> pair = _lisque.PopFirst();
        _dict.Remove(pair.Key);
        return pair;
    }

    public KeyValuePair<TKey, TValue> PopLast()
    {
        KeyValuePair<TKey, TValue> pair = _lisque.PopLast();
        _dict.Remove(pair.Key);
        return pair;
    }

    public KeyValuePair<TKey, TValue> PopAt(int index)
    {
        KeyValuePair<TKey, TValue> pair = _lisque.PopAt(index);
        _dict.Remove(pair.Key);
        return pair;
    }

    public KeyValuePair<TKey, TValue> First
    {
        get => _lisque.First;
        set => _lisque.First = value;
    }

    public KeyValuePair<TKey, TValue> Last
    {
        get => _lisque.Last;
        set => _lisque.Last = value;
    }

    public void Add(TKey key, TValue value)
    {
        if(_dict.TryAdd(key, value))
            _lisque.Add(new KeyValuePair<TKey, TValue>(key, value));
    }

    public bool ContainsKey(TKey key)
    {
        return _dict.ContainsKey(key);
    }

    public bool Remove(TKey key)
    {
        if (!_dict.Remove(key)) return false;
        _lisque.RemoveFirst(pair => _dict.Comparer.Equals(pair.Key, key));
        return true;
    }

    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        return _dict.TryGetValue(key, out value);
    }

    /// <summary>
    /// Sorts the order of this IndexedDictionary with the default Comparer for keys. 
    /// </summary>
    public void SortByKey()
    {
        Comparer<TKey> comparer = Comparer<TKey>.Default;
        _lisque.Sort((a, b) => comparer.Compare(a.Key, b.Key));
    }

    /// <summary>
    /// Sorts the order of this IndexedDictionary with the given IComparer for keys. 
    /// </summary>
    public void SortByKey(IComparer<TKey> comparer)
    {
        _lisque.Sort((a, b) => comparer.Compare(a.Key, b.Key));
    }

    /// <summary>
    /// Sorts the order of this IndexedDictionary with the default Comparer for values. 
    /// </summary>
    public void SortByValue()
    {
        Comparer<TValue> comparer = Comparer<TValue>.Default;
        _lisque.Sort((a, b) => comparer.Compare(a.Value, b.Value));
    }

    /// <summary>
    /// Sorts the order of this IndexedDictionary with the given IComparer for values. 
    /// </summary>
    public void SortByValue(IComparer<TValue> comparer)
    {
        _lisque.Sort((a, b) => comparer.Compare(a.Value, b.Value));
    }

    /// <summary>
    /// Sorts the order of this IndexedDictionary with the default Comparer for keys. 
    /// </summary>
    /// <remarks>
    /// This simply calls <see cref="SortByKey()"/>.
    /// </remarks>
    public void Sort()
    { 
        SortByKey();        
    }

    /// <summary>
    ///  Sorts the order of this IndexedDictionary with the given IComparer of KeyValuePair entries.
    /// </summary>
    /// <param name="comparer">Any IComparer that can compare KeyValuePairs with the same TKey and TValue as this.</param>
    public void Sort(IComparer<KeyValuePair<TKey, TValue>> comparer)
    {
        _lisque.Sort(comparer);
    }

    /// <summary>
    /// Reverses the order of this IndexedDictionary. 
    /// </summary>
    /// <remarks>
    /// This runs in linear time and mutates this IndexedDictionary in-place.
    /// </remarks>
    public void Reverse()
    {
        _lisque.Reverse();
    }

    public TValue this[TKey key]
    {
        get => _dict[key];
        set
        {
            _dict[key] = value;
            var index = _lisque.FindIndex(match => match.Key.Equals(key));
            _lisque[index] = new KeyValuePair<TKey, TValue>(key, value);
        }
    }

    public TKey KeyAt(int index)
    {
        return _lisque[index].Key;
    }
    
    public TValue ValueAt(int index)
    {
        return _lisque[index].Value;
    }

    public void SetValueAt(int index, TValue value)
    {
        KeyValuePair<TKey, TValue> old = _lisque[index];
        _dict[old.Key] = value;
        _lisque[index] = new KeyValuePair<TKey, TValue>(old.Key, value);
    }

    public KeyValuePair<TKey, TValue> EntryAt(int index)
    {
        return _lisque[index];
    }

    public ICollection<TKey> Keys => new Lisque<TKey>(_lisque.Select(pair => pair.Key));

    public ICollection<TValue> Values => new Lisque<TValue>(_lisque.Select(pair => pair.Value));

    public bool Equals(IDictionary<TKey, TValue>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (Count != other.Count) return false;
        foreach (KeyValuePair<TKey, TValue> entry in _lisque)
        {
            if (!other.TryGetValue(entry.Key, out TValue? value) ||
                !EqualityComparer<TValue>.Default.Equals(value, entry.Value)) return false;
        }

        return true;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((IndexedDictionary<TKey, TValue>)obj);
    }

    public override int GetHashCode()
    {
        var hash = Count + 1;
        foreach (var pair in this)
        {
            hash += pair.Key.GetHashCode();
            if(pair.Value != null) 
                hash ^= pair.Value.GetHashCode();
        }
        return hash;
    }

    public static bool operator ==(IndexedDictionary<TKey, TValue>? left, IndexedDictionary<TKey, TValue>? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(IndexedDictionary<TKey, TValue>? left, IndexedDictionary<TKey, TValue>? right)
    {
        return !Equals(left, right);
    }

    public override string ToString()
    {
        return new StringBuilder(Count * 10).Append('{').AppendJoin(_lisque, ", ", false,
            (builder, pair) => builder.AppendPair(pair)).Append('}').ToString();
    }
    
    public string ToString(string entrySeparator, string kvSeparator = ", ",
        bool dictionaryBraces = true, bool entryBraces = true,
        Func<StringBuilder, TKey, StringBuilder>? keyAppender = null,
        Func<StringBuilder, TValue, StringBuilder>? valueAppender = null)
    {
        return AppendTo(
            new StringBuilder(Count * 10),
            entrySeparator, kvSeparator,
            dictionaryBraces, entryBraces,
            keyAppender, valueAppender).ToString();
    }
    
    public StringBuilder AppendTo(StringBuilder builder,
        string entrySeparator = ", ", string kvSeparator = ", ",
        bool dictionaryBraces = true, bool entryBraces = true,
        Func<StringBuilder, TKey, StringBuilder>? keyAppender = null,
        Func<StringBuilder, TValue, StringBuilder>? valueAppender = null)
    {
        if(dictionaryBraces) builder.Append('{');
        builder.AppendJoin(_lisque, entrySeparator, false,
            (sb, pair) => sb.AppendPair(pair, kvSeparator, entryBraces, keyAppender, valueAppender)); 
        if(dictionaryBraces) builder.Append('}');
        return builder;
    }

    /// <summary>
    /// Gets the direct backing Lisque of KeyValuePair entries this uses for its iteration order. Use this with caution.
    /// </summary>
    /// <remarks>
    /// This allows modifying the iteration order in ways that are normally invalid, such as adding duplicate keys or
    /// keys not present in the IndexedDictionary. This is meant to allow specialized operations like swapping the
    /// positions of entries, or shuffling the order.
    /// </remarks>
    public Lisque<KeyValuePair<TKey, TValue>> Order => _lisque;
}