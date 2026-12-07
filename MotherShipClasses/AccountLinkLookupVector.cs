using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000007 RID: 7
public class AccountLinkLookupVector : IDisposable, IEnumerable, IEnumerable<AccountLinkLookupEntry>
{
	// Token: 0x06000062 RID: 98 RVA: 0x00002DF1 File Offset: 0x00000FF1
	internal AccountLinkLookupVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00002E0D File Offset: 0x0000100D
	internal static HandleRef getCPtr(AccountLinkLookupVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00002E24 File Offset: 0x00001024
	internal static HandleRef swigRelease(AccountLinkLookupVector obj)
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

	// Token: 0x06000065 RID: 101 RVA: 0x00002E5C File Offset: 0x0000105C
	~AccountLinkLookupVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00002E8C File Offset: 0x0000108C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00002E9C File Offset: 0x0000109C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AccountLinkLookupVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00002F14 File Offset: 0x00001114
	public AccountLinkLookupVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			AccountLinkLookupEntry x = (AccountLinkLookupEntry)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00002F7C File Offset: 0x0000117C
	public AccountLinkLookupVector(IEnumerable<AccountLinkLookupEntry> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (AccountLinkLookupEntry x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x0600006A RID: 106 RVA: 0x00002FD8 File Offset: 0x000011D8
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600006B RID: 107 RVA: 0x00002FDB File Offset: 0x000011DB
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000018 RID: 24
	public AccountLinkLookupEntry this[int index]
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

	// Token: 0x0600006E RID: 110 RVA: 0x00003021 File Offset: 0x00001221
	public void Insert(int index, AccountLinkLookupEntry value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00003048 File Offset: 0x00001248
	public void InsertRange(int index, AccountLinkLookupVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000070 RID: 112 RVA: 0x0000306F File Offset: 0x0000126F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00003098 File Offset: 0x00001298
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

	// Token: 0x06000072 RID: 114 RVA: 0x000030F8 File Offset: 0x000012F8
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

	// Token: 0x06000073 RID: 115 RVA: 0x00003158 File Offset: 0x00001358
	public void SetRange(int index, AccountLinkLookupVector values)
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

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x06000074 RID: 116 RVA: 0x000031AE File Offset: 0x000013AE
	// (set) Token: 0x06000075 RID: 117 RVA: 0x000031B6 File Offset: 0x000013B6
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

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x06000076 RID: 118 RVA: 0x000031D7 File Offset: 0x000013D7
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x06000077 RID: 119 RVA: 0x000031DF File Offset: 0x000013DF
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x06000078 RID: 120 RVA: 0x000031E7 File Offset: 0x000013E7
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000031EA File Offset: 0x000013EA
	public void CopyTo(AccountLinkLookupEntry[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000031FB File Offset: 0x000013FB
	public void CopyTo(AccountLinkLookupEntry[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0000320C File Offset: 0x0000140C
	public void CopyTo(int index, AccountLinkLookupEntry[] array, int arrayIndex, int count)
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

	// Token: 0x0600007C RID: 124 RVA: 0x000032D0 File Offset: 0x000014D0
	public AccountLinkLookupEntry[] ToArray()
	{
		AccountLinkLookupEntry[] array = new AccountLinkLookupEntry[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000032F1 File Offset: 0x000014F1
	IEnumerator<AccountLinkLookupEntry> IEnumerable<AccountLinkLookupEntry>.GetEnumerator()
	{
		return new AccountLinkLookupVector.AccountLinkLookupVectorEnumerator(this);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000032F9 File Offset: 0x000014F9
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new AccountLinkLookupVector.AccountLinkLookupVectorEnumerator(this);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00003301 File Offset: 0x00001501
	public AccountLinkLookupVector.AccountLinkLookupVectorEnumerator GetEnumerator()
	{
		return new AccountLinkLookupVector.AccountLinkLookupVectorEnumerator(this);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00003309 File Offset: 0x00001509
	public AccountLinkLookupVector() : this(MothershipApiPINVOKE.new_AccountLinkLookupVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00003324 File Offset: 0x00001524
	public AccountLinkLookupVector(AccountLinkLookupVector other) : this(MothershipApiPINVOKE.new_AccountLinkLookupVector__SWIG_1(AccountLinkLookupVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00003345 File Offset: 0x00001545
	public void Clear()
	{
		MothershipApiPINVOKE.AccountLinkLookupVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000083 RID: 131 RVA: 0x0000335F File Offset: 0x0000155F
	public void Add(AccountLinkLookupEntry x)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector_Add(this.swigCPtr, AccountLinkLookupEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000084 RID: 132 RVA: 0x0000337F File Offset: 0x0000157F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.AccountLinkLookupVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00003399 File Offset: 0x00001599
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.AccountLinkLookupVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000033B3 File Offset: 0x000015B3
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.AccountLinkLookupVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000033CD File Offset: 0x000015CD
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000033E8 File Offset: 0x000015E8
	public AccountLinkLookupVector(int capacity) : this(MothershipApiPINVOKE.new_AccountLinkLookupVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00003404 File Offset: 0x00001604
	private AccountLinkLookupEntry getitemcopy(int index)
	{
		AccountLinkLookupEntry result = new AccountLinkLookupEntry(MothershipApiPINVOKE.AccountLinkLookupVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00003425 File Offset: 0x00001625
	private AccountLinkLookupEntry getitem(int index)
	{
		AccountLinkLookupEntry result = new AccountLinkLookupEntry(MothershipApiPINVOKE.AccountLinkLookupVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00003446 File Offset: 0x00001646
	private void setitem(int index, AccountLinkLookupEntry val)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector_setitem(this.swigCPtr, index, AccountLinkLookupEntry.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00003467 File Offset: 0x00001667
	public void AddRange(AccountLinkLookupVector values)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector_AddRange(this.swigCPtr, AccountLinkLookupVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00003487 File Offset: 0x00001687
	private void _insert(int index, AccountLinkLookupEntry x)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector__insert(this.swigCPtr, index, AccountLinkLookupEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000034A8 File Offset: 0x000016A8
	private void _insertRange(int index, AccountLinkLookupVector values)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector__insertRange(this.swigCPtr, index, AccountLinkLookupVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000034C9 File Offset: 0x000016C9
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000090 RID: 144 RVA: 0x000034E4 File Offset: 0x000016E4
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00003500 File Offset: 0x00001700
	public void Reverse()
	{
		MothershipApiPINVOKE.AccountLinkLookupVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0000351A File Offset: 0x0000171A
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00003536 File Offset: 0x00001736
	private void _setRange(int index, AccountLinkLookupVector values)
	{
		MothershipApiPINVOKE.AccountLinkLookupVector__setRange(this.swigCPtr, index, AccountLinkLookupVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000014 RID: 20
	private HandleRef swigCPtr;

	// Token: 0x04000015 RID: 21
	protected bool swigCMemOwn;

	// Token: 0x020002F8 RID: 760
	public sealed class AccountLinkLookupVectorEnumerator : IEnumerator, IEnumerator<AccountLinkLookupEntry>, IDisposable
	{
		// Token: 0x060044D5 RID: 17621 RVA: 0x0007577A File Offset: 0x0007397A
		public AccountLinkLookupVectorEnumerator(AccountLinkLookupVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060044D6 RID: 17622 RVA: 0x000757A8 File Offset: 0x000739A8
		public AccountLinkLookupEntry Current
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
				return (AccountLinkLookupEntry)this.currentObject;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060044D7 RID: 17623 RVA: 0x00075802 File Offset: 0x00073A02
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060044D8 RID: 17624 RVA: 0x0007580C File Offset: 0x00073A0C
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

		// Token: 0x060044D9 RID: 17625 RVA: 0x0007586C File Offset: 0x00073A6C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060044DA RID: 17626 RVA: 0x0007589A File Offset: 0x00073A9A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000681 RID: 1665
		private AccountLinkLookupVector collectionRef;

		// Token: 0x04000682 RID: 1666
		private int currentIndex;

		// Token: 0x04000683 RID: 1667
		private object currentObject;

		// Token: 0x04000684 RID: 1668
		private int currentSize;
	}
}
