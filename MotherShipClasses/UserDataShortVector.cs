using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020002BE RID: 702
public class UserDataShortVector : IDisposable, IEnumerable, IEnumerable<MothershipUserDataShort>
{
	// Token: 0x06004288 RID: 17032 RVA: 0x0006E9BB File Offset: 0x0006CBBB
	internal UserDataShortVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004289 RID: 17033 RVA: 0x0006E9D7 File Offset: 0x0006CBD7
	internal static HandleRef getCPtr(UserDataShortVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600428A RID: 17034 RVA: 0x0006E9EE File Offset: 0x0006CBEE
	internal static HandleRef swigRelease(UserDataShortVector obj)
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

	// Token: 0x0600428B RID: 17035 RVA: 0x0006EA28 File Offset: 0x0006CC28
	~UserDataShortVector()
	{
		this.Dispose(false);
	}

	// Token: 0x0600428C RID: 17036 RVA: 0x0006EA58 File Offset: 0x0006CC58
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600428D RID: 17037 RVA: 0x0006EA68 File Offset: 0x0006CC68
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserDataShortVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600428E RID: 17038 RVA: 0x0006EAE0 File Offset: 0x0006CCE0
	public UserDataShortVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipUserDataShort x = (MothershipUserDataShort)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600428F RID: 17039 RVA: 0x0006EB48 File Offset: 0x0006CD48
	public UserDataShortVector(IEnumerable<MothershipUserDataShort> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipUserDataShort x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700063A RID: 1594
	// (get) Token: 0x06004290 RID: 17040 RVA: 0x0006EBA4 File Offset: 0x0006CDA4
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700063B RID: 1595
	// (get) Token: 0x06004291 RID: 17041 RVA: 0x0006EBA7 File Offset: 0x0006CDA7
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700063C RID: 1596
	public MothershipUserDataShort this[int index]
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

	// Token: 0x06004294 RID: 17044 RVA: 0x0006EBED File Offset: 0x0006CDED
	public void Insert(int index, MothershipUserDataShort value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06004295 RID: 17045 RVA: 0x0006EC14 File Offset: 0x0006CE14
	public void InsertRange(int index, UserDataShortVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06004296 RID: 17046 RVA: 0x0006EC3B File Offset: 0x0006CE3B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06004297 RID: 17047 RVA: 0x0006EC64 File Offset: 0x0006CE64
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

	// Token: 0x06004298 RID: 17048 RVA: 0x0006ECC4 File Offset: 0x0006CEC4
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

	// Token: 0x06004299 RID: 17049 RVA: 0x0006ED24 File Offset: 0x0006CF24
	public void SetRange(int index, UserDataShortVector values)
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

	// Token: 0x1700063D RID: 1597
	// (get) Token: 0x0600429A RID: 17050 RVA: 0x0006ED7A File Offset: 0x0006CF7A
	// (set) Token: 0x0600429B RID: 17051 RVA: 0x0006ED82 File Offset: 0x0006CF82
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

	// Token: 0x1700063E RID: 1598
	// (get) Token: 0x0600429C RID: 17052 RVA: 0x0006EDA3 File Offset: 0x0006CFA3
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700063F RID: 1599
	// (get) Token: 0x0600429D RID: 17053 RVA: 0x0006EDAB File Offset: 0x0006CFAB
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000640 RID: 1600
	// (get) Token: 0x0600429E RID: 17054 RVA: 0x0006EDB3 File Offset: 0x0006CFB3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600429F RID: 17055 RVA: 0x0006EDB6 File Offset: 0x0006CFB6
	public void CopyTo(MothershipUserDataShort[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060042A0 RID: 17056 RVA: 0x0006EDC7 File Offset: 0x0006CFC7
	public void CopyTo(MothershipUserDataShort[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060042A1 RID: 17057 RVA: 0x0006EDD8 File Offset: 0x0006CFD8
	public void CopyTo(int index, MothershipUserDataShort[] array, int arrayIndex, int count)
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

	// Token: 0x060042A2 RID: 17058 RVA: 0x0006EE9C File Offset: 0x0006D09C
	public MothershipUserDataShort[] ToArray()
	{
		MothershipUserDataShort[] array = new MothershipUserDataShort[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060042A3 RID: 17059 RVA: 0x0006EEBD File Offset: 0x0006D0BD
	IEnumerator<MothershipUserDataShort> IEnumerable<MothershipUserDataShort>.GetEnumerator()
	{
		return new UserDataShortVector.UserDataShortVectorEnumerator(this);
	}

	// Token: 0x060042A4 RID: 17060 RVA: 0x0006EEC5 File Offset: 0x0006D0C5
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new UserDataShortVector.UserDataShortVectorEnumerator(this);
	}

	// Token: 0x060042A5 RID: 17061 RVA: 0x0006EECD File Offset: 0x0006D0CD
	public UserDataShortVector.UserDataShortVectorEnumerator GetEnumerator()
	{
		return new UserDataShortVector.UserDataShortVectorEnumerator(this);
	}

	// Token: 0x060042A6 RID: 17062 RVA: 0x0006EED5 File Offset: 0x0006D0D5
	public UserDataShortVector() : this(MothershipApiPINVOKE.new_UserDataShortVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042A7 RID: 17063 RVA: 0x0006EEF0 File Offset: 0x0006D0F0
	public UserDataShortVector(UserDataShortVector other) : this(MothershipApiPINVOKE.new_UserDataShortVector__SWIG_1(UserDataShortVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042A8 RID: 17064 RVA: 0x0006EF11 File Offset: 0x0006D111
	public void Clear()
	{
		MothershipApiPINVOKE.UserDataShortVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042A9 RID: 17065 RVA: 0x0006EF2B File Offset: 0x0006D12B
	public void Add(MothershipUserDataShort x)
	{
		MothershipApiPINVOKE.UserDataShortVector_Add(this.swigCPtr, MothershipUserDataShort.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042AA RID: 17066 RVA: 0x0006EF4B File Offset: 0x0006D14B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.UserDataShortVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042AB RID: 17067 RVA: 0x0006EF65 File Offset: 0x0006D165
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.UserDataShortVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042AC RID: 17068 RVA: 0x0006EF7F File Offset: 0x0006D17F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.UserDataShortVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042AD RID: 17069 RVA: 0x0006EF99 File Offset: 0x0006D199
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.UserDataShortVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042AE RID: 17070 RVA: 0x0006EFB4 File Offset: 0x0006D1B4
	public UserDataShortVector(int capacity) : this(MothershipApiPINVOKE.new_UserDataShortVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042AF RID: 17071 RVA: 0x0006EFD0 File Offset: 0x0006D1D0
	private MothershipUserDataShort getitemcopy(int index)
	{
		MothershipUserDataShort result = new MothershipUserDataShort(MothershipApiPINVOKE.UserDataShortVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042B0 RID: 17072 RVA: 0x0006EFF1 File Offset: 0x0006D1F1
	private MothershipUserDataShort getitem(int index)
	{
		MothershipUserDataShort result = new MothershipUserDataShort(MothershipApiPINVOKE.UserDataShortVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042B1 RID: 17073 RVA: 0x0006F012 File Offset: 0x0006D212
	private void setitem(int index, MothershipUserDataShort val)
	{
		MothershipApiPINVOKE.UserDataShortVector_setitem(this.swigCPtr, index, MothershipUserDataShort.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B2 RID: 17074 RVA: 0x0006F033 File Offset: 0x0006D233
	public void AddRange(UserDataShortVector values)
	{
		MothershipApiPINVOKE.UserDataShortVector_AddRange(this.swigCPtr, UserDataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B3 RID: 17075 RVA: 0x0006F053 File Offset: 0x0006D253
	private void _insert(int index, MothershipUserDataShort x)
	{
		MothershipApiPINVOKE.UserDataShortVector__insert(this.swigCPtr, index, MothershipUserDataShort.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B4 RID: 17076 RVA: 0x0006F074 File Offset: 0x0006D274
	private void _insertRange(int index, UserDataShortVector values)
	{
		MothershipApiPINVOKE.UserDataShortVector__insertRange(this.swigCPtr, index, UserDataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B5 RID: 17077 RVA: 0x0006F095 File Offset: 0x0006D295
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.UserDataShortVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B6 RID: 17078 RVA: 0x0006F0B0 File Offset: 0x0006D2B0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.UserDataShortVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B7 RID: 17079 RVA: 0x0006F0CC File Offset: 0x0006D2CC
	public void Reverse()
	{
		MothershipApiPINVOKE.UserDataShortVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B8 RID: 17080 RVA: 0x0006F0E6 File Offset: 0x0006D2E6
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.UserDataShortVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042B9 RID: 17081 RVA: 0x0006F102 File Offset: 0x0006D302
	private void _setRange(int index, UserDataShortVector values)
	{
		MothershipApiPINVOKE.UserDataShortVector__setRange(this.swigCPtr, index, UserDataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400060B RID: 1547
	private HandleRef swigCPtr;

	// Token: 0x0400060C RID: 1548
	protected bool swigCMemOwn;

	// Token: 0x020003F0 RID: 1008
	public sealed class UserDataShortVectorEnumerator : IEnumerator, IEnumerator<MothershipUserDataShort>, IDisposable
	{
		// Token: 0x0600493E RID: 18750 RVA: 0x0007A0E2 File Offset: 0x000782E2
		public UserDataShortVectorEnumerator(UserDataShortVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600493F RID: 18751 RVA: 0x0007A110 File Offset: 0x00078310
		public MothershipUserDataShort Current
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
				return (MothershipUserDataShort)this.currentObject;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06004940 RID: 18752 RVA: 0x0007A16A File Offset: 0x0007836A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004941 RID: 18753 RVA: 0x0007A174 File Offset: 0x00078374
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

		// Token: 0x06004942 RID: 18754 RVA: 0x0007A1D4 File Offset: 0x000783D4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004943 RID: 18755 RVA: 0x0007A202 File Offset: 0x00078402
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400077B RID: 1915
		private UserDataShortVector collectionRef;

		// Token: 0x0400077C RID: 1916
		private int currentIndex;

		// Token: 0x0400077D RID: 1917
		private object currentObject;

		// Token: 0x0400077E RID: 1918
		private int currentSize;
	}
}
