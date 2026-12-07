using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000004 RID: 4
public class AccountAssociationVector : IDisposable, IEnumerable, IEnumerable<MothershipAccountAssociation>
{
	// Token: 0x06000004 RID: 4 RVA: 0x0000207F File Offset: 0x0000027F
	internal AccountAssociationVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000005 RID: 5 RVA: 0x0000209B File Offset: 0x0000029B
	internal static HandleRef getCPtr(AccountAssociationVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x000020B2 File Offset: 0x000002B2
	internal static HandleRef swigRelease(AccountAssociationVector obj)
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

	// Token: 0x06000007 RID: 7 RVA: 0x000020EC File Offset: 0x000002EC
	~AccountAssociationVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0000211C File Offset: 0x0000031C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0000212C File Offset: 0x0000032C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AccountAssociationVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x000021A4 File Offset: 0x000003A4
	public AccountAssociationVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipAccountAssociation x = (MothershipAccountAssociation)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000220C File Offset: 0x0000040C
	public AccountAssociationVector(IEnumerable<MothershipAccountAssociation> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipAccountAssociation x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600000C RID: 12 RVA: 0x00002268 File Offset: 0x00000468
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600000D RID: 13 RVA: 0x0000226B File Offset: 0x0000046B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000003 RID: 3
	public MothershipAccountAssociation this[int index]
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

	// Token: 0x06000010 RID: 16 RVA: 0x000022B1 File Offset: 0x000004B1
	public void Insert(int index, MothershipAccountAssociation value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000022D8 File Offset: 0x000004D8
	public void InsertRange(int index, AccountAssociationVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000022FF File Offset: 0x000004FF
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002328 File Offset: 0x00000528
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

	// Token: 0x06000014 RID: 20 RVA: 0x00002388 File Offset: 0x00000588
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

	// Token: 0x06000015 RID: 21 RVA: 0x000023E8 File Offset: 0x000005E8
	public void SetRange(int index, AccountAssociationVector values)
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

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000016 RID: 22 RVA: 0x0000243E File Offset: 0x0000063E
	// (set) Token: 0x06000017 RID: 23 RVA: 0x00002446 File Offset: 0x00000646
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

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000018 RID: 24 RVA: 0x00002467 File Offset: 0x00000667
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000019 RID: 25 RVA: 0x0000246F File Offset: 0x0000066F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600001A RID: 26 RVA: 0x00002477 File Offset: 0x00000677
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600001B RID: 27 RVA: 0x0000247A File Offset: 0x0000067A
	public void CopyTo(MothershipAccountAssociation[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0000248B File Offset: 0x0000068B
	public void CopyTo(MothershipAccountAssociation[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0000249C File Offset: 0x0000069C
	public void CopyTo(int index, MothershipAccountAssociation[] array, int arrayIndex, int count)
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

	// Token: 0x0600001E RID: 30 RVA: 0x00002560 File Offset: 0x00000760
	public MothershipAccountAssociation[] ToArray()
	{
		MothershipAccountAssociation[] array = new MothershipAccountAssociation[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002581 File Offset: 0x00000781
	IEnumerator<MothershipAccountAssociation> IEnumerable<MothershipAccountAssociation>.GetEnumerator()
	{
		return new AccountAssociationVector.AccountAssociationVectorEnumerator(this);
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002589 File Offset: 0x00000789
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new AccountAssociationVector.AccountAssociationVectorEnumerator(this);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002591 File Offset: 0x00000791
	public AccountAssociationVector.AccountAssociationVectorEnumerator GetEnumerator()
	{
		return new AccountAssociationVector.AccountAssociationVectorEnumerator(this);
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002599 File Offset: 0x00000799
	public AccountAssociationVector() : this(MothershipApiPINVOKE.new_AccountAssociationVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000023 RID: 35 RVA: 0x000025B4 File Offset: 0x000007B4
	public AccountAssociationVector(AccountAssociationVector other) : this(MothershipApiPINVOKE.new_AccountAssociationVector__SWIG_1(AccountAssociationVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000024 RID: 36 RVA: 0x000025D5 File Offset: 0x000007D5
	public void Clear()
	{
		MothershipApiPINVOKE.AccountAssociationVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x000025EF File Offset: 0x000007EF
	public void Add(MothershipAccountAssociation x)
	{
		MothershipApiPINVOKE.AccountAssociationVector_Add(this.swigCPtr, MothershipAccountAssociation.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0000260F File Offset: 0x0000080F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.AccountAssociationVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00002629 File Offset: 0x00000829
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.AccountAssociationVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002643 File Offset: 0x00000843
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.AccountAssociationVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000265D File Offset: 0x0000085D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.AccountAssociationVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002678 File Offset: 0x00000878
	public AccountAssociationVector(int capacity) : this(MothershipApiPINVOKE.new_AccountAssociationVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002694 File Offset: 0x00000894
	private MothershipAccountAssociation getitemcopy(int index)
	{
		MothershipAccountAssociation result = new MothershipAccountAssociation(MothershipApiPINVOKE.AccountAssociationVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600002C RID: 44 RVA: 0x000026B5 File Offset: 0x000008B5
	private MothershipAccountAssociation getitem(int index)
	{
		MothershipAccountAssociation result = new MothershipAccountAssociation(MothershipApiPINVOKE.AccountAssociationVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x000026D6 File Offset: 0x000008D6
	private void setitem(int index, MothershipAccountAssociation val)
	{
		MothershipApiPINVOKE.AccountAssociationVector_setitem(this.swigCPtr, index, MothershipAccountAssociation.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600002E RID: 46 RVA: 0x000026F7 File Offset: 0x000008F7
	public void AddRange(AccountAssociationVector values)
	{
		MothershipApiPINVOKE.AccountAssociationVector_AddRange(this.swigCPtr, AccountAssociationVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00002717 File Offset: 0x00000917
	private void _insert(int index, MothershipAccountAssociation x)
	{
		MothershipApiPINVOKE.AccountAssociationVector__insert(this.swigCPtr, index, MothershipAccountAssociation.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00002738 File Offset: 0x00000938
	private void _insertRange(int index, AccountAssociationVector values)
	{
		MothershipApiPINVOKE.AccountAssociationVector__insertRange(this.swigCPtr, index, AccountAssociationVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00002759 File Offset: 0x00000959
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.AccountAssociationVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00002774 File Offset: 0x00000974
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.AccountAssociationVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002790 File Offset: 0x00000990
	public void Reverse()
	{
		MothershipApiPINVOKE.AccountAssociationVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000034 RID: 52 RVA: 0x000027AA File Offset: 0x000009AA
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.AccountAssociationVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000027C6 File Offset: 0x000009C6
	private void _setRange(int index, AccountAssociationVector values)
	{
		MothershipApiPINVOKE.AccountAssociationVector__setRange(this.swigCPtr, index, AccountAssociationVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000002 RID: 2
	private HandleRef swigCPtr;

	// Token: 0x04000003 RID: 3
	protected bool swigCMemOwn;

	// Token: 0x020002F7 RID: 759
	public sealed class AccountAssociationVectorEnumerator : IEnumerator, IEnumerator<MothershipAccountAssociation>, IDisposable
	{
		// Token: 0x060044CF RID: 17615 RVA: 0x0007564A File Offset: 0x0007384A
		public AccountAssociationVectorEnumerator(AccountAssociationVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060044D0 RID: 17616 RVA: 0x00075678 File Offset: 0x00073878
		public MothershipAccountAssociation Current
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
				return (MothershipAccountAssociation)this.currentObject;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060044D1 RID: 17617 RVA: 0x000756D2 File Offset: 0x000738D2
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x000756DC File Offset: 0x000738DC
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

		// Token: 0x060044D3 RID: 17619 RVA: 0x0007573C File Offset: 0x0007393C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x0007576A File Offset: 0x0007396A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400067D RID: 1661
		private AccountAssociationVector collectionRef;

		// Token: 0x0400067E RID: 1662
		private int currentIndex;

		// Token: 0x0400067F RID: 1663
		private object currentObject;

		// Token: 0x04000680 RID: 1664
		private int currentSize;
	}
}
