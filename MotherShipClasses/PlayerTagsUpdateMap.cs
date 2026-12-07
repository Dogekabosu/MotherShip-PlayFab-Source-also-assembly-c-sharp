using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001EB RID: 491
public class PlayerTagsUpdateMap : IDisposable, IDictionary<string, StringVector>, ICollection<KeyValuePair<string, StringVector>>, IEnumerable<KeyValuePair<string, StringVector>>, IEnumerable
{
	// Token: 0x060036DE RID: 14046 RVA: 0x0004E94D File Offset: 0x0004CB4D
	internal PlayerTagsUpdateMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036DF RID: 14047 RVA: 0x0004E969 File Offset: 0x0004CB69
	internal static HandleRef getCPtr(PlayerTagsUpdateMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036E0 RID: 14048 RVA: 0x0004E980 File Offset: 0x0004CB80
	internal static HandleRef swigRelease(PlayerTagsUpdateMap obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x060036E1 RID: 14049 RVA: 0x0004E9B8 File Offset: 0x0004CBB8
	~PlayerTagsUpdateMap()
	{
		this.Dispose(false);
	}

	// Token: 0x060036E2 RID: 14050 RVA: 0x0004E9E8 File Offset: 0x0004CBE8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060036E3 RID: 14051 RVA: 0x0004E9F8 File Offset: 0x0004CBF8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerTagsUpdateMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000461 RID: 1121
	public StringVector this[string key]
	{
		get
		{
			if (!this.ContainsKey(key))
			{
				throw new ArgumentOutOfRangeException("key", "The given key '" + key + "' was not present in the dictionary.");
			}
			return this.getitem(key);
		}
		set
		{
			this.setitem(key, value);
		}
	}

	// Token: 0x060036E6 RID: 14054 RVA: 0x0004EAA7 File Offset: 0x0004CCA7
	public bool TryGetValue(string key, out StringVector value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x17000462 RID: 1122
	// (get) Token: 0x060036E7 RID: 14055 RVA: 0x0004EAC1 File Offset: 0x0004CCC1
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000463 RID: 1123
	// (get) Token: 0x060036E8 RID: 14056 RVA: 0x0004EAC9 File Offset: 0x0004CCC9
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000464 RID: 1124
	// (get) Token: 0x060036E9 RID: 14057 RVA: 0x0004EACC File Offset: 0x0004CCCC
	public ICollection<string> Keys
	{
		get
		{
			ICollection<string> collection = new List<string>();
			int count = this.Count;
			if (count > 0)
			{
				IntPtr swigiterator = this.create_iterator_begin();
				for (int i = 0; i < count; i++)
				{
					collection.Add(this.get_next_key(swigiterator));
				}
				this.destroy_iterator(swigiterator);
			}
			return collection;
		}
	}

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x060036EA RID: 14058 RVA: 0x0004EB14 File Offset: 0x0004CD14
	public ICollection<StringVector> Values
	{
		get
		{
			ICollection<StringVector> collection = new List<StringVector>();
			foreach (KeyValuePair<string, StringVector> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x060036EB RID: 14059 RVA: 0x0004EB6C File Offset: 0x0004CD6C
	public void Add(KeyValuePair<string, StringVector> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x060036EC RID: 14060 RVA: 0x0004EBBD File Offset: 0x0004CDBD
	public bool Remove(KeyValuePair<string, StringVector> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x060036ED RID: 14061 RVA: 0x0004EBD7 File Offset: 0x0004CDD7
	public bool Contains(KeyValuePair<string, StringVector> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x060036EE RID: 14062 RVA: 0x0004EBF2 File Offset: 0x0004CDF2
	public void CopyTo(KeyValuePair<string, StringVector>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x060036EF RID: 14063 RVA: 0x0004EBFC File Offset: 0x0004CDFC
	public void CopyTo(KeyValuePair<string, StringVector>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex", "Value is less than zero");
		}
		if (array.Rank > 1)
		{
			throw new ArgumentException("Multi dimensional array.", "array");
		}
		if (arrayIndex + this.Count > array.Length)
		{
			throw new ArgumentException("Number of elements to copy is too large.");
		}
		IList<string> list = new List<string>(this.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			string key = list[i];
			array.SetValue(new KeyValuePair<string, StringVector>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x060036F0 RID: 14064 RVA: 0x0004EC9C File Offset: 0x0004CE9C
	IEnumerator<KeyValuePair<string, StringVector>> IEnumerable<KeyValuePair<string, StringVector>>.GetEnumerator()
	{
		return new PlayerTagsUpdateMap.PlayerTagsUpdateMapEnumerator(this);
	}

	// Token: 0x060036F1 RID: 14065 RVA: 0x0004ECA4 File Offset: 0x0004CEA4
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new PlayerTagsUpdateMap.PlayerTagsUpdateMapEnumerator(this);
	}

	// Token: 0x060036F2 RID: 14066 RVA: 0x0004ECAC File Offset: 0x0004CEAC
	public PlayerTagsUpdateMap.PlayerTagsUpdateMapEnumerator GetEnumerator()
	{
		return new PlayerTagsUpdateMap.PlayerTagsUpdateMapEnumerator(this);
	}

	// Token: 0x060036F3 RID: 14067 RVA: 0x0004ECB4 File Offset: 0x0004CEB4
	public PlayerTagsUpdateMap() : this(MothershipApiPINVOKE.new_PlayerTagsUpdateMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060036F4 RID: 14068 RVA: 0x0004ECCF File Offset: 0x0004CECF
	public PlayerTagsUpdateMap(PlayerTagsUpdateMap other) : this(MothershipApiPINVOKE.new_PlayerTagsUpdateMap__SWIG_1(PlayerTagsUpdateMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060036F5 RID: 14069 RVA: 0x0004ECF0 File Offset: 0x0004CEF0
	private uint size()
	{
		uint result = MothershipApiPINVOKE.PlayerTagsUpdateMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036F6 RID: 14070 RVA: 0x0004ED0A File Offset: 0x0004CF0A
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.PlayerTagsUpdateMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036F7 RID: 14071 RVA: 0x0004ED24 File Offset: 0x0004CF24
	public void Clear()
	{
		MothershipApiPINVOKE.PlayerTagsUpdateMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060036F8 RID: 14072 RVA: 0x0004ED3E File Offset: 0x0004CF3E
	private StringVector getitem(string key)
	{
		StringVector result = new StringVector(MothershipApiPINVOKE.PlayerTagsUpdateMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036F9 RID: 14073 RVA: 0x0004ED5F File Offset: 0x0004CF5F
	private void setitem(string key, StringVector x)
	{
		MothershipApiPINVOKE.PlayerTagsUpdateMap_setitem(this.swigCPtr, key, StringVector.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060036FA RID: 14074 RVA: 0x0004ED80 File Offset: 0x0004CF80
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.PlayerTagsUpdateMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036FB RID: 14075 RVA: 0x0004ED9B File Offset: 0x0004CF9B
	public void Add(string key, StringVector val)
	{
		MothershipApiPINVOKE.PlayerTagsUpdateMap_Add(this.swigCPtr, key, StringVector.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060036FC RID: 14076 RVA: 0x0004EDBC File Offset: 0x0004CFBC
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.PlayerTagsUpdateMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036FD RID: 14077 RVA: 0x0004EDD7 File Offset: 0x0004CFD7
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.PlayerTagsUpdateMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036FE RID: 14078 RVA: 0x0004EDF1 File Offset: 0x0004CFF1
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.PlayerTagsUpdateMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036FF RID: 14079 RVA: 0x0004EE0C File Offset: 0x0004D00C
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.PlayerTagsUpdateMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000472 RID: 1138
	private HandleRef swigCPtr;

	// Token: 0x04000473 RID: 1139
	protected bool swigCMemOwn;

	// Token: 0x020003A5 RID: 933
	public sealed class PlayerTagsUpdateMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, StringVector>>, IDisposable
	{
		// Token: 0x060047E8 RID: 18408 RVA: 0x000786A2 File Offset: 0x000768A2
		public PlayerTagsUpdateMapEnumerator(PlayerTagsUpdateMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060047E9 RID: 18409 RVA: 0x000786E4 File Offset: 0x000768E4
		public KeyValuePair<string, StringVector> Current
		{
			get
			{
				if (this.currentIndex == -1)
				{
					throw new InvalidOperationException("Enumeration not started.");
				}
				if (this.currentIndex > this.currentSize - 1)
				{
					throw new InvalidOperationException("Enumeration finished.");
				}
				if (this.currentObject == null)
				{
					throw new InvalidOperationException("Collection modified.");
				}
				return (KeyValuePair<string, StringVector>)this.currentObject;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060047EA RID: 18410 RVA: 0x0007873E File Offset: 0x0007693E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047EB RID: 18411 RVA: 0x0007874C File Offset: 0x0007694C
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, StringVector>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x060047EC RID: 18412 RVA: 0x000787C4 File Offset: 0x000769C4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047ED RID: 18413 RVA: 0x000787F2 File Offset: 0x000769F2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000720 RID: 1824
		private PlayerTagsUpdateMap collectionRef;

		// Token: 0x04000721 RID: 1825
		private IList<string> keyCollection;

		// Token: 0x04000722 RID: 1826
		private int currentIndex;

		// Token: 0x04000723 RID: 1827
		private object currentObject;

		// Token: 0x04000724 RID: 1828
		private int currentSize;
	}
}
