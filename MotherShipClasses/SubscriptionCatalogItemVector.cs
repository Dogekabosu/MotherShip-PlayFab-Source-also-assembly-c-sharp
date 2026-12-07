using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000252 RID: 594
public class SubscriptionCatalogItemVector : IDisposable, IEnumerable, IEnumerable<SubscriptionCatalogItem>
{
	// Token: 0x06003CC9 RID: 15561 RVA: 0x0005EE4C File Offset: 0x0005D04C
	internal SubscriptionCatalogItemVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003CCA RID: 15562 RVA: 0x0005EE68 File Offset: 0x0005D068
	internal static HandleRef getCPtr(SubscriptionCatalogItemVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003CCB RID: 15563 RVA: 0x0005EE7F File Offset: 0x0005D07F
	internal static HandleRef swigRelease(SubscriptionCatalogItemVector obj)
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

	// Token: 0x06003CCC RID: 15564 RVA: 0x0005EEB8 File Offset: 0x0005D0B8
	~SubscriptionCatalogItemVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003CCD RID: 15565 RVA: 0x0005EEE8 File Offset: 0x0005D0E8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003CCE RID: 15566 RVA: 0x0005EEF8 File Offset: 0x0005D0F8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SubscriptionCatalogItemVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003CCF RID: 15567 RVA: 0x0005EF70 File Offset: 0x0005D170
	public SubscriptionCatalogItemVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			SubscriptionCatalogItem x = (SubscriptionCatalogItem)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003CD0 RID: 15568 RVA: 0x0005EFD8 File Offset: 0x0005D1D8
	public SubscriptionCatalogItemVector(IEnumerable<SubscriptionCatalogItem> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (SubscriptionCatalogItem x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000559 RID: 1369
	// (get) Token: 0x06003CD1 RID: 15569 RVA: 0x0005F034 File Offset: 0x0005D234
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700055A RID: 1370
	// (get) Token: 0x06003CD2 RID: 15570 RVA: 0x0005F037 File Offset: 0x0005D237
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700055B RID: 1371
	public SubscriptionCatalogItem this[int index]
	{
		get
		{
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("Tried to get an out of bounds element from this vector");
			}
			return this.getitem(index);
		}
		set
		{
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("Tried to set an out of bounds element from this vector");
			}
			this.setitem(index, value);
		}
	}

	// Token: 0x06003CD5 RID: 15573 RVA: 0x0005F07D File Offset: 0x0005D27D
	public void Insert(int index, SubscriptionCatalogItem value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003CD6 RID: 15574 RVA: 0x0005F0A4 File Offset: 0x0005D2A4
	public void InsertRange(int index, SubscriptionCatalogItemVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003CD7 RID: 15575 RVA: 0x0005F0CB File Offset: 0x0005D2CB
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003CD8 RID: 15576 RVA: 0x0005F0F4 File Offset: 0x0005D2F4
	public void RemoveRange(int index, int count)
	{
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count", "Tried to remove a negative count from this vector");
		}
		if (index < 0 || index > this.Count || index + count > this.Count)
		{
			throw new ArgumentOutOfRangeException("invalid range");
		}
		this._removeRange(index, count);
	}

	// Token: 0x06003CD9 RID: 15577 RVA: 0x0005F154 File Offset: 0x0005D354
	public void ReverseRange(int index, int count)
	{
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to reverse from an out of bounds index in this vector");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to reverse an invalid count in this vector");
		}
		if (index < 0 || index > this.Count || index + count > this.Count)
		{
			throw new ArgumentOutOfRangeException("invalid range");
		}
		this._reverseRange(index, count);
	}

	// Token: 0x06003CDA RID: 15578 RVA: 0x0005F1B4 File Offset: 0x0005D3B4
	public void SetRange(int index, SubscriptionCatalogItemVector values)
	{
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to set an out of bounds index in this vector");
		}
		if (index < 0 || index > this.Count || index + values.Count > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to set an out of bounds index in this vector");
		}
		this._setRange(index, values);
	}

	// Token: 0x1700055C RID: 1372
	// (get) Token: 0x06003CDB RID: 15579 RVA: 0x0005F20A File Offset: 0x0005D40A
	// (set) Token: 0x06003CDC RID: 15580 RVA: 0x0005F212 File Offset: 0x0005D412
	public int Capacity
	{
		get
		{
			return (int)this.capacity();
		}
		set
		{
			if (value < 0 || value < (int)this.size())
			{
				throw new ArgumentOutOfRangeException("Capacity");
			}
			this.reserve((uint)value);
		}
	}

	// Token: 0x1700055D RID: 1373
	// (get) Token: 0x06003CDD RID: 15581 RVA: 0x0005F233 File Offset: 0x0005D433
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700055E RID: 1374
	// (get) Token: 0x06003CDE RID: 15582 RVA: 0x0005F23B File Offset: 0x0005D43B
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700055F RID: 1375
	// (get) Token: 0x06003CDF RID: 15583 RVA: 0x0005F243 File Offset: 0x0005D443
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003CE0 RID: 15584 RVA: 0x0005F246 File Offset: 0x0005D446
	public void CopyTo(SubscriptionCatalogItem[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003CE1 RID: 15585 RVA: 0x0005F257 File Offset: 0x0005D457
	public void CopyTo(SubscriptionCatalogItem[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003CE2 RID: 15586 RVA: 0x0005F268 File Offset: 0x0005D468
	public void CopyTo(int index, SubscriptionCatalogItem[] array, int arrayIndex, int count)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index", "Value is less than zero");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex", "Value is less than zero");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count", "Value is less than zero");
		}
		if (array.Rank > 1)
		{
			throw new ArgumentException("Multi dimensional array.", "array");
		}
		if (index + count > this.Count || arrayIndex + count > array.Length)
		{
			throw new ArgumentException("Number of elements to copy is too large.");
		}
		for (int i = 0; i < count; i++)
		{
			if (i > array.Length - 1)
			{
				throw new ArgumentOutOfRangeException("Somehow we tried to copy to an array index that's out of bounds");
			}
			array.SetValue(this.getitemcopy(index + i), arrayIndex + i);
		}
	}

	// Token: 0x06003CE3 RID: 15587 RVA: 0x0005F32C File Offset: 0x0005D52C
	public SubscriptionCatalogItem[] ToArray()
	{
		SubscriptionCatalogItem[] array = new SubscriptionCatalogItem[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003CE4 RID: 15588 RVA: 0x0005F34D File Offset: 0x0005D54D
	IEnumerator<SubscriptionCatalogItem> IEnumerable<SubscriptionCatalogItem>.GetEnumerator()
	{
		return new SubscriptionCatalogItemVector.SubscriptionCatalogItemVectorEnumerator(this);
	}

	// Token: 0x06003CE5 RID: 15589 RVA: 0x0005F355 File Offset: 0x0005D555
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SubscriptionCatalogItemVector.SubscriptionCatalogItemVectorEnumerator(this);
	}

	// Token: 0x06003CE6 RID: 15590 RVA: 0x0005F35D File Offset: 0x0005D55D
	public SubscriptionCatalogItemVector.SubscriptionCatalogItemVectorEnumerator GetEnumerator()
	{
		return new SubscriptionCatalogItemVector.SubscriptionCatalogItemVectorEnumerator(this);
	}

	// Token: 0x06003CE7 RID: 15591 RVA: 0x0005F365 File Offset: 0x0005D565
	public SubscriptionCatalogItemVector() : this(MothershipApiPINVOKE.new_SubscriptionCatalogItemVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CE8 RID: 15592 RVA: 0x0005F380 File Offset: 0x0005D580
	public SubscriptionCatalogItemVector(SubscriptionCatalogItemVector other) : this(MothershipApiPINVOKE.new_SubscriptionCatalogItemVector__SWIG_1(SubscriptionCatalogItemVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CE9 RID: 15593 RVA: 0x0005F3A1 File Offset: 0x0005D5A1
	public void Clear()
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CEA RID: 15594 RVA: 0x0005F3BB File Offset: 0x0005D5BB
	public void Add(SubscriptionCatalogItem x)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector_Add(this.swigCPtr, SubscriptionCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CEB RID: 15595 RVA: 0x0005F3DB File Offset: 0x0005D5DB
	private uint size()
	{
		uint result = MothershipApiPINVOKE.SubscriptionCatalogItemVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CEC RID: 15596 RVA: 0x0005F3F5 File Offset: 0x0005D5F5
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.SubscriptionCatalogItemVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CED RID: 15597 RVA: 0x0005F40F File Offset: 0x0005D60F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.SubscriptionCatalogItemVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CEE RID: 15598 RVA: 0x0005F429 File Offset: 0x0005D629
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CEF RID: 15599 RVA: 0x0005F444 File Offset: 0x0005D644
	public SubscriptionCatalogItemVector(int capacity) : this(MothershipApiPINVOKE.new_SubscriptionCatalogItemVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF0 RID: 15600 RVA: 0x0005F460 File Offset: 0x0005D660
	private SubscriptionCatalogItem getitemcopy(int index)
	{
		SubscriptionCatalogItem result = new SubscriptionCatalogItem(MothershipApiPINVOKE.SubscriptionCatalogItemVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CF1 RID: 15601 RVA: 0x0005F481 File Offset: 0x0005D681
	private SubscriptionCatalogItem getitem(int index)
	{
		SubscriptionCatalogItem result = new SubscriptionCatalogItem(MothershipApiPINVOKE.SubscriptionCatalogItemVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003CF2 RID: 15602 RVA: 0x0005F4A2 File Offset: 0x0005D6A2
	private void setitem(int index, SubscriptionCatalogItem val)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector_setitem(this.swigCPtr, index, SubscriptionCatalogItem.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF3 RID: 15603 RVA: 0x0005F4C3 File Offset: 0x0005D6C3
	public void AddRange(SubscriptionCatalogItemVector values)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector_AddRange(this.swigCPtr, SubscriptionCatalogItemVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF4 RID: 15604 RVA: 0x0005F4E3 File Offset: 0x0005D6E3
	private void _insert(int index, SubscriptionCatalogItem x)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector__insert(this.swigCPtr, index, SubscriptionCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF5 RID: 15605 RVA: 0x0005F504 File Offset: 0x0005D704
	private void _insertRange(int index, SubscriptionCatalogItemVector values)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector__insertRange(this.swigCPtr, index, SubscriptionCatalogItemVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF6 RID: 15606 RVA: 0x0005F525 File Offset: 0x0005D725
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x0005F540 File Offset: 0x0005D740
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF8 RID: 15608 RVA: 0x0005F55C File Offset: 0x0005D75C
	public void Reverse()
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CF9 RID: 15609 RVA: 0x0005F576 File Offset: 0x0005D776
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003CFA RID: 15610 RVA: 0x0005F592 File Offset: 0x0005D792
	private void _setRange(int index, SubscriptionCatalogItemVector values)
	{
		MothershipApiPINVOKE.SubscriptionCatalogItemVector__setRange(this.swigCPtr, index, SubscriptionCatalogItemVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000544 RID: 1348
	private HandleRef swigCPtr;

	// Token: 0x04000545 RID: 1349
	protected bool swigCMemOwn;

	// Token: 0x020003CC RID: 972
	public sealed class SubscriptionCatalogItemVectorEnumerator : IEnumerator, IEnumerator<SubscriptionCatalogItem>, IDisposable
	{
		// Token: 0x0600489A RID: 18586 RVA: 0x000794D2 File Offset: 0x000776D2
		public SubscriptionCatalogItemVectorEnumerator(SubscriptionCatalogItemVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x0600489B RID: 18587 RVA: 0x00079500 File Offset: 0x00077700
		public SubscriptionCatalogItem Current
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
				return (SubscriptionCatalogItem)this.currentObject;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x0600489C RID: 18588 RVA: 0x0007955A File Offset: 0x0007775A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x00079564 File Offset: 0x00077764
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				this.currentObject = this.collectionRef[this.currentIndex];
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x000795C4 File Offset: 0x000777C4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x000795F2 File Offset: 0x000777F2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000752 RID: 1874
		private SubscriptionCatalogItemVector collectionRef;

		// Token: 0x04000753 RID: 1875
		private int currentIndex;

		// Token: 0x04000754 RID: 1876
		private object currentObject;

		// Token: 0x04000755 RID: 1877
		private int currentSize;
	}
}
