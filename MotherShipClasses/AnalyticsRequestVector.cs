using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000011 RID: 17
public class AnalyticsRequestVector : IDisposable, IEnumerable, IEnumerable<MothershipAnalyticsEvent>
{
	// Token: 0x06000112 RID: 274 RVA: 0x00004C8C File Offset: 0x00002E8C
	internal AnalyticsRequestVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00004CA8 File Offset: 0x00002EA8
	internal static HandleRef getCPtr(AnalyticsRequestVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00004CBF File Offset: 0x00002EBF
	internal static HandleRef swigRelease(AnalyticsRequestVector obj)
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

	// Token: 0x06000115 RID: 277 RVA: 0x00004CF8 File Offset: 0x00002EF8
	~AnalyticsRequestVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00004D28 File Offset: 0x00002F28
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00004D38 File Offset: 0x00002F38
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AnalyticsRequestVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00004DB0 File Offset: 0x00002FB0
	public AnalyticsRequestVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipAnalyticsEvent x = (MothershipAnalyticsEvent)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00004E18 File Offset: 0x00003018
	public AnalyticsRequestVector(IEnumerable<MothershipAnalyticsEvent> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipAnalyticsEvent x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x0600011A RID: 282 RVA: 0x00004E74 File Offset: 0x00003074
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x0600011B RID: 283 RVA: 0x00004E77 File Offset: 0x00003077
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700002D RID: 45
	public MothershipAnalyticsEvent this[int index]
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

	// Token: 0x0600011E RID: 286 RVA: 0x00004EBD File Offset: 0x000030BD
	public void Insert(int index, MothershipAnalyticsEvent value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00004EE4 File Offset: 0x000030E4
	public void InsertRange(int index, AnalyticsRequestVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00004F0B File Offset: 0x0000310B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00004F34 File Offset: 0x00003134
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

	// Token: 0x06000122 RID: 290 RVA: 0x00004F94 File Offset: 0x00003194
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

	// Token: 0x06000123 RID: 291 RVA: 0x00004FF4 File Offset: 0x000031F4
	public void SetRange(int index, AnalyticsRequestVector values)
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

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000124 RID: 292 RVA: 0x0000504A File Offset: 0x0000324A
	// (set) Token: 0x06000125 RID: 293 RVA: 0x00005052 File Offset: 0x00003252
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

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000126 RID: 294 RVA: 0x00005073 File Offset: 0x00003273
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000127 RID: 295 RVA: 0x0000507B File Offset: 0x0000327B
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000128 RID: 296 RVA: 0x00005083 File Offset: 0x00003283
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00005086 File Offset: 0x00003286
	public void CopyTo(MothershipAnalyticsEvent[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00005097 File Offset: 0x00003297
	public void CopyTo(MothershipAnalyticsEvent[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x000050A8 File Offset: 0x000032A8
	public void CopyTo(int index, MothershipAnalyticsEvent[] array, int arrayIndex, int count)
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

	// Token: 0x0600012C RID: 300 RVA: 0x0000516C File Offset: 0x0000336C
	public MothershipAnalyticsEvent[] ToArray()
	{
		MothershipAnalyticsEvent[] array = new MothershipAnalyticsEvent[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0000518D File Offset: 0x0000338D
	IEnumerator<MothershipAnalyticsEvent> IEnumerable<MothershipAnalyticsEvent>.GetEnumerator()
	{
		return new AnalyticsRequestVector.AnalyticsRequestVectorEnumerator(this);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00005195 File Offset: 0x00003395
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new AnalyticsRequestVector.AnalyticsRequestVectorEnumerator(this);
	}

	// Token: 0x0600012F RID: 303 RVA: 0x0000519D File Offset: 0x0000339D
	public AnalyticsRequestVector.AnalyticsRequestVectorEnumerator GetEnumerator()
	{
		return new AnalyticsRequestVector.AnalyticsRequestVectorEnumerator(this);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x000051A5 File Offset: 0x000033A5
	public AnalyticsRequestVector() : this(MothershipApiPINVOKE.new_AnalyticsRequestVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000131 RID: 305 RVA: 0x000051C0 File Offset: 0x000033C0
	public AnalyticsRequestVector(AnalyticsRequestVector other) : this(MothershipApiPINVOKE.new_AnalyticsRequestVector__SWIG_1(AnalyticsRequestVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000132 RID: 306 RVA: 0x000051E1 File Offset: 0x000033E1
	public void Clear()
	{
		MothershipApiPINVOKE.AnalyticsRequestVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000133 RID: 307 RVA: 0x000051FB File Offset: 0x000033FB
	public void Add(MothershipAnalyticsEvent x)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector_Add(this.swigCPtr, MothershipAnalyticsEvent.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000134 RID: 308 RVA: 0x0000521B File Offset: 0x0000341B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.AnalyticsRequestVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00005235 File Offset: 0x00003435
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.AnalyticsRequestVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0000524F File Offset: 0x0000344F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.AnalyticsRequestVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x00005269 File Offset: 0x00003469
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00005284 File Offset: 0x00003484
	public AnalyticsRequestVector(int capacity) : this(MothershipApiPINVOKE.new_AnalyticsRequestVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000052A0 File Offset: 0x000034A0
	private MothershipAnalyticsEvent getitemcopy(int index)
	{
		MothershipAnalyticsEvent result = new MothershipAnalyticsEvent(MothershipApiPINVOKE.AnalyticsRequestVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000052C1 File Offset: 0x000034C1
	private MothershipAnalyticsEvent getitem(int index)
	{
		MothershipAnalyticsEvent result = new MothershipAnalyticsEvent(MothershipApiPINVOKE.AnalyticsRequestVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600013B RID: 315 RVA: 0x000052E2 File Offset: 0x000034E2
	private void setitem(int index, MothershipAnalyticsEvent val)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector_setitem(this.swigCPtr, index, MothershipAnalyticsEvent.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00005303 File Offset: 0x00003503
	public void AddRange(AnalyticsRequestVector values)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector_AddRange(this.swigCPtr, AnalyticsRequestVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00005323 File Offset: 0x00003523
	private void _insert(int index, MothershipAnalyticsEvent x)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector__insert(this.swigCPtr, index, MothershipAnalyticsEvent.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00005344 File Offset: 0x00003544
	private void _insertRange(int index, AnalyticsRequestVector values)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector__insertRange(this.swigCPtr, index, AnalyticsRequestVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00005365 File Offset: 0x00003565
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00005380 File Offset: 0x00003580
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000539C File Offset: 0x0000359C
	public void Reverse()
	{
		MothershipApiPINVOKE.AnalyticsRequestVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000142 RID: 322 RVA: 0x000053B6 File Offset: 0x000035B6
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000143 RID: 323 RVA: 0x000053D2 File Offset: 0x000035D2
	private void _setRange(int index, AnalyticsRequestVector values)
	{
		MothershipApiPINVOKE.AnalyticsRequestVector__setRange(this.swigCPtr, index, AnalyticsRequestVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400002C RID: 44
	private HandleRef swigCPtr;

	// Token: 0x0400002D RID: 45
	protected bool swigCMemOwn;

	// Token: 0x020002FD RID: 765
	public sealed class AnalyticsRequestVectorEnumerator : IEnumerator, IEnumerator<MothershipAnalyticsEvent>, IDisposable
	{
		// Token: 0x060044ED RID: 17645 RVA: 0x000759DA File Offset: 0x00073BDA
		public AnalyticsRequestVectorEnumerator(AnalyticsRequestVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060044EE RID: 17646 RVA: 0x00075A08 File Offset: 0x00073C08
		public MothershipAnalyticsEvent Current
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
				return (MothershipAnalyticsEvent)this.currentObject;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060044EF RID: 17647 RVA: 0x00075A62 File Offset: 0x00073C62
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060044F0 RID: 17648 RVA: 0x00075A6C File Offset: 0x00073C6C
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

		// Token: 0x060044F1 RID: 17649 RVA: 0x00075ACC File Offset: 0x00073CCC
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x00075AFA File Offset: 0x00073CFA
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000689 RID: 1673
		private AnalyticsRequestVector collectionRef;

		// Token: 0x0400068A RID: 1674
		private int currentIndex;

		// Token: 0x0400068B RID: 1675
		private object currentObject;

		// Token: 0x0400068C RID: 1676
		private int currentSize;
	}
}
