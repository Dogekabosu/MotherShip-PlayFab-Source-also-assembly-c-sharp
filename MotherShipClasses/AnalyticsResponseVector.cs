using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000012 RID: 18
public class AnalyticsResponseVector : IDisposable, IEnumerable, IEnumerable<MothershipAnalyticsResultEntry>
{
	// Token: 0x06000144 RID: 324 RVA: 0x000053F3 File Offset: 0x000035F3
	internal AnalyticsResponseVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000145 RID: 325 RVA: 0x0000540F File Offset: 0x0000360F
	internal static HandleRef getCPtr(AnalyticsResponseVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00005426 File Offset: 0x00003626
	internal static HandleRef swigRelease(AnalyticsResponseVector obj)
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

	// Token: 0x06000147 RID: 327 RVA: 0x00005460 File Offset: 0x00003660
	~AnalyticsResponseVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00005490 File Offset: 0x00003690
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x000054A0 File Offset: 0x000036A0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AnalyticsResponseVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00005518 File Offset: 0x00003718
	public AnalyticsResponseVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipAnalyticsResultEntry x = (MothershipAnalyticsResultEntry)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00005580 File Offset: 0x00003780
	public AnalyticsResponseVector(IEnumerable<MothershipAnalyticsResultEntry> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipAnalyticsResultEntry x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600014C RID: 332 RVA: 0x000055DC File Offset: 0x000037DC
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x0600014D RID: 333 RVA: 0x000055DF File Offset: 0x000037DF
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000034 RID: 52
	public MothershipAnalyticsResultEntry this[int index]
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

	// Token: 0x06000150 RID: 336 RVA: 0x00005625 File Offset: 0x00003825
	public void Insert(int index, MothershipAnalyticsResultEntry value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000151 RID: 337 RVA: 0x0000564C File Offset: 0x0000384C
	public void InsertRange(int index, AnalyticsResponseVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00005673 File Offset: 0x00003873
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x0000569C File Offset: 0x0000389C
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

	// Token: 0x06000154 RID: 340 RVA: 0x000056FC File Offset: 0x000038FC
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

	// Token: 0x06000155 RID: 341 RVA: 0x0000575C File Offset: 0x0000395C
	public void SetRange(int index, AnalyticsResponseVector values)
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

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x06000156 RID: 342 RVA: 0x000057B2 File Offset: 0x000039B2
	// (set) Token: 0x06000157 RID: 343 RVA: 0x000057BA File Offset: 0x000039BA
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

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x06000158 RID: 344 RVA: 0x000057DB File Offset: 0x000039DB
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x06000159 RID: 345 RVA: 0x000057E3 File Offset: 0x000039E3
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x0600015A RID: 346 RVA: 0x000057EB File Offset: 0x000039EB
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600015B RID: 347 RVA: 0x000057EE File Offset: 0x000039EE
	public void CopyTo(MothershipAnalyticsResultEntry[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x000057FF File Offset: 0x000039FF
	public void CopyTo(MothershipAnalyticsResultEntry[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00005810 File Offset: 0x00003A10
	public void CopyTo(int index, MothershipAnalyticsResultEntry[] array, int arrayIndex, int count)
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

	// Token: 0x0600015E RID: 350 RVA: 0x000058D4 File Offset: 0x00003AD4
	public MothershipAnalyticsResultEntry[] ToArray()
	{
		MothershipAnalyticsResultEntry[] array = new MothershipAnalyticsResultEntry[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x0600015F RID: 351 RVA: 0x000058F5 File Offset: 0x00003AF5
	IEnumerator<MothershipAnalyticsResultEntry> IEnumerable<MothershipAnalyticsResultEntry>.GetEnumerator()
	{
		return new AnalyticsResponseVector.AnalyticsResponseVectorEnumerator(this);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x000058FD File Offset: 0x00003AFD
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new AnalyticsResponseVector.AnalyticsResponseVectorEnumerator(this);
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00005905 File Offset: 0x00003B05
	public AnalyticsResponseVector.AnalyticsResponseVectorEnumerator GetEnumerator()
	{
		return new AnalyticsResponseVector.AnalyticsResponseVectorEnumerator(this);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000590D File Offset: 0x00003B0D
	public AnalyticsResponseVector() : this(MothershipApiPINVOKE.new_AnalyticsResponseVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00005928 File Offset: 0x00003B28
	public AnalyticsResponseVector(AnalyticsResponseVector other) : this(MothershipApiPINVOKE.new_AnalyticsResponseVector__SWIG_1(AnalyticsResponseVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00005949 File Offset: 0x00003B49
	public void Clear()
	{
		MothershipApiPINVOKE.AnalyticsResponseVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00005963 File Offset: 0x00003B63
	public void Add(MothershipAnalyticsResultEntry x)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector_Add(this.swigCPtr, MothershipAnalyticsResultEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00005983 File Offset: 0x00003B83
	private uint size()
	{
		uint result = MothershipApiPINVOKE.AnalyticsResponseVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000599D File Offset: 0x00003B9D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.AnalyticsResponseVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000168 RID: 360 RVA: 0x000059B7 File Offset: 0x00003BB7
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.AnalyticsResponseVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x000059D1 File Offset: 0x00003BD1
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600016A RID: 362 RVA: 0x000059EC File Offset: 0x00003BEC
	public AnalyticsResponseVector(int capacity) : this(MothershipApiPINVOKE.new_AnalyticsResponseVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00005A08 File Offset: 0x00003C08
	private MothershipAnalyticsResultEntry getitemcopy(int index)
	{
		MothershipAnalyticsResultEntry result = new MothershipAnalyticsResultEntry(MothershipApiPINVOKE.AnalyticsResponseVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00005A29 File Offset: 0x00003C29
	private MothershipAnalyticsResultEntry getitem(int index)
	{
		MothershipAnalyticsResultEntry result = new MothershipAnalyticsResultEntry(MothershipApiPINVOKE.AnalyticsResponseVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00005A4A File Offset: 0x00003C4A
	private void setitem(int index, MothershipAnalyticsResultEntry val)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector_setitem(this.swigCPtr, index, MothershipAnalyticsResultEntry.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00005A6B File Offset: 0x00003C6B
	public void AddRange(AnalyticsResponseVector values)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector_AddRange(this.swigCPtr, AnalyticsResponseVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00005A8B File Offset: 0x00003C8B
	private void _insert(int index, MothershipAnalyticsResultEntry x)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector__insert(this.swigCPtr, index, MothershipAnalyticsResultEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00005AAC File Offset: 0x00003CAC
	private void _insertRange(int index, AnalyticsResponseVector values)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector__insertRange(this.swigCPtr, index, AnalyticsResponseVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00005ACD File Offset: 0x00003CCD
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00005AE8 File Offset: 0x00003CE8
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00005B04 File Offset: 0x00003D04
	public void Reverse()
	{
		MothershipApiPINVOKE.AnalyticsResponseVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00005B1E File Offset: 0x00003D1E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00005B3A File Offset: 0x00003D3A
	private void _setRange(int index, AnalyticsResponseVector values)
	{
		MothershipApiPINVOKE.AnalyticsResponseVector__setRange(this.swigCPtr, index, AnalyticsResponseVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400002E RID: 46
	private HandleRef swigCPtr;

	// Token: 0x0400002F RID: 47
	protected bool swigCMemOwn;

	// Token: 0x020002FE RID: 766
	public sealed class AnalyticsResponseVectorEnumerator : IEnumerator, IEnumerator<MothershipAnalyticsResultEntry>, IDisposable
	{
		// Token: 0x060044F3 RID: 17651 RVA: 0x00075B0A File Offset: 0x00073D0A
		public AnalyticsResponseVectorEnumerator(AnalyticsResponseVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060044F4 RID: 17652 RVA: 0x00075B38 File Offset: 0x00073D38
		public MothershipAnalyticsResultEntry Current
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
				return (MothershipAnalyticsResultEntry)this.currentObject;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060044F5 RID: 17653 RVA: 0x00075B92 File Offset: 0x00073D92
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060044F6 RID: 17654 RVA: 0x00075B9C File Offset: 0x00073D9C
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

		// Token: 0x060044F7 RID: 17655 RVA: 0x00075BFC File Offset: 0x00073DFC
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060044F8 RID: 17656 RVA: 0x00075C2A File Offset: 0x00073E2A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400068D RID: 1677
		private AnalyticsResponseVector collectionRef;

		// Token: 0x0400068E RID: 1678
		private int currentIndex;

		// Token: 0x0400068F RID: 1679
		private object currentObject;

		// Token: 0x04000690 RID: 1680
		private int currentSize;
	}
}
