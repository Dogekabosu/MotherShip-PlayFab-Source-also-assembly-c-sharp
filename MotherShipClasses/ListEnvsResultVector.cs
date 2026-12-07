using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000132 RID: 306
public class ListEnvsResultVector : IDisposable, IEnumerable, IEnumerable<MothershipTitleEnvironment>
{
	// Token: 0x06000E76 RID: 3702 RVA: 0x0002D4FC File Offset: 0x0002B6FC
	internal ListEnvsResultVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0002D518 File Offset: 0x0002B718
	internal static HandleRef getCPtr(ListEnvsResultVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x0002D52F File Offset: 0x0002B72F
	internal static HandleRef swigRelease(ListEnvsResultVector obj)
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

	// Token: 0x06000E79 RID: 3705 RVA: 0x0002D568 File Offset: 0x0002B768
	~ListEnvsResultVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0002D598 File Offset: 0x0002B798
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x0002D5A8 File Offset: 0x0002B7A8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEnvsResultVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x0002D620 File Offset: 0x0002B820
	public ListEnvsResultVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipTitleEnvironment x = (MothershipTitleEnvironment)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x0002D688 File Offset: 0x0002B888
	public ListEnvsResultVector(IEnumerable<MothershipTitleEnvironment> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipTitleEnvironment x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06000E7E RID: 3710 RVA: 0x0002D6E4 File Offset: 0x0002B8E4
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0002D6E7 File Offset: 0x0002B8E7
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000205 RID: 517
	public MothershipTitleEnvironment this[int index]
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

	// Token: 0x06000E82 RID: 3714 RVA: 0x0002D72D File Offset: 0x0002B92D
	public void Insert(int index, MothershipTitleEnvironment value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x0002D754 File Offset: 0x0002B954
	public void InsertRange(int index, ListEnvsResultVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x0002D77B File Offset: 0x0002B97B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x0002D7A4 File Offset: 0x0002B9A4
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

	// Token: 0x06000E86 RID: 3718 RVA: 0x0002D804 File Offset: 0x0002BA04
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

	// Token: 0x06000E87 RID: 3719 RVA: 0x0002D864 File Offset: 0x0002BA64
	public void SetRange(int index, ListEnvsResultVector values)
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

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06000E88 RID: 3720 RVA: 0x0002D8BA File Offset: 0x0002BABA
	// (set) Token: 0x06000E89 RID: 3721 RVA: 0x0002D8C2 File Offset: 0x0002BAC2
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

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x06000E8A RID: 3722 RVA: 0x0002D8E3 File Offset: 0x0002BAE3
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000E8B RID: 3723 RVA: 0x0002D8EB File Offset: 0x0002BAEB
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000E8C RID: 3724 RVA: 0x0002D8F3 File Offset: 0x0002BAF3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x0002D8F6 File Offset: 0x0002BAF6
	public void CopyTo(MothershipTitleEnvironment[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x0002D907 File Offset: 0x0002BB07
	public void CopyTo(MothershipTitleEnvironment[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0002D918 File Offset: 0x0002BB18
	public void CopyTo(int index, MothershipTitleEnvironment[] array, int arrayIndex, int count)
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

	// Token: 0x06000E90 RID: 3728 RVA: 0x0002D9DC File Offset: 0x0002BBDC
	public MothershipTitleEnvironment[] ToArray()
	{
		MothershipTitleEnvironment[] array = new MothershipTitleEnvironment[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0002D9FD File Offset: 0x0002BBFD
	IEnumerator<MothershipTitleEnvironment> IEnumerable<MothershipTitleEnvironment>.GetEnumerator()
	{
		return new ListEnvsResultVector.ListEnvsResultVectorEnumerator(this);
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0002DA05 File Offset: 0x0002BC05
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ListEnvsResultVector.ListEnvsResultVectorEnumerator(this);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0002DA0D File Offset: 0x0002BC0D
	public ListEnvsResultVector.ListEnvsResultVectorEnumerator GetEnumerator()
	{
		return new ListEnvsResultVector.ListEnvsResultVectorEnumerator(this);
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0002DA15 File Offset: 0x0002BC15
	public ListEnvsResultVector() : this(MothershipApiPINVOKE.new_ListEnvsResultVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x0002DA30 File Offset: 0x0002BC30
	public ListEnvsResultVector(ListEnvsResultVector other) : this(MothershipApiPINVOKE.new_ListEnvsResultVector__SWIG_1(ListEnvsResultVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0002DA51 File Offset: 0x0002BC51
	public void Clear()
	{
		MothershipApiPINVOKE.ListEnvsResultVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x0002DA6B File Offset: 0x0002BC6B
	public void Add(MothershipTitleEnvironment x)
	{
		MothershipApiPINVOKE.ListEnvsResultVector_Add(this.swigCPtr, MothershipTitleEnvironment.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x0002DA8B File Offset: 0x0002BC8B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ListEnvsResultVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x0002DAA5 File Offset: 0x0002BCA5
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ListEnvsResultVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x0002DABF File Offset: 0x0002BCBF
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ListEnvsResultVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x0002DAD9 File Offset: 0x0002BCD9
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ListEnvsResultVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x0002DAF4 File Offset: 0x0002BCF4
	public ListEnvsResultVector(int capacity) : this(MothershipApiPINVOKE.new_ListEnvsResultVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x0002DB10 File Offset: 0x0002BD10
	private MothershipTitleEnvironment getitemcopy(int index)
	{
		MothershipTitleEnvironment result = new MothershipTitleEnvironment(MothershipApiPINVOKE.ListEnvsResultVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x0002DB31 File Offset: 0x0002BD31
	private MothershipTitleEnvironment getitem(int index)
	{
		MothershipTitleEnvironment result = new MothershipTitleEnvironment(MothershipApiPINVOKE.ListEnvsResultVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x0002DB52 File Offset: 0x0002BD52
	private void setitem(int index, MothershipTitleEnvironment val)
	{
		MothershipApiPINVOKE.ListEnvsResultVector_setitem(this.swigCPtr, index, MothershipTitleEnvironment.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x0002DB73 File Offset: 0x0002BD73
	public void AddRange(ListEnvsResultVector values)
	{
		MothershipApiPINVOKE.ListEnvsResultVector_AddRange(this.swigCPtr, ListEnvsResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x0002DB93 File Offset: 0x0002BD93
	private void _insert(int index, MothershipTitleEnvironment x)
	{
		MothershipApiPINVOKE.ListEnvsResultVector__insert(this.swigCPtr, index, MothershipTitleEnvironment.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x0002DBB4 File Offset: 0x0002BDB4
	private void _insertRange(int index, ListEnvsResultVector values)
	{
		MothershipApiPINVOKE.ListEnvsResultVector__insertRange(this.swigCPtr, index, ListEnvsResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x0002DBD5 File Offset: 0x0002BDD5
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ListEnvsResultVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x0002DBF0 File Offset: 0x0002BDF0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ListEnvsResultVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x0002DC0C File Offset: 0x0002BE0C
	public void Reverse()
	{
		MothershipApiPINVOKE.ListEnvsResultVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x0002DC26 File Offset: 0x0002BE26
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ListEnvsResultVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x0002DC42 File Offset: 0x0002BE42
	private void _setRange(int index, ListEnvsResultVector values)
	{
		MothershipApiPINVOKE.ListEnvsResultVector__setRange(this.swigCPtr, index, ListEnvsResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002C7 RID: 711
	private HandleRef swigCPtr;

	// Token: 0x040002C8 RID: 712
	protected bool swigCMemOwn;

	// Token: 0x0200036A RID: 874
	public sealed class ListEnvsResultVectorEnumerator : IEnumerator, IEnumerator<MothershipTitleEnvironment>, IDisposable
	{
		// Token: 0x060046B7 RID: 18103 RVA: 0x0007671A File Offset: 0x0007491A
		public ListEnvsResultVectorEnumerator(ListEnvsResultVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060046B8 RID: 18104 RVA: 0x00076748 File Offset: 0x00074948
		public MothershipTitleEnvironment Current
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
				return (MothershipTitleEnvironment)this.currentObject;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060046B9 RID: 18105 RVA: 0x000767A2 File Offset: 0x000749A2
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060046BA RID: 18106 RVA: 0x000767AC File Offset: 0x000749AC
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

		// Token: 0x060046BB RID: 18107 RVA: 0x0007680C File Offset: 0x00074A0C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060046BC RID: 18108 RVA: 0x0007683A File Offset: 0x00074A3A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006B6 RID: 1718
		private ListEnvsResultVector collectionRef;

		// Token: 0x040006B7 RID: 1719
		private int currentIndex;

		// Token: 0x040006B8 RID: 1720
		private object currentObject;

		// Token: 0x040006B9 RID: 1721
		private int currentSize;
	}
}
