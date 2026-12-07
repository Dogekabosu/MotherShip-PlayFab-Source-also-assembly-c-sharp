using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001F8 RID: 504
public class PurchaseResultsVector : IDisposable, IEnumerable, IEnumerable<MothershipPurchaseResult>
{
	// Token: 0x0600382E RID: 14382 RVA: 0x00051B20 File Offset: 0x0004FD20
	internal PurchaseResultsVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600382F RID: 14383 RVA: 0x00051B3C File Offset: 0x0004FD3C
	internal static HandleRef getCPtr(PurchaseResultsVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003830 RID: 14384 RVA: 0x00051B53 File Offset: 0x0004FD53
	internal static HandleRef swigRelease(PurchaseResultsVector obj)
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

	// Token: 0x06003831 RID: 14385 RVA: 0x00051B8C File Offset: 0x0004FD8C
	~PurchaseResultsVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003832 RID: 14386 RVA: 0x00051BBC File Offset: 0x0004FDBC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003833 RID: 14387 RVA: 0x00051BCC File Offset: 0x0004FDCC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PurchaseResultsVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003834 RID: 14388 RVA: 0x00051C44 File Offset: 0x0004FE44
	public PurchaseResultsVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipPurchaseResult x = (MothershipPurchaseResult)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003835 RID: 14389 RVA: 0x00051CAC File Offset: 0x0004FEAC
	public PurchaseResultsVector(IEnumerable<MothershipPurchaseResult> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipPurchaseResult x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700049C RID: 1180
	// (get) Token: 0x06003836 RID: 14390 RVA: 0x00051D08 File Offset: 0x0004FF08
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700049D RID: 1181
	// (get) Token: 0x06003837 RID: 14391 RVA: 0x00051D0B File Offset: 0x0004FF0B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700049E RID: 1182
	public MothershipPurchaseResult this[int index]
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

	// Token: 0x0600383A RID: 14394 RVA: 0x00051D51 File Offset: 0x0004FF51
	public void Insert(int index, MothershipPurchaseResult value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600383B RID: 14395 RVA: 0x00051D78 File Offset: 0x0004FF78
	public void InsertRange(int index, PurchaseResultsVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600383C RID: 14396 RVA: 0x00051D9F File Offset: 0x0004FF9F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x0600383D RID: 14397 RVA: 0x00051DC8 File Offset: 0x0004FFC8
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

	// Token: 0x0600383E RID: 14398 RVA: 0x00051E28 File Offset: 0x00050028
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

	// Token: 0x0600383F RID: 14399 RVA: 0x00051E88 File Offset: 0x00050088
	public void SetRange(int index, PurchaseResultsVector values)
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

	// Token: 0x1700049F RID: 1183
	// (get) Token: 0x06003840 RID: 14400 RVA: 0x00051EDE File Offset: 0x000500DE
	// (set) Token: 0x06003841 RID: 14401 RVA: 0x00051EE6 File Offset: 0x000500E6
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

	// Token: 0x170004A0 RID: 1184
	// (get) Token: 0x06003842 RID: 14402 RVA: 0x00051F07 File Offset: 0x00050107
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170004A1 RID: 1185
	// (get) Token: 0x06003843 RID: 14403 RVA: 0x00051F0F File Offset: 0x0005010F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170004A2 RID: 1186
	// (get) Token: 0x06003844 RID: 14404 RVA: 0x00051F17 File Offset: 0x00050117
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003845 RID: 14405 RVA: 0x00051F1A File Offset: 0x0005011A
	public void CopyTo(MothershipPurchaseResult[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003846 RID: 14406 RVA: 0x00051F2B File Offset: 0x0005012B
	public void CopyTo(MothershipPurchaseResult[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003847 RID: 14407 RVA: 0x00051F3C File Offset: 0x0005013C
	public void CopyTo(int index, MothershipPurchaseResult[] array, int arrayIndex, int count)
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

	// Token: 0x06003848 RID: 14408 RVA: 0x00052000 File Offset: 0x00050200
	public MothershipPurchaseResult[] ToArray()
	{
		MothershipPurchaseResult[] array = new MothershipPurchaseResult[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003849 RID: 14409 RVA: 0x00052021 File Offset: 0x00050221
	IEnumerator<MothershipPurchaseResult> IEnumerable<MothershipPurchaseResult>.GetEnumerator()
	{
		return new PurchaseResultsVector.PurchaseResultsVectorEnumerator(this);
	}

	// Token: 0x0600384A RID: 14410 RVA: 0x00052029 File Offset: 0x00050229
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new PurchaseResultsVector.PurchaseResultsVectorEnumerator(this);
	}

	// Token: 0x0600384B RID: 14411 RVA: 0x00052031 File Offset: 0x00050231
	public PurchaseResultsVector.PurchaseResultsVectorEnumerator GetEnumerator()
	{
		return new PurchaseResultsVector.PurchaseResultsVectorEnumerator(this);
	}

	// Token: 0x0600384C RID: 14412 RVA: 0x00052039 File Offset: 0x00050239
	public PurchaseResultsVector() : this(MothershipApiPINVOKE.new_PurchaseResultsVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600384D RID: 14413 RVA: 0x00052054 File Offset: 0x00050254
	public PurchaseResultsVector(PurchaseResultsVector other) : this(MothershipApiPINVOKE.new_PurchaseResultsVector__SWIG_1(PurchaseResultsVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600384E RID: 14414 RVA: 0x00052075 File Offset: 0x00050275
	public void Clear()
	{
		MothershipApiPINVOKE.PurchaseResultsVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600384F RID: 14415 RVA: 0x0005208F File Offset: 0x0005028F
	public void Add(MothershipPurchaseResult x)
	{
		MothershipApiPINVOKE.PurchaseResultsVector_Add(this.swigCPtr, MothershipPurchaseResult.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003850 RID: 14416 RVA: 0x000520AF File Offset: 0x000502AF
	private uint size()
	{
		uint result = MothershipApiPINVOKE.PurchaseResultsVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003851 RID: 14417 RVA: 0x000520C9 File Offset: 0x000502C9
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.PurchaseResultsVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003852 RID: 14418 RVA: 0x000520E3 File Offset: 0x000502E3
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.PurchaseResultsVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003853 RID: 14419 RVA: 0x000520FD File Offset: 0x000502FD
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.PurchaseResultsVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003854 RID: 14420 RVA: 0x00052118 File Offset: 0x00050318
	public PurchaseResultsVector(int capacity) : this(MothershipApiPINVOKE.new_PurchaseResultsVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003855 RID: 14421 RVA: 0x00052134 File Offset: 0x00050334
	private MothershipPurchaseResult getitemcopy(int index)
	{
		MothershipPurchaseResult result = new MothershipPurchaseResult(MothershipApiPINVOKE.PurchaseResultsVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003856 RID: 14422 RVA: 0x00052155 File Offset: 0x00050355
	private MothershipPurchaseResult getitem(int index)
	{
		MothershipPurchaseResult result = new MothershipPurchaseResult(MothershipApiPINVOKE.PurchaseResultsVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003857 RID: 14423 RVA: 0x00052176 File Offset: 0x00050376
	private void setitem(int index, MothershipPurchaseResult val)
	{
		MothershipApiPINVOKE.PurchaseResultsVector_setitem(this.swigCPtr, index, MothershipPurchaseResult.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003858 RID: 14424 RVA: 0x00052197 File Offset: 0x00050397
	public void AddRange(PurchaseResultsVector values)
	{
		MothershipApiPINVOKE.PurchaseResultsVector_AddRange(this.swigCPtr, PurchaseResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003859 RID: 14425 RVA: 0x000521B7 File Offset: 0x000503B7
	private void _insert(int index, MothershipPurchaseResult x)
	{
		MothershipApiPINVOKE.PurchaseResultsVector__insert(this.swigCPtr, index, MothershipPurchaseResult.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600385A RID: 14426 RVA: 0x000521D8 File Offset: 0x000503D8
	private void _insertRange(int index, PurchaseResultsVector values)
	{
		MothershipApiPINVOKE.PurchaseResultsVector__insertRange(this.swigCPtr, index, PurchaseResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600385B RID: 14427 RVA: 0x000521F9 File Offset: 0x000503F9
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.PurchaseResultsVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600385C RID: 14428 RVA: 0x00052214 File Offset: 0x00050414
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.PurchaseResultsVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600385D RID: 14429 RVA: 0x00052230 File Offset: 0x00050430
	public void Reverse()
	{
		MothershipApiPINVOKE.PurchaseResultsVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600385E RID: 14430 RVA: 0x0005224A File Offset: 0x0005044A
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.PurchaseResultsVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600385F RID: 14431 RVA: 0x00052266 File Offset: 0x00050466
	private void _setRange(int index, PurchaseResultsVector values)
	{
		MothershipApiPINVOKE.PurchaseResultsVector__setRange(this.swigCPtr, index, PurchaseResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400048B RID: 1163
	private HandleRef swigCPtr;

	// Token: 0x0400048C RID: 1164
	protected bool swigCMemOwn;

	// Token: 0x020003AB RID: 939
	public sealed class PurchaseResultsVectorEnumerator : IEnumerator, IEnumerator<MothershipPurchaseResult>, IDisposable
	{
		// Token: 0x0600480A RID: 18442 RVA: 0x00078CF2 File Offset: 0x00076EF2
		public PurchaseResultsVectorEnumerator(PurchaseResultsVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600480B RID: 18443 RVA: 0x00078D20 File Offset: 0x00076F20
		public MothershipPurchaseResult Current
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
				return (MothershipPurchaseResult)this.currentObject;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x0600480C RID: 18444 RVA: 0x00078D7A File Offset: 0x00076F7A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600480D RID: 18445 RVA: 0x00078D84 File Offset: 0x00076F84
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

		// Token: 0x0600480E RID: 18446 RVA: 0x00078DE4 File Offset: 0x00076FE4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600480F RID: 18447 RVA: 0x00078E12 File Offset: 0x00077012
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000736 RID: 1846
		private PurchaseResultsVector collectionRef;

		// Token: 0x04000737 RID: 1847
		private int currentIndex;

		// Token: 0x04000738 RID: 1848
		private object currentObject;

		// Token: 0x04000739 RID: 1849
		private int currentSize;
	}
}
