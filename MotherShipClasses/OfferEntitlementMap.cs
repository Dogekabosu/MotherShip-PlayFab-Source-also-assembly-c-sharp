using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001DF RID: 479
public class OfferEntitlementMap : IDisposable, IDictionary<string, OfferEntitlementChanges>, ICollection<KeyValuePair<string, OfferEntitlementChanges>>, IEnumerable<KeyValuePair<string, OfferEntitlementChanges>>, IEnumerable
{
	// Token: 0x060035DA RID: 13786 RVA: 0x0004C0D9 File Offset: 0x0004A2D9
	internal OfferEntitlementMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060035DB RID: 13787 RVA: 0x0004C0F5 File Offset: 0x0004A2F5
	internal static HandleRef getCPtr(OfferEntitlementMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060035DC RID: 13788 RVA: 0x0004C10C File Offset: 0x0004A30C
	internal static HandleRef swigRelease(OfferEntitlementMap obj)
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

	// Token: 0x060035DD RID: 13789 RVA: 0x0004C144 File Offset: 0x0004A344
	~OfferEntitlementMap()
	{
		this.Dispose(false);
	}

	// Token: 0x060035DE RID: 13790 RVA: 0x0004C174 File Offset: 0x0004A374
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060035DF RID: 13791 RVA: 0x0004C184 File Offset: 0x0004A384
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferEntitlementMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700043C RID: 1084
	public OfferEntitlementChanges this[string key]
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

	// Token: 0x060035E2 RID: 13794 RVA: 0x0004C233 File Offset: 0x0004A433
	public bool TryGetValue(string key, out OfferEntitlementChanges value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x1700043D RID: 1085
	// (get) Token: 0x060035E3 RID: 13795 RVA: 0x0004C24D File Offset: 0x0004A44D
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x060035E4 RID: 13796 RVA: 0x0004C255 File Offset: 0x0004A455
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x060035E5 RID: 13797 RVA: 0x0004C258 File Offset: 0x0004A458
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

	// Token: 0x17000440 RID: 1088
	// (get) Token: 0x060035E6 RID: 13798 RVA: 0x0004C2A0 File Offset: 0x0004A4A0
	public ICollection<OfferEntitlementChanges> Values
	{
		get
		{
			ICollection<OfferEntitlementChanges> collection = new List<OfferEntitlementChanges>();
			foreach (KeyValuePair<string, OfferEntitlementChanges> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x060035E7 RID: 13799 RVA: 0x0004C2F8 File Offset: 0x0004A4F8
	public void Add(KeyValuePair<string, OfferEntitlementChanges> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x060035E8 RID: 13800 RVA: 0x0004C349 File Offset: 0x0004A549
	public bool Remove(KeyValuePair<string, OfferEntitlementChanges> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x060035E9 RID: 13801 RVA: 0x0004C363 File Offset: 0x0004A563
	public bool Contains(KeyValuePair<string, OfferEntitlementChanges> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x060035EA RID: 13802 RVA: 0x0004C37E File Offset: 0x0004A57E
	public void CopyTo(KeyValuePair<string, OfferEntitlementChanges>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x060035EB RID: 13803 RVA: 0x0004C388 File Offset: 0x0004A588
	public void CopyTo(KeyValuePair<string, OfferEntitlementChanges>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, OfferEntitlementChanges>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x060035EC RID: 13804 RVA: 0x0004C428 File Offset: 0x0004A628
	IEnumerator<KeyValuePair<string, OfferEntitlementChanges>> IEnumerable<KeyValuePair<string, OfferEntitlementChanges>>.GetEnumerator()
	{
		return new OfferEntitlementMap.OfferEntitlementMapEnumerator(this);
	}

	// Token: 0x060035ED RID: 13805 RVA: 0x0004C430 File Offset: 0x0004A630
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new OfferEntitlementMap.OfferEntitlementMapEnumerator(this);
	}

	// Token: 0x060035EE RID: 13806 RVA: 0x0004C438 File Offset: 0x0004A638
	public OfferEntitlementMap.OfferEntitlementMapEnumerator GetEnumerator()
	{
		return new OfferEntitlementMap.OfferEntitlementMapEnumerator(this);
	}

	// Token: 0x060035EF RID: 13807 RVA: 0x0004C440 File Offset: 0x0004A640
	public OfferEntitlementMap() : this(MothershipApiPINVOKE.new_OfferEntitlementMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035F0 RID: 13808 RVA: 0x0004C45B File Offset: 0x0004A65B
	public OfferEntitlementMap(OfferEntitlementMap other) : this(MothershipApiPINVOKE.new_OfferEntitlementMap__SWIG_1(OfferEntitlementMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035F1 RID: 13809 RVA: 0x0004C47C File Offset: 0x0004A67C
	private uint size()
	{
		uint result = MothershipApiPINVOKE.OfferEntitlementMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035F2 RID: 13810 RVA: 0x0004C496 File Offset: 0x0004A696
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.OfferEntitlementMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035F3 RID: 13811 RVA: 0x0004C4B0 File Offset: 0x0004A6B0
	public void Clear()
	{
		MothershipApiPINVOKE.OfferEntitlementMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035F4 RID: 13812 RVA: 0x0004C4CA File Offset: 0x0004A6CA
	private OfferEntitlementChanges getitem(string key)
	{
		OfferEntitlementChanges result = new OfferEntitlementChanges(MothershipApiPINVOKE.OfferEntitlementMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035F5 RID: 13813 RVA: 0x0004C4EB File Offset: 0x0004A6EB
	private void setitem(string key, OfferEntitlementChanges x)
	{
		MothershipApiPINVOKE.OfferEntitlementMap_setitem(this.swigCPtr, key, OfferEntitlementChanges.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035F6 RID: 13814 RVA: 0x0004C50C File Offset: 0x0004A70C
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.OfferEntitlementMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035F7 RID: 13815 RVA: 0x0004C527 File Offset: 0x0004A727
	public void Add(string key, OfferEntitlementChanges val)
	{
		MothershipApiPINVOKE.OfferEntitlementMap_Add(this.swigCPtr, key, OfferEntitlementChanges.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035F8 RID: 13816 RVA: 0x0004C548 File Offset: 0x0004A748
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.OfferEntitlementMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035F9 RID: 13817 RVA: 0x0004C563 File Offset: 0x0004A763
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.OfferEntitlementMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035FA RID: 13818 RVA: 0x0004C57D File Offset: 0x0004A77D
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.OfferEntitlementMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035FB RID: 13819 RVA: 0x0004C598 File Offset: 0x0004A798
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.OfferEntitlementMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400045E RID: 1118
	private HandleRef swigCPtr;

	// Token: 0x0400045F RID: 1119
	protected bool swigCMemOwn;

	// Token: 0x020003A0 RID: 928
	public sealed class OfferEntitlementMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, OfferEntitlementChanges>>, IDisposable
	{
		// Token: 0x060047CC RID: 18380 RVA: 0x000781B2 File Offset: 0x000763B2
		public OfferEntitlementMapEnumerator(OfferEntitlementMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060047CD RID: 18381 RVA: 0x000781F4 File Offset: 0x000763F4
		public KeyValuePair<string, OfferEntitlementChanges> Current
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
				return (KeyValuePair<string, OfferEntitlementChanges>)this.currentObject;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060047CE RID: 18382 RVA: 0x0007824E File Offset: 0x0007644E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047CF RID: 18383 RVA: 0x0007825C File Offset: 0x0007645C
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, OfferEntitlementChanges>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x060047D0 RID: 18384 RVA: 0x000782D4 File Offset: 0x000764D4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047D1 RID: 18385 RVA: 0x00078302 File Offset: 0x00076502
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400070F RID: 1807
		private OfferEntitlementMap collectionRef;

		// Token: 0x04000710 RID: 1808
		private IList<string> keyCollection;

		// Token: 0x04000711 RID: 1809
		private int currentIndex;

		// Token: 0x04000712 RID: 1810
		private object currentObject;

		// Token: 0x04000713 RID: 1811
		private int currentSize;
	}
}
