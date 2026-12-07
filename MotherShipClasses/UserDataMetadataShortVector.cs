using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020002BD RID: 701
public class UserDataMetadataShortVector : IDisposable, IEnumerable, IEnumerable<MothershipUserDataMetadataShort>
{
	// Token: 0x06004256 RID: 16982 RVA: 0x0006E256 File Offset: 0x0006C456
	internal UserDataMetadataShortVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004257 RID: 16983 RVA: 0x0006E272 File Offset: 0x0006C472
	internal static HandleRef getCPtr(UserDataMetadataShortVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004258 RID: 16984 RVA: 0x0006E289 File Offset: 0x0006C489
	internal static HandleRef swigRelease(UserDataMetadataShortVector obj)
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

	// Token: 0x06004259 RID: 16985 RVA: 0x0006E2C0 File Offset: 0x0006C4C0
	~UserDataMetadataShortVector()
	{
		this.Dispose(false);
	}

	// Token: 0x0600425A RID: 16986 RVA: 0x0006E2F0 File Offset: 0x0006C4F0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600425B RID: 16987 RVA: 0x0006E300 File Offset: 0x0006C500
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserDataMetadataShortVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600425C RID: 16988 RVA: 0x0006E378 File Offset: 0x0006C578
	public UserDataMetadataShortVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipUserDataMetadataShort x = (MothershipUserDataMetadataShort)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600425D RID: 16989 RVA: 0x0006E3E0 File Offset: 0x0006C5E0
	public UserDataMetadataShortVector(IEnumerable<MothershipUserDataMetadataShort> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipUserDataMetadataShort x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000633 RID: 1587
	// (get) Token: 0x0600425E RID: 16990 RVA: 0x0006E43C File Offset: 0x0006C63C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000634 RID: 1588
	// (get) Token: 0x0600425F RID: 16991 RVA: 0x0006E43F File Offset: 0x0006C63F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000635 RID: 1589
	public MothershipUserDataMetadataShort this[int index]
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

	// Token: 0x06004262 RID: 16994 RVA: 0x0006E485 File Offset: 0x0006C685
	public void Insert(int index, MothershipUserDataMetadataShort value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06004263 RID: 16995 RVA: 0x0006E4AC File Offset: 0x0006C6AC
	public void InsertRange(int index, UserDataMetadataShortVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06004264 RID: 16996 RVA: 0x0006E4D3 File Offset: 0x0006C6D3
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06004265 RID: 16997 RVA: 0x0006E4FC File Offset: 0x0006C6FC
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

	// Token: 0x06004266 RID: 16998 RVA: 0x0006E55C File Offset: 0x0006C75C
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

	// Token: 0x06004267 RID: 16999 RVA: 0x0006E5BC File Offset: 0x0006C7BC
	public void SetRange(int index, UserDataMetadataShortVector values)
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

	// Token: 0x17000636 RID: 1590
	// (get) Token: 0x06004268 RID: 17000 RVA: 0x0006E612 File Offset: 0x0006C812
	// (set) Token: 0x06004269 RID: 17001 RVA: 0x0006E61A File Offset: 0x0006C81A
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

	// Token: 0x17000637 RID: 1591
	// (get) Token: 0x0600426A RID: 17002 RVA: 0x0006E63B File Offset: 0x0006C83B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000638 RID: 1592
	// (get) Token: 0x0600426B RID: 17003 RVA: 0x0006E643 File Offset: 0x0006C843
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000639 RID: 1593
	// (get) Token: 0x0600426C RID: 17004 RVA: 0x0006E64B File Offset: 0x0006C84B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600426D RID: 17005 RVA: 0x0006E64E File Offset: 0x0006C84E
	public void CopyTo(MothershipUserDataMetadataShort[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600426E RID: 17006 RVA: 0x0006E65F File Offset: 0x0006C85F
	public void CopyTo(MothershipUserDataMetadataShort[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600426F RID: 17007 RVA: 0x0006E670 File Offset: 0x0006C870
	public void CopyTo(int index, MothershipUserDataMetadataShort[] array, int arrayIndex, int count)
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

	// Token: 0x06004270 RID: 17008 RVA: 0x0006E734 File Offset: 0x0006C934
	public MothershipUserDataMetadataShort[] ToArray()
	{
		MothershipUserDataMetadataShort[] array = new MothershipUserDataMetadataShort[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06004271 RID: 17009 RVA: 0x0006E755 File Offset: 0x0006C955
	IEnumerator<MothershipUserDataMetadataShort> IEnumerable<MothershipUserDataMetadataShort>.GetEnumerator()
	{
		return new UserDataMetadataShortVector.UserDataMetadataShortVectorEnumerator(this);
	}

	// Token: 0x06004272 RID: 17010 RVA: 0x0006E75D File Offset: 0x0006C95D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new UserDataMetadataShortVector.UserDataMetadataShortVectorEnumerator(this);
	}

	// Token: 0x06004273 RID: 17011 RVA: 0x0006E765 File Offset: 0x0006C965
	public UserDataMetadataShortVector.UserDataMetadataShortVectorEnumerator GetEnumerator()
	{
		return new UserDataMetadataShortVector.UserDataMetadataShortVectorEnumerator(this);
	}

	// Token: 0x06004274 RID: 17012 RVA: 0x0006E76D File Offset: 0x0006C96D
	public UserDataMetadataShortVector() : this(MothershipApiPINVOKE.new_UserDataMetadataShortVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004275 RID: 17013 RVA: 0x0006E788 File Offset: 0x0006C988
	public UserDataMetadataShortVector(UserDataMetadataShortVector other) : this(MothershipApiPINVOKE.new_UserDataMetadataShortVector__SWIG_1(UserDataMetadataShortVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004276 RID: 17014 RVA: 0x0006E7A9 File Offset: 0x0006C9A9
	public void Clear()
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004277 RID: 17015 RVA: 0x0006E7C3 File Offset: 0x0006C9C3
	public void Add(MothershipUserDataMetadataShort x)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector_Add(this.swigCPtr, MothershipUserDataMetadataShort.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004278 RID: 17016 RVA: 0x0006E7E3 File Offset: 0x0006C9E3
	private uint size()
	{
		uint result = MothershipApiPINVOKE.UserDataMetadataShortVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004279 RID: 17017 RVA: 0x0006E7FD File Offset: 0x0006C9FD
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.UserDataMetadataShortVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600427A RID: 17018 RVA: 0x0006E817 File Offset: 0x0006CA17
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.UserDataMetadataShortVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600427B RID: 17019 RVA: 0x0006E831 File Offset: 0x0006CA31
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600427C RID: 17020 RVA: 0x0006E84C File Offset: 0x0006CA4C
	public UserDataMetadataShortVector(int capacity) : this(MothershipApiPINVOKE.new_UserDataMetadataShortVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600427D RID: 17021 RVA: 0x0006E868 File Offset: 0x0006CA68
	private MothershipUserDataMetadataShort getitemcopy(int index)
	{
		MothershipUserDataMetadataShort result = new MothershipUserDataMetadataShort(MothershipApiPINVOKE.UserDataMetadataShortVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600427E RID: 17022 RVA: 0x0006E889 File Offset: 0x0006CA89
	private MothershipUserDataMetadataShort getitem(int index)
	{
		MothershipUserDataMetadataShort result = new MothershipUserDataMetadataShort(MothershipApiPINVOKE.UserDataMetadataShortVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600427F RID: 17023 RVA: 0x0006E8AA File Offset: 0x0006CAAA
	private void setitem(int index, MothershipUserDataMetadataShort val)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector_setitem(this.swigCPtr, index, MothershipUserDataMetadataShort.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004280 RID: 17024 RVA: 0x0006E8CB File Offset: 0x0006CACB
	public void AddRange(UserDataMetadataShortVector values)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector_AddRange(this.swigCPtr, UserDataMetadataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004281 RID: 17025 RVA: 0x0006E8EB File Offset: 0x0006CAEB
	private void _insert(int index, MothershipUserDataMetadataShort x)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector__insert(this.swigCPtr, index, MothershipUserDataMetadataShort.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004282 RID: 17026 RVA: 0x0006E90C File Offset: 0x0006CB0C
	private void _insertRange(int index, UserDataMetadataShortVector values)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector__insertRange(this.swigCPtr, index, UserDataMetadataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004283 RID: 17027 RVA: 0x0006E92D File Offset: 0x0006CB2D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004284 RID: 17028 RVA: 0x0006E948 File Offset: 0x0006CB48
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004285 RID: 17029 RVA: 0x0006E964 File Offset: 0x0006CB64
	public void Reverse()
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004286 RID: 17030 RVA: 0x0006E97E File Offset: 0x0006CB7E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004287 RID: 17031 RVA: 0x0006E99A File Offset: 0x0006CB9A
	private void _setRange(int index, UserDataMetadataShortVector values)
	{
		MothershipApiPINVOKE.UserDataMetadataShortVector__setRange(this.swigCPtr, index, UserDataMetadataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000609 RID: 1545
	private HandleRef swigCPtr;

	// Token: 0x0400060A RID: 1546
	protected bool swigCMemOwn;

	// Token: 0x020003EF RID: 1007
	public sealed class UserDataMetadataShortVectorEnumerator : IEnumerator, IEnumerator<MothershipUserDataMetadataShort>, IDisposable
	{
		// Token: 0x06004938 RID: 18744 RVA: 0x00079FB2 File Offset: 0x000781B2
		public UserDataMetadataShortVectorEnumerator(UserDataMetadataShortVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06004939 RID: 18745 RVA: 0x00079FE0 File Offset: 0x000781E0
		public MothershipUserDataMetadataShort Current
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
				return (MothershipUserDataMetadataShort)this.currentObject;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600493A RID: 18746 RVA: 0x0007A03A File Offset: 0x0007823A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x0007A044 File Offset: 0x00078244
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

		// Token: 0x0600493C RID: 18748 RVA: 0x0007A0A4 File Offset: 0x000782A4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600493D RID: 18749 RVA: 0x0007A0D2 File Offset: 0x000782D2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000777 RID: 1911
		private UserDataMetadataShortVector collectionRef;

		// Token: 0x04000778 RID: 1912
		private int currentIndex;

		// Token: 0x04000779 RID: 1913
		private object currentObject;

		// Token: 0x0400077A RID: 1914
		private int currentSize;
	}
}
