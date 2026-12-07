using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001DB RID: 475
public class OfferChangesMap : IDisposable, IDictionary<string, MothershipEntitlementDeltaSummary>, ICollection<KeyValuePair<string, MothershipEntitlementDeltaSummary>>, IEnumerable<KeyValuePair<string, MothershipEntitlementDeltaSummary>>, IEnumerable
{
	// Token: 0x06003567 RID: 13671 RVA: 0x0004B00B File Offset: 0x0004920B
	internal OfferChangesMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003568 RID: 13672 RVA: 0x0004B027 File Offset: 0x00049227
	internal static HandleRef getCPtr(OfferChangesMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003569 RID: 13673 RVA: 0x0004B03E File Offset: 0x0004923E
	internal static HandleRef swigRelease(OfferChangesMap obj)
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

	// Token: 0x0600356A RID: 13674 RVA: 0x0004B078 File Offset: 0x00049278
	~OfferChangesMap()
	{
		this.Dispose(false);
	}

	// Token: 0x0600356B RID: 13675 RVA: 0x0004B0A8 File Offset: 0x000492A8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600356C RID: 13676 RVA: 0x0004B0B8 File Offset: 0x000492B8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferChangesMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700042A RID: 1066
	public MothershipEntitlementDeltaSummary this[string key]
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

	// Token: 0x0600356F RID: 13679 RVA: 0x0004B167 File Offset: 0x00049367
	public bool TryGetValue(string key, out MothershipEntitlementDeltaSummary value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x06003570 RID: 13680 RVA: 0x0004B181 File Offset: 0x00049381
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x06003571 RID: 13681 RVA: 0x0004B189 File Offset: 0x00049389
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x06003572 RID: 13682 RVA: 0x0004B18C File Offset: 0x0004938C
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

	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x06003573 RID: 13683 RVA: 0x0004B1D4 File Offset: 0x000493D4
	public ICollection<MothershipEntitlementDeltaSummary> Values
	{
		get
		{
			ICollection<MothershipEntitlementDeltaSummary> collection = new List<MothershipEntitlementDeltaSummary>();
			foreach (KeyValuePair<string, MothershipEntitlementDeltaSummary> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06003574 RID: 13684 RVA: 0x0004B22C File Offset: 0x0004942C
	public void Add(KeyValuePair<string, MothershipEntitlementDeltaSummary> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06003575 RID: 13685 RVA: 0x0004B27D File Offset: 0x0004947D
	public bool Remove(KeyValuePair<string, MothershipEntitlementDeltaSummary> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06003576 RID: 13686 RVA: 0x0004B297 File Offset: 0x00049497
	public bool Contains(KeyValuePair<string, MothershipEntitlementDeltaSummary> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06003577 RID: 13687 RVA: 0x0004B2B2 File Offset: 0x000494B2
	public void CopyTo(KeyValuePair<string, MothershipEntitlementDeltaSummary>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06003578 RID: 13688 RVA: 0x0004B2BC File Offset: 0x000494BC
	public void CopyTo(KeyValuePair<string, MothershipEntitlementDeltaSummary>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, MothershipEntitlementDeltaSummary>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06003579 RID: 13689 RVA: 0x0004B35C File Offset: 0x0004955C
	IEnumerator<KeyValuePair<string, MothershipEntitlementDeltaSummary>> IEnumerable<KeyValuePair<string, MothershipEntitlementDeltaSummary>>.GetEnumerator()
	{
		return new OfferChangesMap.OfferChangesMapEnumerator(this);
	}

	// Token: 0x0600357A RID: 13690 RVA: 0x0004B364 File Offset: 0x00049564
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new OfferChangesMap.OfferChangesMapEnumerator(this);
	}

	// Token: 0x0600357B RID: 13691 RVA: 0x0004B36C File Offset: 0x0004956C
	public OfferChangesMap.OfferChangesMapEnumerator GetEnumerator()
	{
		return new OfferChangesMap.OfferChangesMapEnumerator(this);
	}

	// Token: 0x0600357C RID: 13692 RVA: 0x0004B374 File Offset: 0x00049574
	public OfferChangesMap() : this(MothershipApiPINVOKE.new_OfferChangesMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600357D RID: 13693 RVA: 0x0004B38F File Offset: 0x0004958F
	public OfferChangesMap(OfferChangesMap other) : this(MothershipApiPINVOKE.new_OfferChangesMap__SWIG_1(OfferChangesMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600357E RID: 13694 RVA: 0x0004B3B0 File Offset: 0x000495B0
	private uint size()
	{
		uint result = MothershipApiPINVOKE.OfferChangesMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600357F RID: 13695 RVA: 0x0004B3CA File Offset: 0x000495CA
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.OfferChangesMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003580 RID: 13696 RVA: 0x0004B3E4 File Offset: 0x000495E4
	public void Clear()
	{
		MothershipApiPINVOKE.OfferChangesMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003581 RID: 13697 RVA: 0x0004B3FE File Offset: 0x000495FE
	private MothershipEntitlementDeltaSummary getitem(string key)
	{
		MothershipEntitlementDeltaSummary result = new MothershipEntitlementDeltaSummary(MothershipApiPINVOKE.OfferChangesMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003582 RID: 13698 RVA: 0x0004B41F File Offset: 0x0004961F
	private void setitem(string key, MothershipEntitlementDeltaSummary x)
	{
		MothershipApiPINVOKE.OfferChangesMap_setitem(this.swigCPtr, key, MothershipEntitlementDeltaSummary.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003583 RID: 13699 RVA: 0x0004B440 File Offset: 0x00049640
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.OfferChangesMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003584 RID: 13700 RVA: 0x0004B45B File Offset: 0x0004965B
	public void Add(string key, MothershipEntitlementDeltaSummary val)
	{
		MothershipApiPINVOKE.OfferChangesMap_Add(this.swigCPtr, key, MothershipEntitlementDeltaSummary.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003585 RID: 13701 RVA: 0x0004B47C File Offset: 0x0004967C
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.OfferChangesMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003586 RID: 13702 RVA: 0x0004B497 File Offset: 0x00049697
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.OfferChangesMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003587 RID: 13703 RVA: 0x0004B4B1 File Offset: 0x000496B1
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.OfferChangesMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003588 RID: 13704 RVA: 0x0004B4CC File Offset: 0x000496CC
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.OfferChangesMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000450 RID: 1104
	private HandleRef swigCPtr;

	// Token: 0x04000451 RID: 1105
	protected bool swigCMemOwn;

	// Token: 0x0200039E RID: 926
	public sealed class OfferChangesMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, MothershipEntitlementDeltaSummary>>, IDisposable
	{
		// Token: 0x060047C0 RID: 18368 RVA: 0x00077F22 File Offset: 0x00076122
		public OfferChangesMapEnumerator(OfferChangesMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060047C1 RID: 18369 RVA: 0x00077F64 File Offset: 0x00076164
		public KeyValuePair<string, MothershipEntitlementDeltaSummary> Current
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
				return (KeyValuePair<string, MothershipEntitlementDeltaSummary>)this.currentObject;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060047C2 RID: 18370 RVA: 0x00077FBE File Offset: 0x000761BE
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x00077FCC File Offset: 0x000761CC
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, MothershipEntitlementDeltaSummary>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x00078044 File Offset: 0x00076244
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x00078072 File Offset: 0x00076272
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000706 RID: 1798
		private OfferChangesMap collectionRef;

		// Token: 0x04000707 RID: 1799
		private IList<string> keyCollection;

		// Token: 0x04000708 RID: 1800
		private int currentIndex;

		// Token: 0x04000709 RID: 1801
		private object currentObject;

		// Token: 0x0400070A RID: 1802
		private int currentSize;
	}
}
