using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200012D RID: 301
public class ListEntitlementResultsVector : IDisposable, IEnumerable, IEnumerable<MothershipEntitlementCatalogItem>
{
	// Token: 0x06000E23 RID: 3619 RVA: 0x0002C6AC File Offset: 0x0002A8AC
	internal ListEntitlementResultsVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x0002C6C8 File Offset: 0x0002A8C8
	internal static HandleRef getCPtr(ListEntitlementResultsVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x0002C6DF File Offset: 0x0002A8DF
	internal static HandleRef swigRelease(ListEntitlementResultsVector obj)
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

	// Token: 0x06000E26 RID: 3622 RVA: 0x0002C718 File Offset: 0x0002A918
	~ListEntitlementResultsVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x0002C748 File Offset: 0x0002A948
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x0002C758 File Offset: 0x0002A958
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEntitlementResultsVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x0002C7D0 File Offset: 0x0002A9D0
	public ListEntitlementResultsVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipEntitlementCatalogItem x = (MothershipEntitlementCatalogItem)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x0002C838 File Offset: 0x0002AA38
	public ListEntitlementResultsVector(IEnumerable<MothershipEntitlementCatalogItem> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipEntitlementCatalogItem x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0002C894 File Offset: 0x0002AA94
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0002C897 File Offset: 0x0002AA97
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001FC RID: 508
	public MothershipEntitlementCatalogItem this[int index]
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

	// Token: 0x06000E2F RID: 3631 RVA: 0x0002C8DD File Offset: 0x0002AADD
	public void Insert(int index, MothershipEntitlementCatalogItem value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x0002C904 File Offset: 0x0002AB04
	public void InsertRange(int index, ListEntitlementResultsVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x0002C92B File Offset: 0x0002AB2B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x0002C954 File Offset: 0x0002AB54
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

	// Token: 0x06000E33 RID: 3635 RVA: 0x0002C9B4 File Offset: 0x0002ABB4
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

	// Token: 0x06000E34 RID: 3636 RVA: 0x0002CA14 File Offset: 0x0002AC14
	public void SetRange(int index, ListEntitlementResultsVector values)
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

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0002CA6A File Offset: 0x0002AC6A
	// (set) Token: 0x06000E36 RID: 3638 RVA: 0x0002CA72 File Offset: 0x0002AC72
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

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0002CA93 File Offset: 0x0002AC93
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0002CA9B File Offset: 0x0002AC9B
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0002CAA3 File Offset: 0x0002ACA3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0002CAA6 File Offset: 0x0002ACA6
	public void CopyTo(MothershipEntitlementCatalogItem[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0002CAB7 File Offset: 0x0002ACB7
	public void CopyTo(MothershipEntitlementCatalogItem[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0002CAC8 File Offset: 0x0002ACC8
	public void CopyTo(int index, MothershipEntitlementCatalogItem[] array, int arrayIndex, int count)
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

	// Token: 0x06000E3D RID: 3645 RVA: 0x0002CB8C File Offset: 0x0002AD8C
	public MothershipEntitlementCatalogItem[] ToArray()
	{
		MothershipEntitlementCatalogItem[] array = new MothershipEntitlementCatalogItem[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0002CBAD File Offset: 0x0002ADAD
	IEnumerator<MothershipEntitlementCatalogItem> IEnumerable<MothershipEntitlementCatalogItem>.GetEnumerator()
	{
		return new ListEntitlementResultsVector.ListEntitlementResultsVectorEnumerator(this);
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x0002CBB5 File Offset: 0x0002ADB5
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ListEntitlementResultsVector.ListEntitlementResultsVectorEnumerator(this);
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x0002CBBD File Offset: 0x0002ADBD
	public ListEntitlementResultsVector.ListEntitlementResultsVectorEnumerator GetEnumerator()
	{
		return new ListEntitlementResultsVector.ListEntitlementResultsVectorEnumerator(this);
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x0002CBC5 File Offset: 0x0002ADC5
	public ListEntitlementResultsVector() : this(MothershipApiPINVOKE.new_ListEntitlementResultsVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0002CBE0 File Offset: 0x0002ADE0
	public ListEntitlementResultsVector(ListEntitlementResultsVector other) : this(MothershipApiPINVOKE.new_ListEntitlementResultsVector__SWIG_1(ListEntitlementResultsVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x0002CC01 File Offset: 0x0002AE01
	public void Clear()
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x0002CC1B File Offset: 0x0002AE1B
	public void Add(MothershipEntitlementCatalogItem x)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector_Add(this.swigCPtr, MothershipEntitlementCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0002CC3B File Offset: 0x0002AE3B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ListEntitlementResultsVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x0002CC55 File Offset: 0x0002AE55
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ListEntitlementResultsVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x0002CC6F File Offset: 0x0002AE6F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ListEntitlementResultsVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x0002CC89 File Offset: 0x0002AE89
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x0002CCA4 File Offset: 0x0002AEA4
	public ListEntitlementResultsVector(int capacity) : this(MothershipApiPINVOKE.new_ListEntitlementResultsVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x0002CCC0 File Offset: 0x0002AEC0
	private MothershipEntitlementCatalogItem getitemcopy(int index)
	{
		MothershipEntitlementCatalogItem result = new MothershipEntitlementCatalogItem(MothershipApiPINVOKE.ListEntitlementResultsVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x0002CCE1 File Offset: 0x0002AEE1
	private MothershipEntitlementCatalogItem getitem(int index)
	{
		MothershipEntitlementCatalogItem result = new MothershipEntitlementCatalogItem(MothershipApiPINVOKE.ListEntitlementResultsVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0002CD02 File Offset: 0x0002AF02
	private void setitem(int index, MothershipEntitlementCatalogItem val)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector_setitem(this.swigCPtr, index, MothershipEntitlementCatalogItem.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x0002CD23 File Offset: 0x0002AF23
	public void AddRange(ListEntitlementResultsVector values)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector_AddRange(this.swigCPtr, ListEntitlementResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x0002CD43 File Offset: 0x0002AF43
	private void _insert(int index, MothershipEntitlementCatalogItem x)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector__insert(this.swigCPtr, index, MothershipEntitlementCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0002CD64 File Offset: 0x0002AF64
	private void _insertRange(int index, ListEntitlementResultsVector values)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector__insertRange(this.swigCPtr, index, ListEntitlementResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0002CD85 File Offset: 0x0002AF85
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0002CDA0 File Offset: 0x0002AFA0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E52 RID: 3666 RVA: 0x0002CDBC File Offset: 0x0002AFBC
	public void Reverse()
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E53 RID: 3667 RVA: 0x0002CDD6 File Offset: 0x0002AFD6
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E54 RID: 3668 RVA: 0x0002CDF2 File Offset: 0x0002AFF2
	private void _setRange(int index, ListEntitlementResultsVector values)
	{
		MothershipApiPINVOKE.ListEntitlementResultsVector__setRange(this.swigCPtr, index, ListEntitlementResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002BE RID: 702
	private HandleRef swigCPtr;

	// Token: 0x040002BF RID: 703
	protected bool swigCMemOwn;

	// Token: 0x02000368 RID: 872
	public sealed class ListEntitlementResultsVectorEnumerator : IEnumerator, IEnumerator<MothershipEntitlementCatalogItem>, IDisposable
	{
		// Token: 0x060046AD RID: 18093 RVA: 0x000765EA File Offset: 0x000747EA
		public ListEntitlementResultsVectorEnumerator(ListEntitlementResultsVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060046AE RID: 18094 RVA: 0x00076618 File Offset: 0x00074818
		public MothershipEntitlementCatalogItem Current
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
				return (MothershipEntitlementCatalogItem)this.currentObject;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060046AF RID: 18095 RVA: 0x00076672 File Offset: 0x00074872
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060046B0 RID: 18096 RVA: 0x0007667C File Offset: 0x0007487C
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

		// Token: 0x060046B1 RID: 18097 RVA: 0x000766DC File Offset: 0x000748DC
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060046B2 RID: 18098 RVA: 0x0007670A File Offset: 0x0007490A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006B2 RID: 1714
		private ListEntitlementResultsVector collectionRef;

		// Token: 0x040006B3 RID: 1715
		private int currentIndex;

		// Token: 0x040006B4 RID: 1716
		private object currentObject;

		// Token: 0x040006B5 RID: 1717
		private int currentSize;
	}
}
