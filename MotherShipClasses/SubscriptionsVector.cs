using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000257 RID: 599
public class SubscriptionsVector : IDisposable, IEnumerable, IEnumerable<Subscription>
{
	// Token: 0x06003D6A RID: 15722 RVA: 0x000605D3 File Offset: 0x0005E7D3
	internal SubscriptionsVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003D6B RID: 15723 RVA: 0x000605EF File Offset: 0x0005E7EF
	internal static HandleRef getCPtr(SubscriptionsVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003D6C RID: 15724 RVA: 0x00060606 File Offset: 0x0005E806
	internal static HandleRef swigRelease(SubscriptionsVector obj)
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

	// Token: 0x06003D6D RID: 15725 RVA: 0x00060640 File Offset: 0x0005E840
	~SubscriptionsVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003D6E RID: 15726 RVA: 0x00060670 File Offset: 0x0005E870
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x00060680 File Offset: 0x0005E880
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SubscriptionsVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003D70 RID: 15728 RVA: 0x000606F8 File Offset: 0x0005E8F8
	public SubscriptionsVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			Subscription x = (Subscription)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003D71 RID: 15729 RVA: 0x00060760 File Offset: 0x0005E960
	public SubscriptionsVector(IEnumerable<Subscription> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (Subscription x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000571 RID: 1393
	// (get) Token: 0x06003D72 RID: 15730 RVA: 0x000607BC File Offset: 0x0005E9BC
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000572 RID: 1394
	// (get) Token: 0x06003D73 RID: 15731 RVA: 0x000607BF File Offset: 0x0005E9BF
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000573 RID: 1395
	public Subscription this[int index]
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

	// Token: 0x06003D76 RID: 15734 RVA: 0x00060805 File Offset: 0x0005EA05
	public void Insert(int index, Subscription value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003D77 RID: 15735 RVA: 0x0006082C File Offset: 0x0005EA2C
	public void InsertRange(int index, SubscriptionsVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003D78 RID: 15736 RVA: 0x00060853 File Offset: 0x0005EA53
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003D79 RID: 15737 RVA: 0x0006087C File Offset: 0x0005EA7C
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

	// Token: 0x06003D7A RID: 15738 RVA: 0x000608DC File Offset: 0x0005EADC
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

	// Token: 0x06003D7B RID: 15739 RVA: 0x0006093C File Offset: 0x0005EB3C
	public void SetRange(int index, SubscriptionsVector values)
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

	// Token: 0x17000574 RID: 1396
	// (get) Token: 0x06003D7C RID: 15740 RVA: 0x00060992 File Offset: 0x0005EB92
	// (set) Token: 0x06003D7D RID: 15741 RVA: 0x0006099A File Offset: 0x0005EB9A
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

	// Token: 0x17000575 RID: 1397
	// (get) Token: 0x06003D7E RID: 15742 RVA: 0x000609BB File Offset: 0x0005EBBB
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000576 RID: 1398
	// (get) Token: 0x06003D7F RID: 15743 RVA: 0x000609C3 File Offset: 0x0005EBC3
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000577 RID: 1399
	// (get) Token: 0x06003D80 RID: 15744 RVA: 0x000609CB File Offset: 0x0005EBCB
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003D81 RID: 15745 RVA: 0x000609CE File Offset: 0x0005EBCE
	public void CopyTo(Subscription[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003D82 RID: 15746 RVA: 0x000609DF File Offset: 0x0005EBDF
	public void CopyTo(Subscription[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003D83 RID: 15747 RVA: 0x000609F0 File Offset: 0x0005EBF0
	public void CopyTo(int index, Subscription[] array, int arrayIndex, int count)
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

	// Token: 0x06003D84 RID: 15748 RVA: 0x00060AB4 File Offset: 0x0005ECB4
	public Subscription[] ToArray()
	{
		Subscription[] array = new Subscription[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003D85 RID: 15749 RVA: 0x00060AD5 File Offset: 0x0005ECD5
	IEnumerator<Subscription> IEnumerable<Subscription>.GetEnumerator()
	{
		return new SubscriptionsVector.SubscriptionsVectorEnumerator(this);
	}

	// Token: 0x06003D86 RID: 15750 RVA: 0x00060ADD File Offset: 0x0005ECDD
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SubscriptionsVector.SubscriptionsVectorEnumerator(this);
	}

	// Token: 0x06003D87 RID: 15751 RVA: 0x00060AE5 File Offset: 0x0005ECE5
	public SubscriptionsVector.SubscriptionsVectorEnumerator GetEnumerator()
	{
		return new SubscriptionsVector.SubscriptionsVectorEnumerator(this);
	}

	// Token: 0x06003D88 RID: 15752 RVA: 0x00060AED File Offset: 0x0005ECED
	public SubscriptionsVector() : this(MothershipApiPINVOKE.new_SubscriptionsVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D89 RID: 15753 RVA: 0x00060B08 File Offset: 0x0005ED08
	public SubscriptionsVector(SubscriptionsVector other) : this(MothershipApiPINVOKE.new_SubscriptionsVector__SWIG_1(SubscriptionsVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D8A RID: 15754 RVA: 0x00060B29 File Offset: 0x0005ED29
	public void Clear()
	{
		MothershipApiPINVOKE.SubscriptionsVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D8B RID: 15755 RVA: 0x00060B43 File Offset: 0x0005ED43
	public void Add(Subscription x)
	{
		MothershipApiPINVOKE.SubscriptionsVector_Add(this.swigCPtr, Subscription.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D8C RID: 15756 RVA: 0x00060B63 File Offset: 0x0005ED63
	private uint size()
	{
		uint result = MothershipApiPINVOKE.SubscriptionsVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D8D RID: 15757 RVA: 0x00060B7D File Offset: 0x0005ED7D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.SubscriptionsVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D8E RID: 15758 RVA: 0x00060B97 File Offset: 0x0005ED97
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.SubscriptionsVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D8F RID: 15759 RVA: 0x00060BB1 File Offset: 0x0005EDB1
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.SubscriptionsVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D90 RID: 15760 RVA: 0x00060BCC File Offset: 0x0005EDCC
	public SubscriptionsVector(int capacity) : this(MothershipApiPINVOKE.new_SubscriptionsVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D91 RID: 15761 RVA: 0x00060BE8 File Offset: 0x0005EDE8
	private Subscription getitemcopy(int index)
	{
		Subscription result = new Subscription(MothershipApiPINVOKE.SubscriptionsVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D92 RID: 15762 RVA: 0x00060C09 File Offset: 0x0005EE09
	private Subscription getitem(int index)
	{
		Subscription result = new Subscription(MothershipApiPINVOKE.SubscriptionsVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D93 RID: 15763 RVA: 0x00060C2A File Offset: 0x0005EE2A
	private void setitem(int index, Subscription val)
	{
		MothershipApiPINVOKE.SubscriptionsVector_setitem(this.swigCPtr, index, Subscription.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D94 RID: 15764 RVA: 0x00060C4B File Offset: 0x0005EE4B
	public void AddRange(SubscriptionsVector values)
	{
		MothershipApiPINVOKE.SubscriptionsVector_AddRange(this.swigCPtr, SubscriptionsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D95 RID: 15765 RVA: 0x00060C6B File Offset: 0x0005EE6B
	private void _insert(int index, Subscription x)
	{
		MothershipApiPINVOKE.SubscriptionsVector__insert(this.swigCPtr, index, Subscription.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D96 RID: 15766 RVA: 0x00060C8C File Offset: 0x0005EE8C
	private void _insertRange(int index, SubscriptionsVector values)
	{
		MothershipApiPINVOKE.SubscriptionsVector__insertRange(this.swigCPtr, index, SubscriptionsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D97 RID: 15767 RVA: 0x00060CAD File Offset: 0x0005EEAD
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.SubscriptionsVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D98 RID: 15768 RVA: 0x00060CC8 File Offset: 0x0005EEC8
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.SubscriptionsVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D99 RID: 15769 RVA: 0x00060CE4 File Offset: 0x0005EEE4
	public void Reverse()
	{
		MothershipApiPINVOKE.SubscriptionsVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D9A RID: 15770 RVA: 0x00060CFE File Offset: 0x0005EEFE
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.SubscriptionsVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D9B RID: 15771 RVA: 0x00060D1A File Offset: 0x0005EF1A
	private void _setRange(int index, SubscriptionsVector values)
	{
		MothershipApiPINVOKE.SubscriptionsVector__setRange(this.swigCPtr, index, SubscriptionsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400054E RID: 1358
	private HandleRef swigCPtr;

	// Token: 0x0400054F RID: 1359
	protected bool swigCMemOwn;

	// Token: 0x020003CF RID: 975
	public sealed class SubscriptionsVectorEnumerator : IEnumerator, IEnumerator<Subscription>, IDisposable
	{
		// Token: 0x060048AC RID: 18604 RVA: 0x00079892 File Offset: 0x00077A92
		public SubscriptionsVectorEnumerator(SubscriptionsVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060048AD RID: 18605 RVA: 0x000798C0 File Offset: 0x00077AC0
		public Subscription Current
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
				return (Subscription)this.currentObject;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060048AE RID: 18606 RVA: 0x0007991A File Offset: 0x00077B1A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048AF RID: 18607 RVA: 0x00079924 File Offset: 0x00077B24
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

		// Token: 0x060048B0 RID: 18608 RVA: 0x00079984 File Offset: 0x00077B84
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048B1 RID: 18609 RVA: 0x000799B2 File Offset: 0x00077BB2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400075F RID: 1887
		private SubscriptionsVector collectionRef;

		// Token: 0x04000760 RID: 1888
		private int currentIndex;

		// Token: 0x04000761 RID: 1889
		private object currentObject;

		// Token: 0x04000762 RID: 1890
		private int currentSize;
	}
}
