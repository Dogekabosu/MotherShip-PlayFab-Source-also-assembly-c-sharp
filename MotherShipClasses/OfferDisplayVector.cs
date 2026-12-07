using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001DD RID: 477
public class OfferDisplayVector : IDisposable, IEnumerable, IEnumerable<OfferDisplay>
{
	// Token: 0x0600359A RID: 13722 RVA: 0x0004B745 File Offset: 0x00049945
	internal OfferDisplayVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600359B RID: 13723 RVA: 0x0004B761 File Offset: 0x00049961
	internal static HandleRef getCPtr(OfferDisplayVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600359C RID: 13724 RVA: 0x0004B778 File Offset: 0x00049978
	internal static HandleRef swigRelease(OfferDisplayVector obj)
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

	// Token: 0x0600359D RID: 13725 RVA: 0x0004B7B0 File Offset: 0x000499B0
	~OfferDisplayVector()
	{
		this.Dispose(false);
	}

	// Token: 0x0600359E RID: 13726 RVA: 0x0004B7E0 File Offset: 0x000499E0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600359F RID: 13727 RVA: 0x0004B7F0 File Offset: 0x000499F0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferDisplayVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060035A0 RID: 13728 RVA: 0x0004B868 File Offset: 0x00049A68
	public OfferDisplayVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			OfferDisplay x = (OfferDisplay)obj;
			this.Add(x);
		}
	}

	// Token: 0x060035A1 RID: 13729 RVA: 0x0004B8D0 File Offset: 0x00049AD0
	public OfferDisplayVector(IEnumerable<OfferDisplay> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (OfferDisplay x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000433 RID: 1075
	// (get) Token: 0x060035A2 RID: 13730 RVA: 0x0004B92C File Offset: 0x00049B2C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000434 RID: 1076
	// (get) Token: 0x060035A3 RID: 13731 RVA: 0x0004B92F File Offset: 0x00049B2F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000435 RID: 1077
	public OfferDisplay this[int index]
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

	// Token: 0x060035A6 RID: 13734 RVA: 0x0004B975 File Offset: 0x00049B75
	public void Insert(int index, OfferDisplay value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060035A7 RID: 13735 RVA: 0x0004B99C File Offset: 0x00049B9C
	public void InsertRange(int index, OfferDisplayVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060035A8 RID: 13736 RVA: 0x0004B9C3 File Offset: 0x00049BC3
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060035A9 RID: 13737 RVA: 0x0004B9EC File Offset: 0x00049BEC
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

	// Token: 0x060035AA RID: 13738 RVA: 0x0004BA4C File Offset: 0x00049C4C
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

	// Token: 0x060035AB RID: 13739 RVA: 0x0004BAAC File Offset: 0x00049CAC
	public void SetRange(int index, OfferDisplayVector values)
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

	// Token: 0x17000436 RID: 1078
	// (get) Token: 0x060035AC RID: 13740 RVA: 0x0004BB02 File Offset: 0x00049D02
	// (set) Token: 0x060035AD RID: 13741 RVA: 0x0004BB0A File Offset: 0x00049D0A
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

	// Token: 0x17000437 RID: 1079
	// (get) Token: 0x060035AE RID: 13742 RVA: 0x0004BB2B File Offset: 0x00049D2B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000438 RID: 1080
	// (get) Token: 0x060035AF RID: 13743 RVA: 0x0004BB33 File Offset: 0x00049D33
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000439 RID: 1081
	// (get) Token: 0x060035B0 RID: 13744 RVA: 0x0004BB3B File Offset: 0x00049D3B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060035B1 RID: 13745 RVA: 0x0004BB3E File Offset: 0x00049D3E
	public void CopyTo(OfferDisplay[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060035B2 RID: 13746 RVA: 0x0004BB4F File Offset: 0x00049D4F
	public void CopyTo(OfferDisplay[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060035B3 RID: 13747 RVA: 0x0004BB60 File Offset: 0x00049D60
	public void CopyTo(int index, OfferDisplay[] array, int arrayIndex, int count)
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

	// Token: 0x060035B4 RID: 13748 RVA: 0x0004BC24 File Offset: 0x00049E24
	public OfferDisplay[] ToArray()
	{
		OfferDisplay[] array = new OfferDisplay[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060035B5 RID: 13749 RVA: 0x0004BC45 File Offset: 0x00049E45
	IEnumerator<OfferDisplay> IEnumerable<OfferDisplay>.GetEnumerator()
	{
		return new OfferDisplayVector.OfferDisplayVectorEnumerator(this);
	}

	// Token: 0x060035B6 RID: 13750 RVA: 0x0004BC4D File Offset: 0x00049E4D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new OfferDisplayVector.OfferDisplayVectorEnumerator(this);
	}

	// Token: 0x060035B7 RID: 13751 RVA: 0x0004BC55 File Offset: 0x00049E55
	public OfferDisplayVector.OfferDisplayVectorEnumerator GetEnumerator()
	{
		return new OfferDisplayVector.OfferDisplayVectorEnumerator(this);
	}

	// Token: 0x060035B8 RID: 13752 RVA: 0x0004BC5D File Offset: 0x00049E5D
	public OfferDisplayVector() : this(MothershipApiPINVOKE.new_OfferDisplayVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035B9 RID: 13753 RVA: 0x0004BC78 File Offset: 0x00049E78
	public OfferDisplayVector(OfferDisplayVector other) : this(MothershipApiPINVOKE.new_OfferDisplayVector__SWIG_1(OfferDisplayVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035BA RID: 13754 RVA: 0x0004BC99 File Offset: 0x00049E99
	public void Clear()
	{
		MothershipApiPINVOKE.OfferDisplayVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035BB RID: 13755 RVA: 0x0004BCB3 File Offset: 0x00049EB3
	public void Add(OfferDisplay x)
	{
		MothershipApiPINVOKE.OfferDisplayVector_Add(this.swigCPtr, OfferDisplay.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035BC RID: 13756 RVA: 0x0004BCD3 File Offset: 0x00049ED3
	private uint size()
	{
		uint result = MothershipApiPINVOKE.OfferDisplayVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035BD RID: 13757 RVA: 0x0004BCED File Offset: 0x00049EED
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.OfferDisplayVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035BE RID: 13758 RVA: 0x0004BD07 File Offset: 0x00049F07
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.OfferDisplayVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035BF RID: 13759 RVA: 0x0004BD21 File Offset: 0x00049F21
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.OfferDisplayVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C0 RID: 13760 RVA: 0x0004BD3C File Offset: 0x00049F3C
	public OfferDisplayVector(int capacity) : this(MothershipApiPINVOKE.new_OfferDisplayVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C1 RID: 13761 RVA: 0x0004BD58 File Offset: 0x00049F58
	private OfferDisplay getitemcopy(int index)
	{
		OfferDisplay result = new OfferDisplay(MothershipApiPINVOKE.OfferDisplayVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035C2 RID: 13762 RVA: 0x0004BD79 File Offset: 0x00049F79
	private OfferDisplay getitem(int index)
	{
		OfferDisplay result = new OfferDisplay(MothershipApiPINVOKE.OfferDisplayVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060035C3 RID: 13763 RVA: 0x0004BD9A File Offset: 0x00049F9A
	private void setitem(int index, OfferDisplay val)
	{
		MothershipApiPINVOKE.OfferDisplayVector_setitem(this.swigCPtr, index, OfferDisplay.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C4 RID: 13764 RVA: 0x0004BDBB File Offset: 0x00049FBB
	public void AddRange(OfferDisplayVector values)
	{
		MothershipApiPINVOKE.OfferDisplayVector_AddRange(this.swigCPtr, OfferDisplayVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C5 RID: 13765 RVA: 0x0004BDDB File Offset: 0x00049FDB
	private void _insert(int index, OfferDisplay x)
	{
		MothershipApiPINVOKE.OfferDisplayVector__insert(this.swigCPtr, index, OfferDisplay.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C6 RID: 13766 RVA: 0x0004BDFC File Offset: 0x00049FFC
	private void _insertRange(int index, OfferDisplayVector values)
	{
		MothershipApiPINVOKE.OfferDisplayVector__insertRange(this.swigCPtr, index, OfferDisplayVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C7 RID: 13767 RVA: 0x0004BE1D File Offset: 0x0004A01D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.OfferDisplayVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C8 RID: 13768 RVA: 0x0004BE38 File Offset: 0x0004A038
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.OfferDisplayVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035C9 RID: 13769 RVA: 0x0004BE54 File Offset: 0x0004A054
	public void Reverse()
	{
		MothershipApiPINVOKE.OfferDisplayVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035CA RID: 13770 RVA: 0x0004BE6E File Offset: 0x0004A06E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.OfferDisplayVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060035CB RID: 13771 RVA: 0x0004BE8A File Offset: 0x0004A08A
	private void _setRange(int index, OfferDisplayVector values)
	{
		MothershipApiPINVOKE.OfferDisplayVector__setRange(this.swigCPtr, index, OfferDisplayVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000458 RID: 1112
	private HandleRef swigCPtr;

	// Token: 0x04000459 RID: 1113
	protected bool swigCMemOwn;

	// Token: 0x0200039F RID: 927
	public sealed class OfferDisplayVectorEnumerator : IEnumerator, IEnumerator<OfferDisplay>, IDisposable
	{
		// Token: 0x060047C6 RID: 18374 RVA: 0x00078082 File Offset: 0x00076282
		public OfferDisplayVectorEnumerator(OfferDisplayVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060047C7 RID: 18375 RVA: 0x000780B0 File Offset: 0x000762B0
		public OfferDisplay Current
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
				return (OfferDisplay)this.currentObject;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060047C8 RID: 18376 RVA: 0x0007810A File Offset: 0x0007630A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047C9 RID: 18377 RVA: 0x00078114 File Offset: 0x00076314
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

		// Token: 0x060047CA RID: 18378 RVA: 0x00078174 File Offset: 0x00076374
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047CB RID: 18379 RVA: 0x000781A2 File Offset: 0x000763A2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400070B RID: 1803
		private OfferDisplayVector collectionRef;

		// Token: 0x0400070C RID: 1804
		private int currentIndex;

		// Token: 0x0400070D RID: 1805
		private object currentObject;

		// Token: 0x0400070E RID: 1806
		private int currentSize;
	}
}
