using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000117 RID: 279
public class JoinableGameSessionVector : IDisposable, IEnumerable, IEnumerable<JoinableGameSession>
{
	// Token: 0x06000CF4 RID: 3316 RVA: 0x00029069 File Offset: 0x00027269
	internal JoinableGameSessionVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x00029085 File Offset: 0x00027285
	internal static HandleRef getCPtr(JoinableGameSessionVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000CF6 RID: 3318 RVA: 0x0002909C File Offset: 0x0002729C
	internal static HandleRef swigRelease(JoinableGameSessionVector obj)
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

	// Token: 0x06000CF7 RID: 3319 RVA: 0x000290D4 File Offset: 0x000272D4
	~JoinableGameSessionVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000CF8 RID: 3320 RVA: 0x00029104 File Offset: 0x00027304
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x00029114 File Offset: 0x00027314
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_JoinableGameSessionVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000CFA RID: 3322 RVA: 0x0002918C File Offset: 0x0002738C
	public JoinableGameSessionVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			JoinableGameSession x = (JoinableGameSession)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x000291F4 File Offset: 0x000273F4
	public JoinableGameSessionVector(IEnumerable<JoinableGameSession> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (JoinableGameSession x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00029250 File Offset: 0x00027450
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00029253 File Offset: 0x00027453
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001D2 RID: 466
	public JoinableGameSession this[int index]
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

	// Token: 0x06000D00 RID: 3328 RVA: 0x00029299 File Offset: 0x00027499
	public void Insert(int index, JoinableGameSession value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x000292C0 File Offset: 0x000274C0
	public void InsertRange(int index, JoinableGameSessionVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x000292E7 File Offset: 0x000274E7
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x00029310 File Offset: 0x00027510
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

	// Token: 0x06000D04 RID: 3332 RVA: 0x00029370 File Offset: 0x00027570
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

	// Token: 0x06000D05 RID: 3333 RVA: 0x000293D0 File Offset: 0x000275D0
	public void SetRange(int index, JoinableGameSessionVector values)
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

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00029426 File Offset: 0x00027626
	// (set) Token: 0x06000D07 RID: 3335 RVA: 0x0002942E File Offset: 0x0002762E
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

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0002944F File Offset: 0x0002764F
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00029457 File Offset: 0x00027657
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0002945F File Offset: 0x0002765F
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000D0B RID: 3339 RVA: 0x00029462 File Offset: 0x00027662
	public void CopyTo(JoinableGameSession[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000D0C RID: 3340 RVA: 0x00029473 File Offset: 0x00027673
	public void CopyTo(JoinableGameSession[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x00029484 File Offset: 0x00027684
	public void CopyTo(int index, JoinableGameSession[] array, int arrayIndex, int count)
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

	// Token: 0x06000D0E RID: 3342 RVA: 0x00029548 File Offset: 0x00027748
	public JoinableGameSession[] ToArray()
	{
		JoinableGameSession[] array = new JoinableGameSession[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000D0F RID: 3343 RVA: 0x00029569 File Offset: 0x00027769
	IEnumerator<JoinableGameSession> IEnumerable<JoinableGameSession>.GetEnumerator()
	{
		return new JoinableGameSessionVector.JoinableGameSessionVectorEnumerator(this);
	}

	// Token: 0x06000D10 RID: 3344 RVA: 0x00029571 File Offset: 0x00027771
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new JoinableGameSessionVector.JoinableGameSessionVectorEnumerator(this);
	}

	// Token: 0x06000D11 RID: 3345 RVA: 0x00029579 File Offset: 0x00027779
	public JoinableGameSessionVector.JoinableGameSessionVectorEnumerator GetEnumerator()
	{
		return new JoinableGameSessionVector.JoinableGameSessionVectorEnumerator(this);
	}

	// Token: 0x06000D12 RID: 3346 RVA: 0x00029581 File Offset: 0x00027781
	public JoinableGameSessionVector() : this(MothershipApiPINVOKE.new_JoinableGameSessionVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D13 RID: 3347 RVA: 0x0002959C File Offset: 0x0002779C
	public JoinableGameSessionVector(JoinableGameSessionVector other) : this(MothershipApiPINVOKE.new_JoinableGameSessionVector__SWIG_1(JoinableGameSessionVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x000295BD File Offset: 0x000277BD
	public void Clear()
	{
		MothershipApiPINVOKE.JoinableGameSessionVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x000295D7 File Offset: 0x000277D7
	public void Add(JoinableGameSession x)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector_Add(this.swigCPtr, JoinableGameSession.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x000295F7 File Offset: 0x000277F7
	private uint size()
	{
		uint result = MothershipApiPINVOKE.JoinableGameSessionVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x00029611 File Offset: 0x00027811
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.JoinableGameSessionVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x0002962B File Offset: 0x0002782B
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.JoinableGameSessionVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x00029645 File Offset: 0x00027845
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x00029660 File Offset: 0x00027860
	public JoinableGameSessionVector(int capacity) : this(MothershipApiPINVOKE.new_JoinableGameSessionVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x0002967C File Offset: 0x0002787C
	private JoinableGameSession getitemcopy(int index)
	{
		JoinableGameSession result = new JoinableGameSession(MothershipApiPINVOKE.JoinableGameSessionVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x0002969D File Offset: 0x0002789D
	private JoinableGameSession getitem(int index)
	{
		JoinableGameSession result = new JoinableGameSession(MothershipApiPINVOKE.JoinableGameSessionVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000D1D RID: 3357 RVA: 0x000296BE File Offset: 0x000278BE
	private void setitem(int index, JoinableGameSession val)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector_setitem(this.swigCPtr, index, JoinableGameSession.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D1E RID: 3358 RVA: 0x000296DF File Offset: 0x000278DF
	public void AddRange(JoinableGameSessionVector values)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector_AddRange(this.swigCPtr, JoinableGameSessionVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x000296FF File Offset: 0x000278FF
	private void _insert(int index, JoinableGameSession x)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector__insert(this.swigCPtr, index, JoinableGameSession.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x00029720 File Offset: 0x00027920
	private void _insertRange(int index, JoinableGameSessionVector values)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector__insertRange(this.swigCPtr, index, JoinableGameSessionVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x00029741 File Offset: 0x00027941
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x0002975C File Offset: 0x0002795C
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x00029778 File Offset: 0x00027978
	public void Reverse()
	{
		MothershipApiPINVOKE.JoinableGameSessionVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x00029792 File Offset: 0x00027992
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x000297AE File Offset: 0x000279AE
	private void _setRange(int index, JoinableGameSessionVector values)
	{
		MothershipApiPINVOKE.JoinableGameSessionVector__setRange(this.swigCPtr, index, JoinableGameSessionVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000293 RID: 659
	private HandleRef swigCPtr;

	// Token: 0x04000294 RID: 660
	protected bool swigCMemOwn;

	// Token: 0x02000360 RID: 864
	public sealed class JoinableGameSessionVectorEnumerator : IEnumerator, IEnumerator<JoinableGameSession>, IDisposable
	{
		// Token: 0x06004689 RID: 18057 RVA: 0x0007638A File Offset: 0x0007458A
		public JoinableGameSessionVectorEnumerator(JoinableGameSessionVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x000763B8 File Offset: 0x000745B8
		public JoinableGameSession Current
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
				return (JoinableGameSession)this.currentObject;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x0600468B RID: 18059 RVA: 0x00076412 File Offset: 0x00074612
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600468C RID: 18060 RVA: 0x0007641C File Offset: 0x0007461C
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

		// Token: 0x0600468D RID: 18061 RVA: 0x0007647C File Offset: 0x0007467C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x000764AA File Offset: 0x000746AA
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006AA RID: 1706
		private JoinableGameSessionVector collectionRef;

		// Token: 0x040006AB RID: 1707
		private int currentIndex;

		// Token: 0x040006AC RID: 1708
		private object currentObject;

		// Token: 0x040006AD RID: 1709
		private int currentSize;
	}
}
