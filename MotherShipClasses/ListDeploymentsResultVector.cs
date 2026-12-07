using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000128 RID: 296
public class ListDeploymentsResultVector : IDisposable, IEnumerable, IEnumerable<MothershipTitleEnvDeployment>
{
	// Token: 0x06000DCE RID: 3534 RVA: 0x0002B828 File Offset: 0x00029A28
	internal ListDeploymentsResultVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x0002B844 File Offset: 0x00029A44
	internal static HandleRef getCPtr(ListDeploymentsResultVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x0002B85B File Offset: 0x00029A5B
	internal static HandleRef swigRelease(ListDeploymentsResultVector obj)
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

	// Token: 0x06000DD1 RID: 3537 RVA: 0x0002B894 File Offset: 0x00029A94
	~ListDeploymentsResultVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x0002B8C4 File Offset: 0x00029AC4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x0002B8D4 File Offset: 0x00029AD4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListDeploymentsResultVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x0002B94C File Offset: 0x00029B4C
	public ListDeploymentsResultVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipTitleEnvDeployment x = (MothershipTitleEnvDeployment)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x0002B9B4 File Offset: 0x00029BB4
	public ListDeploymentsResultVector(IEnumerable<MothershipTitleEnvDeployment> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipTitleEnvDeployment x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0002BA10 File Offset: 0x00029C10
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0002BA13 File Offset: 0x00029C13
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001F2 RID: 498
	public MothershipTitleEnvDeployment this[int index]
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

	// Token: 0x06000DDA RID: 3546 RVA: 0x0002BA59 File Offset: 0x00029C59
	public void Insert(int index, MothershipTitleEnvDeployment value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x0002BA80 File Offset: 0x00029C80
	public void InsertRange(int index, ListDeploymentsResultVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x0002BAA7 File Offset: 0x00029CA7
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x0002BAD0 File Offset: 0x00029CD0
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

	// Token: 0x06000DDE RID: 3550 RVA: 0x0002BB30 File Offset: 0x00029D30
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

	// Token: 0x06000DDF RID: 3551 RVA: 0x0002BB90 File Offset: 0x00029D90
	public void SetRange(int index, ListDeploymentsResultVector values)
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

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0002BBE6 File Offset: 0x00029DE6
	// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x0002BBEE File Offset: 0x00029DEE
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

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0002BC0F File Offset: 0x00029E0F
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0002BC17 File Offset: 0x00029E17
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0002BC1F File Offset: 0x00029E1F
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x0002BC22 File Offset: 0x00029E22
	public void CopyTo(MothershipTitleEnvDeployment[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x0002BC33 File Offset: 0x00029E33
	public void CopyTo(MothershipTitleEnvDeployment[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x0002BC44 File Offset: 0x00029E44
	public void CopyTo(int index, MothershipTitleEnvDeployment[] array, int arrayIndex, int count)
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

	// Token: 0x06000DE8 RID: 3560 RVA: 0x0002BD08 File Offset: 0x00029F08
	public MothershipTitleEnvDeployment[] ToArray()
	{
		MothershipTitleEnvDeployment[] array = new MothershipTitleEnvDeployment[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x0002BD29 File Offset: 0x00029F29
	IEnumerator<MothershipTitleEnvDeployment> IEnumerable<MothershipTitleEnvDeployment>.GetEnumerator()
	{
		return new ListDeploymentsResultVector.ListDeploymentsResultVectorEnumerator(this);
	}

	// Token: 0x06000DEA RID: 3562 RVA: 0x0002BD31 File Offset: 0x00029F31
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ListDeploymentsResultVector.ListDeploymentsResultVectorEnumerator(this);
	}

	// Token: 0x06000DEB RID: 3563 RVA: 0x0002BD39 File Offset: 0x00029F39
	public ListDeploymentsResultVector.ListDeploymentsResultVectorEnumerator GetEnumerator()
	{
		return new ListDeploymentsResultVector.ListDeploymentsResultVectorEnumerator(this);
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x0002BD41 File Offset: 0x00029F41
	public ListDeploymentsResultVector() : this(MothershipApiPINVOKE.new_ListDeploymentsResultVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DED RID: 3565 RVA: 0x0002BD5C File Offset: 0x00029F5C
	public ListDeploymentsResultVector(ListDeploymentsResultVector other) : this(MothershipApiPINVOKE.new_ListDeploymentsResultVector__SWIG_1(ListDeploymentsResultVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x0002BD7D File Offset: 0x00029F7D
	public void Clear()
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0002BD97 File Offset: 0x00029F97
	public void Add(MothershipTitleEnvDeployment x)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector_Add(this.swigCPtr, MothershipTitleEnvDeployment.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x0002BDB7 File Offset: 0x00029FB7
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ListDeploymentsResultVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0002BDD1 File Offset: 0x00029FD1
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ListDeploymentsResultVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x0002BDEB File Offset: 0x00029FEB
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ListDeploymentsResultVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x0002BE05 File Offset: 0x0002A005
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x0002BE20 File Offset: 0x0002A020
	public ListDeploymentsResultVector(int capacity) : this(MothershipApiPINVOKE.new_ListDeploymentsResultVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0002BE3C File Offset: 0x0002A03C
	private MothershipTitleEnvDeployment getitemcopy(int index)
	{
		MothershipTitleEnvDeployment result = new MothershipTitleEnvDeployment(MothershipApiPINVOKE.ListDeploymentsResultVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0002BE5D File Offset: 0x0002A05D
	private MothershipTitleEnvDeployment getitem(int index)
	{
		MothershipTitleEnvDeployment result = new MothershipTitleEnvDeployment(MothershipApiPINVOKE.ListDeploymentsResultVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0002BE7E File Offset: 0x0002A07E
	private void setitem(int index, MothershipTitleEnvDeployment val)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector_setitem(this.swigCPtr, index, MothershipTitleEnvDeployment.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x0002BE9F File Offset: 0x0002A09F
	public void AddRange(ListDeploymentsResultVector values)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector_AddRange(this.swigCPtr, ListDeploymentsResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x0002BEBF File Offset: 0x0002A0BF
	private void _insert(int index, MothershipTitleEnvDeployment x)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector__insert(this.swigCPtr, index, MothershipTitleEnvDeployment.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x0002BEE0 File Offset: 0x0002A0E0
	private void _insertRange(int index, ListDeploymentsResultVector values)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector__insertRange(this.swigCPtr, index, ListDeploymentsResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x0002BF01 File Offset: 0x0002A101
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x0002BF1C File Offset: 0x0002A11C
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x0002BF38 File Offset: 0x0002A138
	public void Reverse()
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x0002BF52 File Offset: 0x0002A152
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x0002BF6E File Offset: 0x0002A16E
	private void _setRange(int index, ListDeploymentsResultVector values)
	{
		MothershipApiPINVOKE.ListDeploymentsResultVector__setRange(this.swigCPtr, index, ListDeploymentsResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002B5 RID: 693
	private HandleRef swigCPtr;

	// Token: 0x040002B6 RID: 694
	protected bool swigCMemOwn;

	// Token: 0x02000366 RID: 870
	public sealed class ListDeploymentsResultVectorEnumerator : IEnumerator, IEnumerator<MothershipTitleEnvDeployment>, IDisposable
	{
		// Token: 0x060046A3 RID: 18083 RVA: 0x000764BA File Offset: 0x000746BA
		public ListDeploymentsResultVectorEnumerator(ListDeploymentsResultVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x060046A4 RID: 18084 RVA: 0x000764E8 File Offset: 0x000746E8
		public MothershipTitleEnvDeployment Current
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
				return (MothershipTitleEnvDeployment)this.currentObject;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060046A5 RID: 18085 RVA: 0x00076542 File Offset: 0x00074742
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060046A6 RID: 18086 RVA: 0x0007654C File Offset: 0x0007474C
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

		// Token: 0x060046A7 RID: 18087 RVA: 0x000765AC File Offset: 0x000747AC
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x000765DA File Offset: 0x000747DA
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006AE RID: 1710
		private ListDeploymentsResultVector collectionRef;

		// Token: 0x040006AF RID: 1711
		private int currentIndex;

		// Token: 0x040006B0 RID: 1712
		private object currentObject;

		// Token: 0x040006B1 RID: 1713
		private int currentSize;
	}
}
