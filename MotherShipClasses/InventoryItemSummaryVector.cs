using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000115 RID: 277
public class InventoryItemSummaryVector : IDisposable, IEnumerable, IEnumerable<MothershipInventoryItemSummary>
{
	// Token: 0x06000CA9 RID: 3241 RVA: 0x00028575 File Offset: 0x00026775
	internal InventoryItemSummaryVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x00028591 File Offset: 0x00026791
	internal static HandleRef getCPtr(InventoryItemSummaryVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000CAB RID: 3243 RVA: 0x000285A8 File Offset: 0x000267A8
	internal static HandleRef swigRelease(InventoryItemSummaryVector obj)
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

	// Token: 0x06000CAC RID: 3244 RVA: 0x000285E0 File Offset: 0x000267E0
	~InventoryItemSummaryVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x00028610 File Offset: 0x00026810
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x00028620 File Offset: 0x00026820
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_InventoryItemSummaryVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x00028698 File Offset: 0x00026898
	public InventoryItemSummaryVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipInventoryItemSummary x = (MothershipInventoryItemSummary)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x00028700 File Offset: 0x00026900
	public InventoryItemSummaryVector(IEnumerable<MothershipInventoryItemSummary> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipInventoryItemSummary x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0002875C File Offset: 0x0002695C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0002875F File Offset: 0x0002695F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001C3 RID: 451
	public MothershipInventoryItemSummary this[int index]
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

	// Token: 0x06000CB5 RID: 3253 RVA: 0x000287A5 File Offset: 0x000269A5
	public void Insert(int index, MothershipInventoryItemSummary value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x000287CC File Offset: 0x000269CC
	public void InsertRange(int index, InventoryItemSummaryVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x000287F3 File Offset: 0x000269F3
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x0002881C File Offset: 0x00026A1C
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

	// Token: 0x06000CB9 RID: 3257 RVA: 0x0002887C File Offset: 0x00026A7C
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

	// Token: 0x06000CBA RID: 3258 RVA: 0x000288DC File Offset: 0x00026ADC
	public void SetRange(int index, InventoryItemSummaryVector values)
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

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06000CBB RID: 3259 RVA: 0x00028932 File Offset: 0x00026B32
	// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0002893A File Offset: 0x00026B3A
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

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0002895B File Offset: 0x00026B5B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00028963 File Offset: 0x00026B63
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0002896B File Offset: 0x00026B6B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000CC0 RID: 3264 RVA: 0x0002896E File Offset: 0x00026B6E
	public void CopyTo(MothershipInventoryItemSummary[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x0002897F File Offset: 0x00026B7F
	public void CopyTo(MothershipInventoryItemSummary[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x00028990 File Offset: 0x00026B90
	public void CopyTo(int index, MothershipInventoryItemSummary[] array, int arrayIndex, int count)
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

	// Token: 0x06000CC3 RID: 3267 RVA: 0x00028A54 File Offset: 0x00026C54
	public MothershipInventoryItemSummary[] ToArray()
	{
		MothershipInventoryItemSummary[] array = new MothershipInventoryItemSummary[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x00028A75 File Offset: 0x00026C75
	IEnumerator<MothershipInventoryItemSummary> IEnumerable<MothershipInventoryItemSummary>.GetEnumerator()
	{
		return new InventoryItemSummaryVector.InventoryItemSummaryVectorEnumerator(this);
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x00028A7D File Offset: 0x00026C7D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new InventoryItemSummaryVector.InventoryItemSummaryVectorEnumerator(this);
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x00028A85 File Offset: 0x00026C85
	public InventoryItemSummaryVector.InventoryItemSummaryVectorEnumerator GetEnumerator()
	{
		return new InventoryItemSummaryVector.InventoryItemSummaryVectorEnumerator(this);
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x00028A8D File Offset: 0x00026C8D
	public InventoryItemSummaryVector() : this(MothershipApiPINVOKE.new_InventoryItemSummaryVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x00028AA8 File Offset: 0x00026CA8
	public InventoryItemSummaryVector(InventoryItemSummaryVector other) : this(MothershipApiPINVOKE.new_InventoryItemSummaryVector__SWIG_1(InventoryItemSummaryVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x00028AC9 File Offset: 0x00026CC9
	public void Clear()
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x00028AE3 File Offset: 0x00026CE3
	public void Add(MothershipInventoryItemSummary x)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector_Add(this.swigCPtr, MothershipInventoryItemSummary.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x00028B03 File Offset: 0x00026D03
	private uint size()
	{
		uint result = MothershipApiPINVOKE.InventoryItemSummaryVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x00028B1D File Offset: 0x00026D1D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.InventoryItemSummaryVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x00028B37 File Offset: 0x00026D37
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.InventoryItemSummaryVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000CCE RID: 3278 RVA: 0x00028B51 File Offset: 0x00026D51
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x00028B6C File Offset: 0x00026D6C
	public InventoryItemSummaryVector(int capacity) : this(MothershipApiPINVOKE.new_InventoryItemSummaryVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x00028B88 File Offset: 0x00026D88
	private MothershipInventoryItemSummary getitemcopy(int index)
	{
		MothershipInventoryItemSummary result = new MothershipInventoryItemSummary(MothershipApiPINVOKE.InventoryItemSummaryVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x00028BA9 File Offset: 0x00026DA9
	private MothershipInventoryItemSummary getitem(int index)
	{
		MothershipInventoryItemSummary result = new MothershipInventoryItemSummary(MothershipApiPINVOKE.InventoryItemSummaryVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000CD2 RID: 3282 RVA: 0x00028BCA File Offset: 0x00026DCA
	private void setitem(int index, MothershipInventoryItemSummary val)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector_setitem(this.swigCPtr, index, MothershipInventoryItemSummary.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x00028BEB File Offset: 0x00026DEB
	public void AddRange(InventoryItemSummaryVector values)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector_AddRange(this.swigCPtr, InventoryItemSummaryVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x00028C0B File Offset: 0x00026E0B
	private void _insert(int index, MothershipInventoryItemSummary x)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector__insert(this.swigCPtr, index, MothershipInventoryItemSummary.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x00028C2C File Offset: 0x00026E2C
	private void _insertRange(int index, InventoryItemSummaryVector values)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector__insertRange(this.swigCPtr, index, InventoryItemSummaryVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x00028C4D File Offset: 0x00026E4D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x00028C68 File Offset: 0x00026E68
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x00028C84 File Offset: 0x00026E84
	public void Reverse()
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x00028C9E File Offset: 0x00026E9E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000CDA RID: 3290 RVA: 0x00028CBA File Offset: 0x00026EBA
	private void _setRange(int index, InventoryItemSummaryVector values)
	{
		MothershipApiPINVOKE.InventoryItemSummaryVector__setRange(this.swigCPtr, index, InventoryItemSummaryVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000287 RID: 647
	private HandleRef swigCPtr;

	// Token: 0x04000288 RID: 648
	protected bool swigCMemOwn;

	// Token: 0x0200035F RID: 863
	public sealed class InventoryItemSummaryVectorEnumerator : IEnumerator, IEnumerator<MothershipInventoryItemSummary>, IDisposable
	{
		// Token: 0x06004683 RID: 18051 RVA: 0x0007625A File Offset: 0x0007445A
		public InventoryItemSummaryVectorEnumerator(InventoryItemSummaryVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x00076288 File Offset: 0x00074488
		public MothershipInventoryItemSummary Current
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
				return (MothershipInventoryItemSummary)this.currentObject;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06004685 RID: 18053 RVA: 0x000762E2 File Offset: 0x000744E2
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004686 RID: 18054 RVA: 0x000762EC File Offset: 0x000744EC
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

		// Token: 0x06004687 RID: 18055 RVA: 0x0007634C File Offset: 0x0007454C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004688 RID: 18056 RVA: 0x0007637A File Offset: 0x0007457A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006A6 RID: 1702
		private InventoryItemSummaryVector collectionRef;

		// Token: 0x040006A7 RID: 1703
		private int currentIndex;

		// Token: 0x040006A8 RID: 1704
		private object currentObject;

		// Token: 0x040006A9 RID: 1705
		private int currentSize;
	}
}
