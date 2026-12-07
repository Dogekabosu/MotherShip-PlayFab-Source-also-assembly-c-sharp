using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020002C0 RID: 704
public class UserHydratedNodeVector : IDisposable, IEnumerable, IEnumerable<UserHydratedNodeDefinition>
{
	// Token: 0x060042C3 RID: 17091 RVA: 0x0006F2B8 File Offset: 0x0006D4B8
	internal UserHydratedNodeVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060042C4 RID: 17092 RVA: 0x0006F2D4 File Offset: 0x0006D4D4
	internal static HandleRef getCPtr(UserHydratedNodeVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060042C5 RID: 17093 RVA: 0x0006F2EB File Offset: 0x0006D4EB
	internal static HandleRef swigRelease(UserHydratedNodeVector obj)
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

	// Token: 0x060042C6 RID: 17094 RVA: 0x0006F324 File Offset: 0x0006D524
	~UserHydratedNodeVector()
	{
		this.Dispose(false);
	}

	// Token: 0x060042C7 RID: 17095 RVA: 0x0006F354 File Offset: 0x0006D554
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060042C8 RID: 17096 RVA: 0x0006F364 File Offset: 0x0006D564
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserHydratedNodeVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060042C9 RID: 17097 RVA: 0x0006F3DC File Offset: 0x0006D5DC
	public UserHydratedNodeVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			UserHydratedNodeDefinition x = (UserHydratedNodeDefinition)obj;
			this.Add(x);
		}
	}

	// Token: 0x060042CA RID: 17098 RVA: 0x0006F444 File Offset: 0x0006D644
	public UserHydratedNodeVector(IEnumerable<UserHydratedNodeDefinition> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (UserHydratedNodeDefinition x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000642 RID: 1602
	// (get) Token: 0x060042CB RID: 17099 RVA: 0x0006F4A0 File Offset: 0x0006D6A0
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000643 RID: 1603
	// (get) Token: 0x060042CC RID: 17100 RVA: 0x0006F4A3 File Offset: 0x0006D6A3
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000644 RID: 1604
	public UserHydratedNodeDefinition this[int index]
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

	// Token: 0x060042CF RID: 17103 RVA: 0x0006F4E9 File Offset: 0x0006D6E9
	public void Insert(int index, UserHydratedNodeDefinition value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060042D0 RID: 17104 RVA: 0x0006F510 File Offset: 0x0006D710
	public void InsertRange(int index, UserHydratedNodeVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060042D1 RID: 17105 RVA: 0x0006F537 File Offset: 0x0006D737
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060042D2 RID: 17106 RVA: 0x0006F560 File Offset: 0x0006D760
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

	// Token: 0x060042D3 RID: 17107 RVA: 0x0006F5C0 File Offset: 0x0006D7C0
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

	// Token: 0x060042D4 RID: 17108 RVA: 0x0006F620 File Offset: 0x0006D820
	public void SetRange(int index, UserHydratedNodeVector values)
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

	// Token: 0x17000645 RID: 1605
	// (get) Token: 0x060042D5 RID: 17109 RVA: 0x0006F676 File Offset: 0x0006D876
	// (set) Token: 0x060042D6 RID: 17110 RVA: 0x0006F67E File Offset: 0x0006D87E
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

	// Token: 0x17000646 RID: 1606
	// (get) Token: 0x060042D7 RID: 17111 RVA: 0x0006F69F File Offset: 0x0006D89F
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000647 RID: 1607
	// (get) Token: 0x060042D8 RID: 17112 RVA: 0x0006F6A7 File Offset: 0x0006D8A7
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000648 RID: 1608
	// (get) Token: 0x060042D9 RID: 17113 RVA: 0x0006F6AF File Offset: 0x0006D8AF
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060042DA RID: 17114 RVA: 0x0006F6B2 File Offset: 0x0006D8B2
	public void CopyTo(UserHydratedNodeDefinition[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060042DB RID: 17115 RVA: 0x0006F6C3 File Offset: 0x0006D8C3
	public void CopyTo(UserHydratedNodeDefinition[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060042DC RID: 17116 RVA: 0x0006F6D4 File Offset: 0x0006D8D4
	public void CopyTo(int index, UserHydratedNodeDefinition[] array, int arrayIndex, int count)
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

	// Token: 0x060042DD RID: 17117 RVA: 0x0006F798 File Offset: 0x0006D998
	public UserHydratedNodeDefinition[] ToArray()
	{
		UserHydratedNodeDefinition[] array = new UserHydratedNodeDefinition[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060042DE RID: 17118 RVA: 0x0006F7B9 File Offset: 0x0006D9B9
	IEnumerator<UserHydratedNodeDefinition> IEnumerable<UserHydratedNodeDefinition>.GetEnumerator()
	{
		return new UserHydratedNodeVector.UserHydratedNodeVectorEnumerator(this);
	}

	// Token: 0x060042DF RID: 17119 RVA: 0x0006F7C1 File Offset: 0x0006D9C1
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new UserHydratedNodeVector.UserHydratedNodeVectorEnumerator(this);
	}

	// Token: 0x060042E0 RID: 17120 RVA: 0x0006F7C9 File Offset: 0x0006D9C9
	public UserHydratedNodeVector.UserHydratedNodeVectorEnumerator GetEnumerator()
	{
		return new UserHydratedNodeVector.UserHydratedNodeVectorEnumerator(this);
	}

	// Token: 0x060042E1 RID: 17121 RVA: 0x0006F7D1 File Offset: 0x0006D9D1
	public UserHydratedNodeVector() : this(MothershipApiPINVOKE.new_UserHydratedNodeVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042E2 RID: 17122 RVA: 0x0006F7EC File Offset: 0x0006D9EC
	public UserHydratedNodeVector(UserHydratedNodeVector other) : this(MothershipApiPINVOKE.new_UserHydratedNodeVector__SWIG_1(UserHydratedNodeVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042E3 RID: 17123 RVA: 0x0006F80D File Offset: 0x0006DA0D
	public void Clear()
	{
		MothershipApiPINVOKE.UserHydratedNodeVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042E4 RID: 17124 RVA: 0x0006F827 File Offset: 0x0006DA27
	public void Add(UserHydratedNodeDefinition x)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector_Add(this.swigCPtr, UserHydratedNodeDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042E5 RID: 17125 RVA: 0x0006F847 File Offset: 0x0006DA47
	private uint size()
	{
		uint result = MothershipApiPINVOKE.UserHydratedNodeVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042E6 RID: 17126 RVA: 0x0006F861 File Offset: 0x0006DA61
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.UserHydratedNodeVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042E7 RID: 17127 RVA: 0x0006F87B File Offset: 0x0006DA7B
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.UserHydratedNodeVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042E8 RID: 17128 RVA: 0x0006F895 File Offset: 0x0006DA95
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042E9 RID: 17129 RVA: 0x0006F8B0 File Offset: 0x0006DAB0
	public UserHydratedNodeVector(int capacity) : this(MothershipApiPINVOKE.new_UserHydratedNodeVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042EA RID: 17130 RVA: 0x0006F8CC File Offset: 0x0006DACC
	private UserHydratedNodeDefinition getitemcopy(int index)
	{
		UserHydratedNodeDefinition result = new UserHydratedNodeDefinition(MothershipApiPINVOKE.UserHydratedNodeVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042EB RID: 17131 RVA: 0x0006F8ED File Offset: 0x0006DAED
	private UserHydratedNodeDefinition getitem(int index)
	{
		UserHydratedNodeDefinition result = new UserHydratedNodeDefinition(MothershipApiPINVOKE.UserHydratedNodeVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060042EC RID: 17132 RVA: 0x0006F90E File Offset: 0x0006DB0E
	private void setitem(int index, UserHydratedNodeDefinition val)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector_setitem(this.swigCPtr, index, UserHydratedNodeDefinition.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042ED RID: 17133 RVA: 0x0006F92F File Offset: 0x0006DB2F
	public void AddRange(UserHydratedNodeVector values)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector_AddRange(this.swigCPtr, UserHydratedNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042EE RID: 17134 RVA: 0x0006F94F File Offset: 0x0006DB4F
	private void _insert(int index, UserHydratedNodeDefinition x)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector__insert(this.swigCPtr, index, UserHydratedNodeDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042EF RID: 17135 RVA: 0x0006F970 File Offset: 0x0006DB70
	private void _insertRange(int index, UserHydratedNodeVector values)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector__insertRange(this.swigCPtr, index, UserHydratedNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042F0 RID: 17136 RVA: 0x0006F991 File Offset: 0x0006DB91
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042F1 RID: 17137 RVA: 0x0006F9AC File Offset: 0x0006DBAC
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042F2 RID: 17138 RVA: 0x0006F9C8 File Offset: 0x0006DBC8
	public void Reverse()
	{
		MothershipApiPINVOKE.UserHydratedNodeVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042F3 RID: 17139 RVA: 0x0006F9E2 File Offset: 0x0006DBE2
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060042F4 RID: 17140 RVA: 0x0006F9FE File Offset: 0x0006DBFE
	private void _setRange(int index, UserHydratedNodeVector values)
	{
		MothershipApiPINVOKE.UserHydratedNodeVector__setRange(this.swigCPtr, index, UserHydratedNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400060E RID: 1550
	private HandleRef swigCPtr;

	// Token: 0x0400060F RID: 1551
	protected bool swigCMemOwn;

	// Token: 0x020003F1 RID: 1009
	public sealed class UserHydratedNodeVectorEnumerator : IEnumerator, IEnumerator<UserHydratedNodeDefinition>, IDisposable
	{
		// Token: 0x06004944 RID: 18756 RVA: 0x0007A212 File Offset: 0x00078412
		public UserHydratedNodeVectorEnumerator(UserHydratedNodeVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06004945 RID: 18757 RVA: 0x0007A240 File Offset: 0x00078440
		public UserHydratedNodeDefinition Current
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
				return (UserHydratedNodeDefinition)this.currentObject;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06004946 RID: 18758 RVA: 0x0007A29A File Offset: 0x0007849A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004947 RID: 18759 RVA: 0x0007A2A4 File Offset: 0x000784A4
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

		// Token: 0x06004948 RID: 18760 RVA: 0x0007A304 File Offset: 0x00078504
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x0007A332 File Offset: 0x00078532
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400077F RID: 1919
		private UserHydratedNodeVector collectionRef;

		// Token: 0x04000780 RID: 1920
		private int currentIndex;

		// Token: 0x04000781 RID: 1921
		private object currentObject;

		// Token: 0x04000782 RID: 1922
		private int currentSize;
	}
}
