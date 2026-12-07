using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001DA RID: 474
public class OfferCatalogItemVector : IDisposable, IEnumerable, IEnumerable<OfferCatalogItem>
{
	// Token: 0x06003535 RID: 13621 RVA: 0x0004A8A3 File Offset: 0x00048AA3
	internal OfferCatalogItemVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003536 RID: 13622 RVA: 0x0004A8BF File Offset: 0x00048ABF
	internal static HandleRef getCPtr(OfferCatalogItemVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003537 RID: 13623 RVA: 0x0004A8D6 File Offset: 0x00048AD6
	internal static HandleRef swigRelease(OfferCatalogItemVector obj)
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

	// Token: 0x06003538 RID: 13624 RVA: 0x0004A910 File Offset: 0x00048B10
	~OfferCatalogItemVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003539 RID: 13625 RVA: 0x0004A940 File Offset: 0x00048B40
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600353A RID: 13626 RVA: 0x0004A950 File Offset: 0x00048B50
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferCatalogItemVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600353B RID: 13627 RVA: 0x0004A9C8 File Offset: 0x00048BC8
	public OfferCatalogItemVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			OfferCatalogItem x = (OfferCatalogItem)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600353C RID: 13628 RVA: 0x0004AA30 File Offset: 0x00048C30
	public OfferCatalogItemVector(IEnumerable<OfferCatalogItem> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (OfferCatalogItem x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000423 RID: 1059
	// (get) Token: 0x0600353D RID: 13629 RVA: 0x0004AA8C File Offset: 0x00048C8C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x0600353E RID: 13630 RVA: 0x0004AA8F File Offset: 0x00048C8F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000425 RID: 1061
	public OfferCatalogItem this[int index]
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

	// Token: 0x06003541 RID: 13633 RVA: 0x0004AAD5 File Offset: 0x00048CD5
	public void Insert(int index, OfferCatalogItem value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x0004AAFC File Offset: 0x00048CFC
	public void InsertRange(int index, OfferCatalogItemVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x0004AB23 File Offset: 0x00048D23
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003544 RID: 13636 RVA: 0x0004AB4C File Offset: 0x00048D4C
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

	// Token: 0x06003545 RID: 13637 RVA: 0x0004ABAC File Offset: 0x00048DAC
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

	// Token: 0x06003546 RID: 13638 RVA: 0x0004AC0C File Offset: 0x00048E0C
	public void SetRange(int index, OfferCatalogItemVector values)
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

	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x06003547 RID: 13639 RVA: 0x0004AC62 File Offset: 0x00048E62
	// (set) Token: 0x06003548 RID: 13640 RVA: 0x0004AC6A File Offset: 0x00048E6A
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

	// Token: 0x17000427 RID: 1063
	// (get) Token: 0x06003549 RID: 13641 RVA: 0x0004AC8B File Offset: 0x00048E8B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000428 RID: 1064
	// (get) Token: 0x0600354A RID: 13642 RVA: 0x0004AC93 File Offset: 0x00048E93
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x0600354B RID: 13643 RVA: 0x0004AC9B File Offset: 0x00048E9B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x0004AC9E File Offset: 0x00048E9E
	public void CopyTo(OfferCatalogItem[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x0004ACAF File Offset: 0x00048EAF
	public void CopyTo(OfferCatalogItem[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600354E RID: 13646 RVA: 0x0004ACC0 File Offset: 0x00048EC0
	public void CopyTo(int index, OfferCatalogItem[] array, int arrayIndex, int count)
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

	// Token: 0x0600354F RID: 13647 RVA: 0x0004AD84 File Offset: 0x00048F84
	public OfferCatalogItem[] ToArray()
	{
		OfferCatalogItem[] array = new OfferCatalogItem[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003550 RID: 13648 RVA: 0x0004ADA5 File Offset: 0x00048FA5
	IEnumerator<OfferCatalogItem> IEnumerable<OfferCatalogItem>.GetEnumerator()
	{
		return new OfferCatalogItemVector.OfferCatalogItemVectorEnumerator(this);
	}

	// Token: 0x06003551 RID: 13649 RVA: 0x0004ADAD File Offset: 0x00048FAD
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new OfferCatalogItemVector.OfferCatalogItemVectorEnumerator(this);
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x0004ADB5 File Offset: 0x00048FB5
	public OfferCatalogItemVector.OfferCatalogItemVectorEnumerator GetEnumerator()
	{
		return new OfferCatalogItemVector.OfferCatalogItemVectorEnumerator(this);
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x0004ADBD File Offset: 0x00048FBD
	public OfferCatalogItemVector() : this(MothershipApiPINVOKE.new_OfferCatalogItemVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x0004ADD8 File Offset: 0x00048FD8
	public OfferCatalogItemVector(OfferCatalogItemVector other) : this(MothershipApiPINVOKE.new_OfferCatalogItemVector__SWIG_1(OfferCatalogItemVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x0004ADF9 File Offset: 0x00048FF9
	public void Clear()
	{
		MothershipApiPINVOKE.OfferCatalogItemVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003556 RID: 13654 RVA: 0x0004AE13 File Offset: 0x00049013
	public void Add(OfferCatalogItem x)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector_Add(this.swigCPtr, OfferCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003557 RID: 13655 RVA: 0x0004AE33 File Offset: 0x00049033
	private uint size()
	{
		uint result = MothershipApiPINVOKE.OfferCatalogItemVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003558 RID: 13656 RVA: 0x0004AE4D File Offset: 0x0004904D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.OfferCatalogItemVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003559 RID: 13657 RVA: 0x0004AE67 File Offset: 0x00049067
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.OfferCatalogItemVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600355A RID: 13658 RVA: 0x0004AE81 File Offset: 0x00049081
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600355B RID: 13659 RVA: 0x0004AE9C File Offset: 0x0004909C
	public OfferCatalogItemVector(int capacity) : this(MothershipApiPINVOKE.new_OfferCatalogItemVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600355C RID: 13660 RVA: 0x0004AEB8 File Offset: 0x000490B8
	private OfferCatalogItem getitemcopy(int index)
	{
		OfferCatalogItem result = new OfferCatalogItem(MothershipApiPINVOKE.OfferCatalogItemVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600355D RID: 13661 RVA: 0x0004AED9 File Offset: 0x000490D9
	private OfferCatalogItem getitem(int index)
	{
		OfferCatalogItem result = new OfferCatalogItem(MothershipApiPINVOKE.OfferCatalogItemVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600355E RID: 13662 RVA: 0x0004AEFA File Offset: 0x000490FA
	private void setitem(int index, OfferCatalogItem val)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector_setitem(this.swigCPtr, index, OfferCatalogItem.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600355F RID: 13663 RVA: 0x0004AF1B File Offset: 0x0004911B
	public void AddRange(OfferCatalogItemVector values)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector_AddRange(this.swigCPtr, OfferCatalogItemVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003560 RID: 13664 RVA: 0x0004AF3B File Offset: 0x0004913B
	private void _insert(int index, OfferCatalogItem x)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector__insert(this.swigCPtr, index, OfferCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003561 RID: 13665 RVA: 0x0004AF5C File Offset: 0x0004915C
	private void _insertRange(int index, OfferCatalogItemVector values)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector__insertRange(this.swigCPtr, index, OfferCatalogItemVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003562 RID: 13666 RVA: 0x0004AF7D File Offset: 0x0004917D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003563 RID: 13667 RVA: 0x0004AF98 File Offset: 0x00049198
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003564 RID: 13668 RVA: 0x0004AFB4 File Offset: 0x000491B4
	public void Reverse()
	{
		MothershipApiPINVOKE.OfferCatalogItemVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003565 RID: 13669 RVA: 0x0004AFCE File Offset: 0x000491CE
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003566 RID: 13670 RVA: 0x0004AFEA File Offset: 0x000491EA
	private void _setRange(int index, OfferCatalogItemVector values)
	{
		MothershipApiPINVOKE.OfferCatalogItemVector__setRange(this.swigCPtr, index, OfferCatalogItemVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400044E RID: 1102
	private HandleRef swigCPtr;

	// Token: 0x0400044F RID: 1103
	protected bool swigCMemOwn;

	// Token: 0x0200039D RID: 925
	public sealed class OfferCatalogItemVectorEnumerator : IEnumerator, IEnumerator<OfferCatalogItem>, IDisposable
	{
		// Token: 0x060047BA RID: 18362 RVA: 0x00077DF2 File Offset: 0x00075FF2
		public OfferCatalogItemVectorEnumerator(OfferCatalogItemVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060047BB RID: 18363 RVA: 0x00077E20 File Offset: 0x00076020
		public OfferCatalogItem Current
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
				return (OfferCatalogItem)this.currentObject;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060047BC RID: 18364 RVA: 0x00077E7A File Offset: 0x0007607A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x00077E84 File Offset: 0x00076084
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

		// Token: 0x060047BE RID: 18366 RVA: 0x00077EE4 File Offset: 0x000760E4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x00077F12 File Offset: 0x00076112
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000702 RID: 1794
		private OfferCatalogItemVector collectionRef;

		// Token: 0x04000703 RID: 1795
		private int currentIndex;

		// Token: 0x04000704 RID: 1796
		private object currentObject;

		// Token: 0x04000705 RID: 1797
		private int currentSize;
	}
}
