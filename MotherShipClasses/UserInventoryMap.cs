using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020002C5 RID: 709
public class UserInventoryMap : IDisposable, IDictionary<string, MothershipPlayerInventorySummary>, ICollection<KeyValuePair<string, MothershipPlayerInventorySummary>>, IEnumerable<KeyValuePair<string, MothershipPlayerInventorySummary>>, IEnumerable
{
	// Token: 0x06004383 RID: 17283 RVA: 0x00070F93 File Offset: 0x0006F193
	internal UserInventoryMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004384 RID: 17284 RVA: 0x00070FAF File Offset: 0x0006F1AF
	internal static HandleRef getCPtr(UserInventoryMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004385 RID: 17285 RVA: 0x00070FC6 File Offset: 0x0006F1C6
	internal static HandleRef swigRelease(UserInventoryMap obj)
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

	// Token: 0x06004386 RID: 17286 RVA: 0x00071000 File Offset: 0x0006F200
	~UserInventoryMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06004387 RID: 17287 RVA: 0x00071030 File Offset: 0x0006F230
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004388 RID: 17288 RVA: 0x00071040 File Offset: 0x0006F240
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserInventoryMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000665 RID: 1637
	public MothershipPlayerInventorySummary this[string key]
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

	// Token: 0x0600438B RID: 17291 RVA: 0x000710EF File Offset: 0x0006F2EF
	public bool TryGetValue(string key, out MothershipPlayerInventorySummary value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x17000666 RID: 1638
	// (get) Token: 0x0600438C RID: 17292 RVA: 0x00071109 File Offset: 0x0006F309
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000667 RID: 1639
	// (get) Token: 0x0600438D RID: 17293 RVA: 0x00071111 File Offset: 0x0006F311
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000668 RID: 1640
	// (get) Token: 0x0600438E RID: 17294 RVA: 0x00071114 File Offset: 0x0006F314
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

	// Token: 0x17000669 RID: 1641
	// (get) Token: 0x0600438F RID: 17295 RVA: 0x0007115C File Offset: 0x0006F35C
	public ICollection<MothershipPlayerInventorySummary> Values
	{
		get
		{
			ICollection<MothershipPlayerInventorySummary> collection = new List<MothershipPlayerInventorySummary>();
			foreach (KeyValuePair<string, MothershipPlayerInventorySummary> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06004390 RID: 17296 RVA: 0x000711B4 File Offset: 0x0006F3B4
	public void Add(KeyValuePair<string, MothershipPlayerInventorySummary> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06004391 RID: 17297 RVA: 0x00071205 File Offset: 0x0006F405
	public bool Remove(KeyValuePair<string, MothershipPlayerInventorySummary> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06004392 RID: 17298 RVA: 0x0007121F File Offset: 0x0006F41F
	public bool Contains(KeyValuePair<string, MothershipPlayerInventorySummary> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06004393 RID: 17299 RVA: 0x0007123A File Offset: 0x0006F43A
	public void CopyTo(KeyValuePair<string, MothershipPlayerInventorySummary>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06004394 RID: 17300 RVA: 0x00071244 File Offset: 0x0006F444
	public void CopyTo(KeyValuePair<string, MothershipPlayerInventorySummary>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, MothershipPlayerInventorySummary>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06004395 RID: 17301 RVA: 0x000712E4 File Offset: 0x0006F4E4
	IEnumerator<KeyValuePair<string, MothershipPlayerInventorySummary>> IEnumerable<KeyValuePair<string, MothershipPlayerInventorySummary>>.GetEnumerator()
	{
		return new UserInventoryMap.UserInventoryMapEnumerator(this);
	}

	// Token: 0x06004396 RID: 17302 RVA: 0x000712EC File Offset: 0x0006F4EC
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new UserInventoryMap.UserInventoryMapEnumerator(this);
	}

	// Token: 0x06004397 RID: 17303 RVA: 0x000712F4 File Offset: 0x0006F4F4
	public UserInventoryMap.UserInventoryMapEnumerator GetEnumerator()
	{
		return new UserInventoryMap.UserInventoryMapEnumerator(this);
	}

	// Token: 0x06004398 RID: 17304 RVA: 0x000712FC File Offset: 0x0006F4FC
	public UserInventoryMap() : this(MothershipApiPINVOKE.new_UserInventoryMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004399 RID: 17305 RVA: 0x00071317 File Offset: 0x0006F517
	public UserInventoryMap(UserInventoryMap other) : this(MothershipApiPINVOKE.new_UserInventoryMap__SWIG_1(UserInventoryMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600439A RID: 17306 RVA: 0x00071338 File Offset: 0x0006F538
	private uint size()
	{
		uint result = MothershipApiPINVOKE.UserInventoryMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600439B RID: 17307 RVA: 0x00071352 File Offset: 0x0006F552
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.UserInventoryMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600439C RID: 17308 RVA: 0x0007136C File Offset: 0x0006F56C
	public void Clear()
	{
		MothershipApiPINVOKE.UserInventoryMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600439D RID: 17309 RVA: 0x00071386 File Offset: 0x0006F586
	private MothershipPlayerInventorySummary getitem(string key)
	{
		MothershipPlayerInventorySummary result = new MothershipPlayerInventorySummary(MothershipApiPINVOKE.UserInventoryMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600439E RID: 17310 RVA: 0x000713A7 File Offset: 0x0006F5A7
	private void setitem(string key, MothershipPlayerInventorySummary x)
	{
		MothershipApiPINVOKE.UserInventoryMap_setitem(this.swigCPtr, key, MothershipPlayerInventorySummary.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600439F RID: 17311 RVA: 0x000713C8 File Offset: 0x0006F5C8
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.UserInventoryMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043A0 RID: 17312 RVA: 0x000713E3 File Offset: 0x0006F5E3
	public void Add(string key, MothershipPlayerInventorySummary val)
	{
		MothershipApiPINVOKE.UserInventoryMap_Add(this.swigCPtr, key, MothershipPlayerInventorySummary.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043A1 RID: 17313 RVA: 0x00071404 File Offset: 0x0006F604
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.UserInventoryMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043A2 RID: 17314 RVA: 0x0007141F File Offset: 0x0006F61F
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.UserInventoryMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043A3 RID: 17315 RVA: 0x00071439 File Offset: 0x0006F639
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.UserInventoryMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043A4 RID: 17316 RVA: 0x00071454 File Offset: 0x0006F654
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.UserInventoryMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000616 RID: 1558
	private HandleRef swigCPtr;

	// Token: 0x04000617 RID: 1559
	protected bool swigCMemOwn;

	// Token: 0x020003F4 RID: 1012
	public sealed class UserInventoryMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, MothershipPlayerInventorySummary>>, IDisposable
	{
		// Token: 0x06004956 RID: 18774 RVA: 0x0007A5A2 File Offset: 0x000787A2
		public UserInventoryMapEnumerator(UserInventoryMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06004957 RID: 18775 RVA: 0x0007A5E4 File Offset: 0x000787E4
		public KeyValuePair<string, MothershipPlayerInventorySummary> Current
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
				return (KeyValuePair<string, MothershipPlayerInventorySummary>)this.currentObject;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06004958 RID: 18776 RVA: 0x0007A63E File Offset: 0x0007883E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004959 RID: 18777 RVA: 0x0007A64C File Offset: 0x0007884C
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, MothershipPlayerInventorySummary>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x0600495A RID: 18778 RVA: 0x0007A6C4 File Offset: 0x000788C4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600495B RID: 18779 RVA: 0x0007A6F2 File Offset: 0x000788F2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400078B RID: 1931
		private UserInventoryMap collectionRef;

		// Token: 0x0400078C RID: 1932
		private IList<string> keyCollection;

		// Token: 0x0400078D RID: 1933
		private int currentIndex;

		// Token: 0x0400078E RID: 1934
		private object currentObject;

		// Token: 0x0400078F RID: 1935
		private int currentSize;
	}
}
