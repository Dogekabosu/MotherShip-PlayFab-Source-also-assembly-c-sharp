using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000008 RID: 8
public class AccountLinksVector : IDisposable, IEnumerable, IEnumerable<AccountLink>
{
	// Token: 0x06000094 RID: 148 RVA: 0x00003557 File Offset: 0x00001757
	internal AccountLinksVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00003573 File Offset: 0x00001773
	internal static HandleRef getCPtr(AccountLinksVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0000358A File Offset: 0x0000178A
	internal static HandleRef swigRelease(AccountLinksVector obj)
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

	// Token: 0x06000097 RID: 151 RVA: 0x000035C4 File Offset: 0x000017C4
	~AccountLinksVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000035F4 File Offset: 0x000017F4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00003604 File Offset: 0x00001804
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AccountLinksVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0000367C File Offset: 0x0000187C
	public AccountLinksVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			AccountLink x = (AccountLink)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x000036E4 File Offset: 0x000018E4
	public AccountLinksVector(IEnumerable<AccountLink> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (AccountLink x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600009C RID: 156 RVA: 0x00003740 File Offset: 0x00001940
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600009D RID: 157 RVA: 0x00003743 File Offset: 0x00001943
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700001F RID: 31
	public AccountLink this[int index]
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

	// Token: 0x060000A0 RID: 160 RVA: 0x00003789 File Offset: 0x00001989
	public void Insert(int index, AccountLink value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x000037B0 File Offset: 0x000019B0
	public void InsertRange(int index, AccountLinksVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x000037D7 File Offset: 0x000019D7
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00003800 File Offset: 0x00001A00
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

	// Token: 0x060000A4 RID: 164 RVA: 0x00003860 File Offset: 0x00001A60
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

	// Token: 0x060000A5 RID: 165 RVA: 0x000038C0 File Offset: 0x00001AC0
	public void SetRange(int index, AccountLinksVector values)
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

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x060000A6 RID: 166 RVA: 0x00003916 File Offset: 0x00001B16
	// (set) Token: 0x060000A7 RID: 167 RVA: 0x0000391E File Offset: 0x00001B1E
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

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000393F File Offset: 0x00001B3F
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003947 File Offset: 0x00001B47
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x060000AA RID: 170 RVA: 0x0000394F File Offset: 0x00001B4F
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00003952 File Offset: 0x00001B52
	public void CopyTo(AccountLink[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00003963 File Offset: 0x00001B63
	public void CopyTo(AccountLink[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00003974 File Offset: 0x00001B74
	public void CopyTo(int index, AccountLink[] array, int arrayIndex, int count)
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

	// Token: 0x060000AE RID: 174 RVA: 0x00003A38 File Offset: 0x00001C38
	public AccountLink[] ToArray()
	{
		AccountLink[] array = new AccountLink[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00003A59 File Offset: 0x00001C59
	IEnumerator<AccountLink> IEnumerable<AccountLink>.GetEnumerator()
	{
		return new AccountLinksVector.AccountLinksVectorEnumerator(this);
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00003A61 File Offset: 0x00001C61
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new AccountLinksVector.AccountLinksVectorEnumerator(this);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00003A69 File Offset: 0x00001C69
	public AccountLinksVector.AccountLinksVectorEnumerator GetEnumerator()
	{
		return new AccountLinksVector.AccountLinksVectorEnumerator(this);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00003A71 File Offset: 0x00001C71
	public AccountLinksVector() : this(MothershipApiPINVOKE.new_AccountLinksVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00003A8C File Offset: 0x00001C8C
	public AccountLinksVector(AccountLinksVector other) : this(MothershipApiPINVOKE.new_AccountLinksVector__SWIG_1(AccountLinksVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00003AAD File Offset: 0x00001CAD
	public void Clear()
	{
		MothershipApiPINVOKE.AccountLinksVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00003AC7 File Offset: 0x00001CC7
	public void Add(AccountLink x)
	{
		MothershipApiPINVOKE.AccountLinksVector_Add(this.swigCPtr, AccountLink.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00003AE7 File Offset: 0x00001CE7
	private uint size()
	{
		uint result = MothershipApiPINVOKE.AccountLinksVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00003B01 File Offset: 0x00001D01
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.AccountLinksVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00003B1B File Offset: 0x00001D1B
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.AccountLinksVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00003B35 File Offset: 0x00001D35
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.AccountLinksVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00003B50 File Offset: 0x00001D50
	public AccountLinksVector(int capacity) : this(MothershipApiPINVOKE.new_AccountLinksVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00003B6C File Offset: 0x00001D6C
	private AccountLink getitemcopy(int index)
	{
		AccountLink result = new AccountLink(MothershipApiPINVOKE.AccountLinksVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00003B8D File Offset: 0x00001D8D
	private AccountLink getitem(int index)
	{
		AccountLink result = new AccountLink(MothershipApiPINVOKE.AccountLinksVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00003BAE File Offset: 0x00001DAE
	private void setitem(int index, AccountLink val)
	{
		MothershipApiPINVOKE.AccountLinksVector_setitem(this.swigCPtr, index, AccountLink.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00003BCF File Offset: 0x00001DCF
	public void AddRange(AccountLinksVector values)
	{
		MothershipApiPINVOKE.AccountLinksVector_AddRange(this.swigCPtr, AccountLinksVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00003BEF File Offset: 0x00001DEF
	private void _insert(int index, AccountLink x)
	{
		MothershipApiPINVOKE.AccountLinksVector__insert(this.swigCPtr, index, AccountLink.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00003C10 File Offset: 0x00001E10
	private void _insertRange(int index, AccountLinksVector values)
	{
		MothershipApiPINVOKE.AccountLinksVector__insertRange(this.swigCPtr, index, AccountLinksVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00003C31 File Offset: 0x00001E31
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.AccountLinksVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00003C4C File Offset: 0x00001E4C
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.AccountLinksVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00003C68 File Offset: 0x00001E68
	public void Reverse()
	{
		MothershipApiPINVOKE.AccountLinksVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00003C82 File Offset: 0x00001E82
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.AccountLinksVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00003C9E File Offset: 0x00001E9E
	private void _setRange(int index, AccountLinksVector values)
	{
		MothershipApiPINVOKE.AccountLinksVector__setRange(this.swigCPtr, index, AccountLinksVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000016 RID: 22
	private HandleRef swigCPtr;

	// Token: 0x04000017 RID: 23
	protected bool swigCMemOwn;

	// Token: 0x020002F9 RID: 761
	public sealed class AccountLinksVectorEnumerator : IEnumerator, IEnumerator<AccountLink>, IDisposable
	{
		// Token: 0x060044DB RID: 17627 RVA: 0x000758AA File Offset: 0x00073AAA
		public AccountLinksVectorEnumerator(AccountLinksVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060044DC RID: 17628 RVA: 0x000758D8 File Offset: 0x00073AD8
		public AccountLink Current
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
				return (AccountLink)this.currentObject;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060044DD RID: 17629 RVA: 0x00075932 File Offset: 0x00073B32
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060044DE RID: 17630 RVA: 0x0007593C File Offset: 0x00073B3C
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

		// Token: 0x060044DF RID: 17631 RVA: 0x0007599C File Offset: 0x00073B9C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060044E0 RID: 17632 RVA: 0x000759CA File Offset: 0x00073BCA
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000685 RID: 1669
		private AccountLinksVector collectionRef;

		// Token: 0x04000686 RID: 1670
		private int currentIndex;

		// Token: 0x04000687 RID: 1671
		private object currentObject;

		// Token: 0x04000688 RID: 1672
		private int currentSize;
	}
}
