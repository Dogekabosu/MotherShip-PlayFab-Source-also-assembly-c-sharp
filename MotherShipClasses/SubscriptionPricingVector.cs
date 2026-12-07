using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000255 RID: 597
public class SubscriptionPricingVector : IDisposable, IEnumerable, IEnumerable<SubscriptionPricingAndTerms>
{
	// Token: 0x06003D16 RID: 15638 RVA: 0x0005F991 File Offset: 0x0005DB91
	internal SubscriptionPricingVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003D17 RID: 15639 RVA: 0x0005F9AD File Offset: 0x0005DBAD
	internal static HandleRef getCPtr(SubscriptionPricingVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003D18 RID: 15640 RVA: 0x0005F9C4 File Offset: 0x0005DBC4
	internal static HandleRef swigRelease(SubscriptionPricingVector obj)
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

	// Token: 0x06003D19 RID: 15641 RVA: 0x0005F9FC File Offset: 0x0005DBFC
	~SubscriptionPricingVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003D1A RID: 15642 RVA: 0x0005FA2C File Offset: 0x0005DC2C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003D1B RID: 15643 RVA: 0x0005FA3C File Offset: 0x0005DC3C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SubscriptionPricingVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003D1C RID: 15644 RVA: 0x0005FAB4 File Offset: 0x0005DCB4
	public SubscriptionPricingVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			SubscriptionPricingAndTerms x = (SubscriptionPricingAndTerms)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003D1D RID: 15645 RVA: 0x0005FB1C File Offset: 0x0005DD1C
	public SubscriptionPricingVector(IEnumerable<SubscriptionPricingAndTerms> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (SubscriptionPricingAndTerms x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000565 RID: 1381
	// (get) Token: 0x06003D1E RID: 15646 RVA: 0x0005FB78 File Offset: 0x0005DD78
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000566 RID: 1382
	// (get) Token: 0x06003D1F RID: 15647 RVA: 0x0005FB7B File Offset: 0x0005DD7B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000567 RID: 1383
	public SubscriptionPricingAndTerms this[int index]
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

	// Token: 0x06003D22 RID: 15650 RVA: 0x0005FBC1 File Offset: 0x0005DDC1
	public void Insert(int index, SubscriptionPricingAndTerms value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003D23 RID: 15651 RVA: 0x0005FBE8 File Offset: 0x0005DDE8
	public void InsertRange(int index, SubscriptionPricingVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003D24 RID: 15652 RVA: 0x0005FC0F File Offset: 0x0005DE0F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003D25 RID: 15653 RVA: 0x0005FC38 File Offset: 0x0005DE38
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

	// Token: 0x06003D26 RID: 15654 RVA: 0x0005FC98 File Offset: 0x0005DE98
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

	// Token: 0x06003D27 RID: 15655 RVA: 0x0005FCF8 File Offset: 0x0005DEF8
	public void SetRange(int index, SubscriptionPricingVector values)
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

	// Token: 0x17000568 RID: 1384
	// (get) Token: 0x06003D28 RID: 15656 RVA: 0x0005FD4E File Offset: 0x0005DF4E
	// (set) Token: 0x06003D29 RID: 15657 RVA: 0x0005FD56 File Offset: 0x0005DF56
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

	// Token: 0x17000569 RID: 1385
	// (get) Token: 0x06003D2A RID: 15658 RVA: 0x0005FD77 File Offset: 0x0005DF77
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700056A RID: 1386
	// (get) Token: 0x06003D2B RID: 15659 RVA: 0x0005FD7F File Offset: 0x0005DF7F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700056B RID: 1387
	// (get) Token: 0x06003D2C RID: 15660 RVA: 0x0005FD87 File Offset: 0x0005DF87
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003D2D RID: 15661 RVA: 0x0005FD8A File Offset: 0x0005DF8A
	public void CopyTo(SubscriptionPricingAndTerms[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003D2E RID: 15662 RVA: 0x0005FD9B File Offset: 0x0005DF9B
	public void CopyTo(SubscriptionPricingAndTerms[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003D2F RID: 15663 RVA: 0x0005FDAC File Offset: 0x0005DFAC
	public void CopyTo(int index, SubscriptionPricingAndTerms[] array, int arrayIndex, int count)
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

	// Token: 0x06003D30 RID: 15664 RVA: 0x0005FE70 File Offset: 0x0005E070
	public SubscriptionPricingAndTerms[] ToArray()
	{
		SubscriptionPricingAndTerms[] array = new SubscriptionPricingAndTerms[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003D31 RID: 15665 RVA: 0x0005FE91 File Offset: 0x0005E091
	IEnumerator<SubscriptionPricingAndTerms> IEnumerable<SubscriptionPricingAndTerms>.GetEnumerator()
	{
		return new SubscriptionPricingVector.SubscriptionPricingVectorEnumerator(this);
	}

	// Token: 0x06003D32 RID: 15666 RVA: 0x0005FE99 File Offset: 0x0005E099
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SubscriptionPricingVector.SubscriptionPricingVectorEnumerator(this);
	}

	// Token: 0x06003D33 RID: 15667 RVA: 0x0005FEA1 File Offset: 0x0005E0A1
	public SubscriptionPricingVector.SubscriptionPricingVectorEnumerator GetEnumerator()
	{
		return new SubscriptionPricingVector.SubscriptionPricingVectorEnumerator(this);
	}

	// Token: 0x06003D34 RID: 15668 RVA: 0x0005FEA9 File Offset: 0x0005E0A9
	public SubscriptionPricingVector() : this(MothershipApiPINVOKE.new_SubscriptionPricingVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D35 RID: 15669 RVA: 0x0005FEC4 File Offset: 0x0005E0C4
	public SubscriptionPricingVector(SubscriptionPricingVector other) : this(MothershipApiPINVOKE.new_SubscriptionPricingVector__SWIG_1(SubscriptionPricingVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D36 RID: 15670 RVA: 0x0005FEE5 File Offset: 0x0005E0E5
	public void Clear()
	{
		MothershipApiPINVOKE.SubscriptionPricingVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D37 RID: 15671 RVA: 0x0005FEFF File Offset: 0x0005E0FF
	public void Add(SubscriptionPricingAndTerms x)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector_Add(this.swigCPtr, SubscriptionPricingAndTerms.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D38 RID: 15672 RVA: 0x0005FF1F File Offset: 0x0005E11F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.SubscriptionPricingVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D39 RID: 15673 RVA: 0x0005FF39 File Offset: 0x0005E139
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.SubscriptionPricingVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D3A RID: 15674 RVA: 0x0005FF53 File Offset: 0x0005E153
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.SubscriptionPricingVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D3B RID: 15675 RVA: 0x0005FF6D File Offset: 0x0005E16D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D3C RID: 15676 RVA: 0x0005FF88 File Offset: 0x0005E188
	public SubscriptionPricingVector(int capacity) : this(MothershipApiPINVOKE.new_SubscriptionPricingVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D3D RID: 15677 RVA: 0x0005FFA4 File Offset: 0x0005E1A4
	private SubscriptionPricingAndTerms getitemcopy(int index)
	{
		SubscriptionPricingAndTerms result = new SubscriptionPricingAndTerms(MothershipApiPINVOKE.SubscriptionPricingVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D3E RID: 15678 RVA: 0x0005FFC5 File Offset: 0x0005E1C5
	private SubscriptionPricingAndTerms getitem(int index)
	{
		SubscriptionPricingAndTerms result = new SubscriptionPricingAndTerms(MothershipApiPINVOKE.SubscriptionPricingVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D3F RID: 15679 RVA: 0x0005FFE6 File Offset: 0x0005E1E6
	private void setitem(int index, SubscriptionPricingAndTerms val)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector_setitem(this.swigCPtr, index, SubscriptionPricingAndTerms.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D40 RID: 15680 RVA: 0x00060007 File Offset: 0x0005E207
	public void AddRange(SubscriptionPricingVector values)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector_AddRange(this.swigCPtr, SubscriptionPricingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D41 RID: 15681 RVA: 0x00060027 File Offset: 0x0005E227
	private void _insert(int index, SubscriptionPricingAndTerms x)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector__insert(this.swigCPtr, index, SubscriptionPricingAndTerms.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D42 RID: 15682 RVA: 0x00060048 File Offset: 0x0005E248
	private void _insertRange(int index, SubscriptionPricingVector values)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector__insertRange(this.swigCPtr, index, SubscriptionPricingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D43 RID: 15683 RVA: 0x00060069 File Offset: 0x0005E269
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D44 RID: 15684 RVA: 0x00060084 File Offset: 0x0005E284
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D45 RID: 15685 RVA: 0x000600A0 File Offset: 0x0005E2A0
	public void Reverse()
	{
		MothershipApiPINVOKE.SubscriptionPricingVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D46 RID: 15686 RVA: 0x000600BA File Offset: 0x0005E2BA
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D47 RID: 15687 RVA: 0x000600D6 File Offset: 0x0005E2D6
	private void _setRange(int index, SubscriptionPricingVector values)
	{
		MothershipApiPINVOKE.SubscriptionPricingVector__setRange(this.swigCPtr, index, SubscriptionPricingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400054A RID: 1354
	private HandleRef swigCPtr;

	// Token: 0x0400054B RID: 1355
	protected bool swigCMemOwn;

	// Token: 0x020003CD RID: 973
	public sealed class SubscriptionPricingVectorEnumerator : IEnumerator, IEnumerator<SubscriptionPricingAndTerms>, IDisposable
	{
		// Token: 0x060048A0 RID: 18592 RVA: 0x00079602 File Offset: 0x00077802
		public SubscriptionPricingVectorEnumerator(SubscriptionPricingVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060048A1 RID: 18593 RVA: 0x00079630 File Offset: 0x00077830
		public SubscriptionPricingAndTerms Current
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
				return (SubscriptionPricingAndTerms)this.currentObject;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060048A2 RID: 18594 RVA: 0x0007968A File Offset: 0x0007788A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x00079694 File Offset: 0x00077894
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

		// Token: 0x060048A4 RID: 18596 RVA: 0x000796F4 File Offset: 0x000778F4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x00079722 File Offset: 0x00077922
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000756 RID: 1878
		private SubscriptionPricingVector collectionRef;

		// Token: 0x04000757 RID: 1879
		private int currentIndex;

		// Token: 0x04000758 RID: 1880
		private object currentObject;

		// Token: 0x04000759 RID: 1881
		private int currentSize;
	}
}
