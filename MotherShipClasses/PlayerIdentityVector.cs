using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001E1 RID: 481
public class PlayerIdentityVector : IDisposable, IEnumerable, IEnumerable<MothershipPlayerIdentity>
{
	// Token: 0x0600362E RID: 13870 RVA: 0x0004CD1B File Offset: 0x0004AF1B
	internal PlayerIdentityVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600362F RID: 13871 RVA: 0x0004CD37 File Offset: 0x0004AF37
	internal static HandleRef getCPtr(PlayerIdentityVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003630 RID: 13872 RVA: 0x0004CD4E File Offset: 0x0004AF4E
	internal static HandleRef swigRelease(PlayerIdentityVector obj)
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

	// Token: 0x06003631 RID: 13873 RVA: 0x0004CD88 File Offset: 0x0004AF88
	~PlayerIdentityVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003632 RID: 13874 RVA: 0x0004CDB8 File Offset: 0x0004AFB8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003633 RID: 13875 RVA: 0x0004CDC8 File Offset: 0x0004AFC8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerIdentityVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003634 RID: 13876 RVA: 0x0004CE40 File Offset: 0x0004B040
	public PlayerIdentityVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipPlayerIdentity x = (MothershipPlayerIdentity)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003635 RID: 13877 RVA: 0x0004CEA8 File Offset: 0x0004B0A8
	public PlayerIdentityVector(IEnumerable<MothershipPlayerIdentity> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipPlayerIdentity x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000448 RID: 1096
	// (get) Token: 0x06003636 RID: 13878 RVA: 0x0004CF04 File Offset: 0x0004B104
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000449 RID: 1097
	// (get) Token: 0x06003637 RID: 13879 RVA: 0x0004CF07 File Offset: 0x0004B107
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700044A RID: 1098
	public MothershipPlayerIdentity this[int index]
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

	// Token: 0x0600363A RID: 13882 RVA: 0x0004CF4D File Offset: 0x0004B14D
	public void Insert(int index, MothershipPlayerIdentity value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600363B RID: 13883 RVA: 0x0004CF74 File Offset: 0x0004B174
	public void InsertRange(int index, PlayerIdentityVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600363C RID: 13884 RVA: 0x0004CF9B File Offset: 0x0004B19B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x0600363D RID: 13885 RVA: 0x0004CFC4 File Offset: 0x0004B1C4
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

	// Token: 0x0600363E RID: 13886 RVA: 0x0004D024 File Offset: 0x0004B224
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

	// Token: 0x0600363F RID: 13887 RVA: 0x0004D084 File Offset: 0x0004B284
	public void SetRange(int index, PlayerIdentityVector values)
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

	// Token: 0x1700044B RID: 1099
	// (get) Token: 0x06003640 RID: 13888 RVA: 0x0004D0DA File Offset: 0x0004B2DA
	// (set) Token: 0x06003641 RID: 13889 RVA: 0x0004D0E2 File Offset: 0x0004B2E2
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

	// Token: 0x1700044C RID: 1100
	// (get) Token: 0x06003642 RID: 13890 RVA: 0x0004D103 File Offset: 0x0004B303
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700044D RID: 1101
	// (get) Token: 0x06003643 RID: 13891 RVA: 0x0004D10B File Offset: 0x0004B30B
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700044E RID: 1102
	// (get) Token: 0x06003644 RID: 13892 RVA: 0x0004D113 File Offset: 0x0004B313
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003645 RID: 13893 RVA: 0x0004D116 File Offset: 0x0004B316
	public void CopyTo(MothershipPlayerIdentity[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003646 RID: 13894 RVA: 0x0004D127 File Offset: 0x0004B327
	public void CopyTo(MothershipPlayerIdentity[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003647 RID: 13895 RVA: 0x0004D138 File Offset: 0x0004B338
	public void CopyTo(int index, MothershipPlayerIdentity[] array, int arrayIndex, int count)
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

	// Token: 0x06003648 RID: 13896 RVA: 0x0004D1FC File Offset: 0x0004B3FC
	public MothershipPlayerIdentity[] ToArray()
	{
		MothershipPlayerIdentity[] array = new MothershipPlayerIdentity[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003649 RID: 13897 RVA: 0x0004D21D File Offset: 0x0004B41D
	IEnumerator<MothershipPlayerIdentity> IEnumerable<MothershipPlayerIdentity>.GetEnumerator()
	{
		return new PlayerIdentityVector.PlayerIdentityVectorEnumerator(this);
	}

	// Token: 0x0600364A RID: 13898 RVA: 0x0004D225 File Offset: 0x0004B425
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new PlayerIdentityVector.PlayerIdentityVectorEnumerator(this);
	}

	// Token: 0x0600364B RID: 13899 RVA: 0x0004D22D File Offset: 0x0004B42D
	public PlayerIdentityVector.PlayerIdentityVectorEnumerator GetEnumerator()
	{
		return new PlayerIdentityVector.PlayerIdentityVectorEnumerator(this);
	}

	// Token: 0x0600364C RID: 13900 RVA: 0x0004D235 File Offset: 0x0004B435
	public PlayerIdentityVector() : this(MothershipApiPINVOKE.new_PlayerIdentityVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600364D RID: 13901 RVA: 0x0004D250 File Offset: 0x0004B450
	public PlayerIdentityVector(PlayerIdentityVector other) : this(MothershipApiPINVOKE.new_PlayerIdentityVector__SWIG_1(PlayerIdentityVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600364E RID: 13902 RVA: 0x0004D271 File Offset: 0x0004B471
	public void Clear()
	{
		MothershipApiPINVOKE.PlayerIdentityVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600364F RID: 13903 RVA: 0x0004D28B File Offset: 0x0004B48B
	public void Add(MothershipPlayerIdentity x)
	{
		MothershipApiPINVOKE.PlayerIdentityVector_Add(this.swigCPtr, MothershipPlayerIdentity.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003650 RID: 13904 RVA: 0x0004D2AB File Offset: 0x0004B4AB
	private uint size()
	{
		uint result = MothershipApiPINVOKE.PlayerIdentityVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003651 RID: 13905 RVA: 0x0004D2C5 File Offset: 0x0004B4C5
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.PlayerIdentityVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003652 RID: 13906 RVA: 0x0004D2DF File Offset: 0x0004B4DF
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.PlayerIdentityVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003653 RID: 13907 RVA: 0x0004D2F9 File Offset: 0x0004B4F9
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.PlayerIdentityVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003654 RID: 13908 RVA: 0x0004D314 File Offset: 0x0004B514
	public PlayerIdentityVector(int capacity) : this(MothershipApiPINVOKE.new_PlayerIdentityVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003655 RID: 13909 RVA: 0x0004D330 File Offset: 0x0004B530
	private MothershipPlayerIdentity getitemcopy(int index)
	{
		MothershipPlayerIdentity result = new MothershipPlayerIdentity(MothershipApiPINVOKE.PlayerIdentityVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003656 RID: 13910 RVA: 0x0004D351 File Offset: 0x0004B551
	private MothershipPlayerIdentity getitem(int index)
	{
		MothershipPlayerIdentity result = new MothershipPlayerIdentity(MothershipApiPINVOKE.PlayerIdentityVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003657 RID: 13911 RVA: 0x0004D372 File Offset: 0x0004B572
	private void setitem(int index, MothershipPlayerIdentity val)
	{
		MothershipApiPINVOKE.PlayerIdentityVector_setitem(this.swigCPtr, index, MothershipPlayerIdentity.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003658 RID: 13912 RVA: 0x0004D393 File Offset: 0x0004B593
	public void AddRange(PlayerIdentityVector values)
	{
		MothershipApiPINVOKE.PlayerIdentityVector_AddRange(this.swigCPtr, PlayerIdentityVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003659 RID: 13913 RVA: 0x0004D3B3 File Offset: 0x0004B5B3
	private void _insert(int index, MothershipPlayerIdentity x)
	{
		MothershipApiPINVOKE.PlayerIdentityVector__insert(this.swigCPtr, index, MothershipPlayerIdentity.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600365A RID: 13914 RVA: 0x0004D3D4 File Offset: 0x0004B5D4
	private void _insertRange(int index, PlayerIdentityVector values)
	{
		MothershipApiPINVOKE.PlayerIdentityVector__insertRange(this.swigCPtr, index, PlayerIdentityVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600365B RID: 13915 RVA: 0x0004D3F5 File Offset: 0x0004B5F5
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.PlayerIdentityVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600365C RID: 13916 RVA: 0x0004D410 File Offset: 0x0004B610
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.PlayerIdentityVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600365D RID: 13917 RVA: 0x0004D42C File Offset: 0x0004B62C
	public void Reverse()
	{
		MothershipApiPINVOKE.PlayerIdentityVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600365E RID: 13918 RVA: 0x0004D446 File Offset: 0x0004B646
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.PlayerIdentityVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600365F RID: 13919 RVA: 0x0004D462 File Offset: 0x0004B662
	private void _setRange(int index, PlayerIdentityVector values)
	{
		MothershipApiPINVOKE.PlayerIdentityVector__setRange(this.swigCPtr, index, PlayerIdentityVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000462 RID: 1122
	private HandleRef swigCPtr;

	// Token: 0x04000463 RID: 1123
	protected bool swigCMemOwn;

	// Token: 0x020003A2 RID: 930
	public sealed class PlayerIdentityVectorEnumerator : IEnumerator, IEnumerator<MothershipPlayerIdentity>, IDisposable
	{
		// Token: 0x060047D8 RID: 18392 RVA: 0x00078442 File Offset: 0x00076642
		public PlayerIdentityVectorEnumerator(PlayerIdentityVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060047D9 RID: 18393 RVA: 0x00078470 File Offset: 0x00076670
		public MothershipPlayerIdentity Current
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
				return (MothershipPlayerIdentity)this.currentObject;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060047DA RID: 18394 RVA: 0x000784CA File Offset: 0x000766CA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047DB RID: 18395 RVA: 0x000784D4 File Offset: 0x000766D4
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

		// Token: 0x060047DC RID: 18396 RVA: 0x00078534 File Offset: 0x00076734
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047DD RID: 18397 RVA: 0x00078562 File Offset: 0x00076762
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000718 RID: 1816
		private PlayerIdentityVector collectionRef;

		// Token: 0x04000719 RID: 1817
		private int currentIndex;

		// Token: 0x0400071A RID: 1818
		private object currentObject;

		// Token: 0x0400071B RID: 1819
		private int currentSize;
	}
}
