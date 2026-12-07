using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001F5 RID: 501
public class PurchaseChangesMap : IDisposable, IDictionary<string, MothershipEntitlementUpdate>, ICollection<KeyValuePair<string, MothershipEntitlementUpdate>>, IEnumerable<KeyValuePair<string, MothershipEntitlementUpdate>>, IEnumerable
{
	// Token: 0x060037FC RID: 14332 RVA: 0x00051277 File Offset: 0x0004F477
	internal PurchaseChangesMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060037FD RID: 14333 RVA: 0x00051293 File Offset: 0x0004F493
	internal static HandleRef getCPtr(PurchaseChangesMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060037FE RID: 14334 RVA: 0x000512AA File Offset: 0x0004F4AA
	internal static HandleRef swigRelease(PurchaseChangesMap obj)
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

	// Token: 0x060037FF RID: 14335 RVA: 0x000512E4 File Offset: 0x0004F4E4
	~PurchaseChangesMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06003800 RID: 14336 RVA: 0x00051314 File Offset: 0x0004F514
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003801 RID: 14337 RVA: 0x00051324 File Offset: 0x0004F524
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PurchaseChangesMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000497 RID: 1175
	public MothershipEntitlementUpdate this[string key]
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

	// Token: 0x06003804 RID: 14340 RVA: 0x000513D3 File Offset: 0x0004F5D3
	public bool TryGetValue(string key, out MothershipEntitlementUpdate value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x17000498 RID: 1176
	// (get) Token: 0x06003805 RID: 14341 RVA: 0x000513ED File Offset: 0x0004F5ED
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000499 RID: 1177
	// (get) Token: 0x06003806 RID: 14342 RVA: 0x000513F5 File Offset: 0x0004F5F5
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700049A RID: 1178
	// (get) Token: 0x06003807 RID: 14343 RVA: 0x000513F8 File Offset: 0x0004F5F8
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

	// Token: 0x1700049B RID: 1179
	// (get) Token: 0x06003808 RID: 14344 RVA: 0x00051440 File Offset: 0x0004F640
	public ICollection<MothershipEntitlementUpdate> Values
	{
		get
		{
			ICollection<MothershipEntitlementUpdate> collection = new List<MothershipEntitlementUpdate>();
			foreach (KeyValuePair<string, MothershipEntitlementUpdate> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06003809 RID: 14345 RVA: 0x00051498 File Offset: 0x0004F698
	public void Add(KeyValuePair<string, MothershipEntitlementUpdate> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x0600380A RID: 14346 RVA: 0x000514E9 File Offset: 0x0004F6E9
	public bool Remove(KeyValuePair<string, MothershipEntitlementUpdate> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x0600380B RID: 14347 RVA: 0x00051503 File Offset: 0x0004F703
	public bool Contains(KeyValuePair<string, MothershipEntitlementUpdate> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x0600380C RID: 14348 RVA: 0x0005151E File Offset: 0x0004F71E
	public void CopyTo(KeyValuePair<string, MothershipEntitlementUpdate>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x0600380D RID: 14349 RVA: 0x00051528 File Offset: 0x0004F728
	public void CopyTo(KeyValuePair<string, MothershipEntitlementUpdate>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, MothershipEntitlementUpdate>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x0600380E RID: 14350 RVA: 0x000515C8 File Offset: 0x0004F7C8
	IEnumerator<KeyValuePair<string, MothershipEntitlementUpdate>> IEnumerable<KeyValuePair<string, MothershipEntitlementUpdate>>.GetEnumerator()
	{
		return new PurchaseChangesMap.PurchaseChangesMapEnumerator(this);
	}

	// Token: 0x0600380F RID: 14351 RVA: 0x000515D0 File Offset: 0x0004F7D0
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new PurchaseChangesMap.PurchaseChangesMapEnumerator(this);
	}

	// Token: 0x06003810 RID: 14352 RVA: 0x000515D8 File Offset: 0x0004F7D8
	public PurchaseChangesMap.PurchaseChangesMapEnumerator GetEnumerator()
	{
		return new PurchaseChangesMap.PurchaseChangesMapEnumerator(this);
	}

	// Token: 0x06003811 RID: 14353 RVA: 0x000515E0 File Offset: 0x0004F7E0
	public PurchaseChangesMap() : this(MothershipApiPINVOKE.new_PurchaseChangesMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003812 RID: 14354 RVA: 0x000515FB File Offset: 0x0004F7FB
	public PurchaseChangesMap(PurchaseChangesMap other) : this(MothershipApiPINVOKE.new_PurchaseChangesMap__SWIG_1(PurchaseChangesMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003813 RID: 14355 RVA: 0x0005161C File Offset: 0x0004F81C
	private uint size()
	{
		uint result = MothershipApiPINVOKE.PurchaseChangesMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003814 RID: 14356 RVA: 0x00051636 File Offset: 0x0004F836
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.PurchaseChangesMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003815 RID: 14357 RVA: 0x00051650 File Offset: 0x0004F850
	public void Clear()
	{
		MothershipApiPINVOKE.PurchaseChangesMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003816 RID: 14358 RVA: 0x0005166A File Offset: 0x0004F86A
	private MothershipEntitlementUpdate getitem(string key)
	{
		MothershipEntitlementUpdate result = new MothershipEntitlementUpdate(MothershipApiPINVOKE.PurchaseChangesMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003817 RID: 14359 RVA: 0x0005168B File Offset: 0x0004F88B
	private void setitem(string key, MothershipEntitlementUpdate x)
	{
		MothershipApiPINVOKE.PurchaseChangesMap_setitem(this.swigCPtr, key, MothershipEntitlementUpdate.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003818 RID: 14360 RVA: 0x000516AC File Offset: 0x0004F8AC
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.PurchaseChangesMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003819 RID: 14361 RVA: 0x000516C7 File Offset: 0x0004F8C7
	public void Add(string key, MothershipEntitlementUpdate val)
	{
		MothershipApiPINVOKE.PurchaseChangesMap_Add(this.swigCPtr, key, MothershipEntitlementUpdate.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600381A RID: 14362 RVA: 0x000516E8 File Offset: 0x0004F8E8
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.PurchaseChangesMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600381B RID: 14363 RVA: 0x00051703 File Offset: 0x0004F903
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.PurchaseChangesMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600381C RID: 14364 RVA: 0x0005171D File Offset: 0x0004F91D
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.PurchaseChangesMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600381D RID: 14365 RVA: 0x00051738 File Offset: 0x0004F938
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.PurchaseChangesMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000484 RID: 1156
	private HandleRef swigCPtr;

	// Token: 0x04000485 RID: 1157
	protected bool swigCMemOwn;

	// Token: 0x020003A9 RID: 937
	public sealed class PurchaseChangesMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, MothershipEntitlementUpdate>>, IDisposable
	{
		// Token: 0x06004800 RID: 18432 RVA: 0x00078B92 File Offset: 0x00076D92
		public PurchaseChangesMapEnumerator(PurchaseChangesMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06004801 RID: 18433 RVA: 0x00078BD4 File Offset: 0x00076DD4
		public KeyValuePair<string, MothershipEntitlementUpdate> Current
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
				return (KeyValuePair<string, MothershipEntitlementUpdate>)this.currentObject;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06004802 RID: 18434 RVA: 0x00078C2E File Offset: 0x00076E2E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004803 RID: 18435 RVA: 0x00078C3C File Offset: 0x00076E3C
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, MothershipEntitlementUpdate>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x06004804 RID: 18436 RVA: 0x00078CB4 File Offset: 0x00076EB4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004805 RID: 18437 RVA: 0x00078CE2 File Offset: 0x00076EE2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000731 RID: 1841
		private PurchaseChangesMap collectionRef;

		// Token: 0x04000732 RID: 1842
		private IList<string> keyCollection;

		// Token: 0x04000733 RID: 1843
		private int currentIndex;

		// Token: 0x04000734 RID: 1844
		private object currentObject;

		// Token: 0x04000735 RID: 1845
		private int currentSize;
	}
}
