using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200024C RID: 588
public class StorefrontResultsMap : IDisposable, IDictionary<string, MothershipBoundOfferDisplay>, ICollection<KeyValuePair<string, MothershipBoundOfferDisplay>>, IEnumerable<KeyValuePair<string, MothershipBoundOfferDisplay>>, IEnumerable
{
	// Token: 0x06003BE7 RID: 15335 RVA: 0x0005CF98 File Offset: 0x0005B198
	internal StorefrontResultsMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BE8 RID: 15336 RVA: 0x0005CFB4 File Offset: 0x0005B1B4
	internal static HandleRef getCPtr(StorefrontResultsMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BE9 RID: 15337 RVA: 0x0005CFCB File Offset: 0x0005B1CB
	internal static HandleRef swigRelease(StorefrontResultsMap obj)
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

	// Token: 0x06003BEA RID: 15338 RVA: 0x0005D004 File Offset: 0x0005B204
	~StorefrontResultsMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06003BEB RID: 15339 RVA: 0x0005D034 File Offset: 0x0005B234
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003BEC RID: 15340 RVA: 0x0005D044 File Offset: 0x0005B244
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StorefrontResultsMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000529 RID: 1321
	public MothershipBoundOfferDisplay this[string key]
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

	// Token: 0x06003BEF RID: 15343 RVA: 0x0005D0F3 File Offset: 0x0005B2F3
	public bool TryGetValue(string key, out MothershipBoundOfferDisplay value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x1700052A RID: 1322
	// (get) Token: 0x06003BF0 RID: 15344 RVA: 0x0005D10D File Offset: 0x0005B30D
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700052B RID: 1323
	// (get) Token: 0x06003BF1 RID: 15345 RVA: 0x0005D115 File Offset: 0x0005B315
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700052C RID: 1324
	// (get) Token: 0x06003BF2 RID: 15346 RVA: 0x0005D118 File Offset: 0x0005B318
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

	// Token: 0x1700052D RID: 1325
	// (get) Token: 0x06003BF3 RID: 15347 RVA: 0x0005D160 File Offset: 0x0005B360
	public ICollection<MothershipBoundOfferDisplay> Values
	{
		get
		{
			ICollection<MothershipBoundOfferDisplay> collection = new List<MothershipBoundOfferDisplay>();
			foreach (KeyValuePair<string, MothershipBoundOfferDisplay> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06003BF4 RID: 15348 RVA: 0x0005D1B8 File Offset: 0x0005B3B8
	public void Add(KeyValuePair<string, MothershipBoundOfferDisplay> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06003BF5 RID: 15349 RVA: 0x0005D209 File Offset: 0x0005B409
	public bool Remove(KeyValuePair<string, MothershipBoundOfferDisplay> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06003BF6 RID: 15350 RVA: 0x0005D223 File Offset: 0x0005B423
	public bool Contains(KeyValuePair<string, MothershipBoundOfferDisplay> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06003BF7 RID: 15351 RVA: 0x0005D23E File Offset: 0x0005B43E
	public void CopyTo(KeyValuePair<string, MothershipBoundOfferDisplay>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06003BF8 RID: 15352 RVA: 0x0005D248 File Offset: 0x0005B448
	public void CopyTo(KeyValuePair<string, MothershipBoundOfferDisplay>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, MothershipBoundOfferDisplay>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06003BF9 RID: 15353 RVA: 0x0005D2E8 File Offset: 0x0005B4E8
	IEnumerator<KeyValuePair<string, MothershipBoundOfferDisplay>> IEnumerable<KeyValuePair<string, MothershipBoundOfferDisplay>>.GetEnumerator()
	{
		return new StorefrontResultsMap.StorefrontResultsMapEnumerator(this);
	}

	// Token: 0x06003BFA RID: 15354 RVA: 0x0005D2F0 File Offset: 0x0005B4F0
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new StorefrontResultsMap.StorefrontResultsMapEnumerator(this);
	}

	// Token: 0x06003BFB RID: 15355 RVA: 0x0005D2F8 File Offset: 0x0005B4F8
	public StorefrontResultsMap.StorefrontResultsMapEnumerator GetEnumerator()
	{
		return new StorefrontResultsMap.StorefrontResultsMapEnumerator(this);
	}

	// Token: 0x06003BFC RID: 15356 RVA: 0x0005D300 File Offset: 0x0005B500
	public StorefrontResultsMap() : this(MothershipApiPINVOKE.new_StorefrontResultsMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003BFD RID: 15357 RVA: 0x0005D31B File Offset: 0x0005B51B
	public StorefrontResultsMap(StorefrontResultsMap other) : this(MothershipApiPINVOKE.new_StorefrontResultsMap__SWIG_1(StorefrontResultsMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003BFE RID: 15358 RVA: 0x0005D33C File Offset: 0x0005B53C
	private uint size()
	{
		uint result = MothershipApiPINVOKE.StorefrontResultsMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003BFF RID: 15359 RVA: 0x0005D356 File Offset: 0x0005B556
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.StorefrontResultsMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C00 RID: 15360 RVA: 0x0005D370 File Offset: 0x0005B570
	public void Clear()
	{
		MothershipApiPINVOKE.StorefrontResultsMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C01 RID: 15361 RVA: 0x0005D38A File Offset: 0x0005B58A
	private MothershipBoundOfferDisplay getitem(string key)
	{
		MothershipBoundOfferDisplay result = new MothershipBoundOfferDisplay(MothershipApiPINVOKE.StorefrontResultsMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C02 RID: 15362 RVA: 0x0005D3AB File Offset: 0x0005B5AB
	private void setitem(string key, MothershipBoundOfferDisplay x)
	{
		MothershipApiPINVOKE.StorefrontResultsMap_setitem(this.swigCPtr, key, MothershipBoundOfferDisplay.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C03 RID: 15363 RVA: 0x0005D3CC File Offset: 0x0005B5CC
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.StorefrontResultsMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C04 RID: 15364 RVA: 0x0005D3E7 File Offset: 0x0005B5E7
	public void Add(string key, MothershipBoundOfferDisplay val)
	{
		MothershipApiPINVOKE.StorefrontResultsMap_Add(this.swigCPtr, key, MothershipBoundOfferDisplay.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C05 RID: 15365 RVA: 0x0005D408 File Offset: 0x0005B608
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.StorefrontResultsMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C06 RID: 15366 RVA: 0x0005D423 File Offset: 0x0005B623
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.StorefrontResultsMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C07 RID: 15367 RVA: 0x0005D43D File Offset: 0x0005B63D
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.StorefrontResultsMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C08 RID: 15368 RVA: 0x0005D458 File Offset: 0x0005B658
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.StorefrontResultsMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000538 RID: 1336
	private HandleRef swigCPtr;

	// Token: 0x04000539 RID: 1337
	protected bool swigCMemOwn;

	// Token: 0x020003C8 RID: 968
	public sealed class StorefrontResultsMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, MothershipBoundOfferDisplay>>, IDisposable
	{
		// Token: 0x06004882 RID: 18562 RVA: 0x00078F82 File Offset: 0x00077182
		public StorefrontResultsMapEnumerator(StorefrontResultsMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06004883 RID: 18563 RVA: 0x00078FC4 File Offset: 0x000771C4
		public KeyValuePair<string, MothershipBoundOfferDisplay> Current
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
				return (KeyValuePair<string, MothershipBoundOfferDisplay>)this.currentObject;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06004884 RID: 18564 RVA: 0x0007901E File Offset: 0x0007721E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x0007902C File Offset: 0x0007722C
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, MothershipBoundOfferDisplay>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x000790A4 File Offset: 0x000772A4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x000790D2 File Offset: 0x000772D2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400073F RID: 1855
		private StorefrontResultsMap collectionRef;

		// Token: 0x04000740 RID: 1856
		private IList<string> keyCollection;

		// Token: 0x04000741 RID: 1857
		private int currentIndex;

		// Token: 0x04000742 RID: 1858
		private object currentObject;

		// Token: 0x04000743 RID: 1859
		private int currentSize;
	}
}
