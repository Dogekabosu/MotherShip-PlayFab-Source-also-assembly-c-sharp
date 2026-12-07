using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020002C4 RID: 708
public class UserHydratedProgressionTreeVector : IDisposable, IEnumerable, IEnumerable<UserHydratedProgressionTreeResponse>
{
	// Token: 0x06004351 RID: 17233 RVA: 0x0007082D File Offset: 0x0006EA2D
	internal UserHydratedProgressionTreeVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004352 RID: 17234 RVA: 0x00070849 File Offset: 0x0006EA49
	internal static HandleRef getCPtr(UserHydratedProgressionTreeVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004353 RID: 17235 RVA: 0x00070860 File Offset: 0x0006EA60
	internal static HandleRef swigRelease(UserHydratedProgressionTreeVector obj)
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

	// Token: 0x06004354 RID: 17236 RVA: 0x00070898 File Offset: 0x0006EA98
	~UserHydratedProgressionTreeVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06004355 RID: 17237 RVA: 0x000708C8 File Offset: 0x0006EAC8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004356 RID: 17238 RVA: 0x000708D8 File Offset: 0x0006EAD8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserHydratedProgressionTreeVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06004357 RID: 17239 RVA: 0x00070950 File Offset: 0x0006EB50
	public UserHydratedProgressionTreeVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			UserHydratedProgressionTreeResponse x = (UserHydratedProgressionTreeResponse)obj;
			this.Add(x);
		}
	}

	// Token: 0x06004358 RID: 17240 RVA: 0x000709B8 File Offset: 0x0006EBB8
	public UserHydratedProgressionTreeVector(IEnumerable<UserHydratedProgressionTreeResponse> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (UserHydratedProgressionTreeResponse x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700065E RID: 1630
	// (get) Token: 0x06004359 RID: 17241 RVA: 0x00070A14 File Offset: 0x0006EC14
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700065F RID: 1631
	// (get) Token: 0x0600435A RID: 17242 RVA: 0x00070A17 File Offset: 0x0006EC17
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000660 RID: 1632
	public UserHydratedProgressionTreeResponse this[int index]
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

	// Token: 0x0600435D RID: 17245 RVA: 0x00070A5D File Offset: 0x0006EC5D
	public void Insert(int index, UserHydratedProgressionTreeResponse value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600435E RID: 17246 RVA: 0x00070A84 File Offset: 0x0006EC84
	public void InsertRange(int index, UserHydratedProgressionTreeVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600435F RID: 17247 RVA: 0x00070AAB File Offset: 0x0006ECAB
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06004360 RID: 17248 RVA: 0x00070AD4 File Offset: 0x0006ECD4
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

	// Token: 0x06004361 RID: 17249 RVA: 0x00070B34 File Offset: 0x0006ED34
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

	// Token: 0x06004362 RID: 17250 RVA: 0x00070B94 File Offset: 0x0006ED94
	public void SetRange(int index, UserHydratedProgressionTreeVector values)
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

	// Token: 0x17000661 RID: 1633
	// (get) Token: 0x06004363 RID: 17251 RVA: 0x00070BEA File Offset: 0x0006EDEA
	// (set) Token: 0x06004364 RID: 17252 RVA: 0x00070BF2 File Offset: 0x0006EDF2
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

	// Token: 0x17000662 RID: 1634
	// (get) Token: 0x06004365 RID: 17253 RVA: 0x00070C13 File Offset: 0x0006EE13
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000663 RID: 1635
	// (get) Token: 0x06004366 RID: 17254 RVA: 0x00070C1B File Offset: 0x0006EE1B
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000664 RID: 1636
	// (get) Token: 0x06004367 RID: 17255 RVA: 0x00070C23 File Offset: 0x0006EE23
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004368 RID: 17256 RVA: 0x00070C26 File Offset: 0x0006EE26
	public void CopyTo(UserHydratedProgressionTreeResponse[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06004369 RID: 17257 RVA: 0x00070C37 File Offset: 0x0006EE37
	public void CopyTo(UserHydratedProgressionTreeResponse[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600436A RID: 17258 RVA: 0x00070C48 File Offset: 0x0006EE48
	public void CopyTo(int index, UserHydratedProgressionTreeResponse[] array, int arrayIndex, int count)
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

	// Token: 0x0600436B RID: 17259 RVA: 0x00070D0C File Offset: 0x0006EF0C
	public UserHydratedProgressionTreeResponse[] ToArray()
	{
		UserHydratedProgressionTreeResponse[] array = new UserHydratedProgressionTreeResponse[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x0600436C RID: 17260 RVA: 0x00070D2D File Offset: 0x0006EF2D
	IEnumerator<UserHydratedProgressionTreeResponse> IEnumerable<UserHydratedProgressionTreeResponse>.GetEnumerator()
	{
		return new UserHydratedProgressionTreeVector.UserHydratedProgressionTreeVectorEnumerator(this);
	}

	// Token: 0x0600436D RID: 17261 RVA: 0x00070D35 File Offset: 0x0006EF35
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new UserHydratedProgressionTreeVector.UserHydratedProgressionTreeVectorEnumerator(this);
	}

	// Token: 0x0600436E RID: 17262 RVA: 0x00070D3D File Offset: 0x0006EF3D
	public UserHydratedProgressionTreeVector.UserHydratedProgressionTreeVectorEnumerator GetEnumerator()
	{
		return new UserHydratedProgressionTreeVector.UserHydratedProgressionTreeVectorEnumerator(this);
	}

	// Token: 0x0600436F RID: 17263 RVA: 0x00070D45 File Offset: 0x0006EF45
	public UserHydratedProgressionTreeVector() : this(MothershipApiPINVOKE.new_UserHydratedProgressionTreeVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004370 RID: 17264 RVA: 0x00070D60 File Offset: 0x0006EF60
	public UserHydratedProgressionTreeVector(UserHydratedProgressionTreeVector other) : this(MothershipApiPINVOKE.new_UserHydratedProgressionTreeVector__SWIG_1(UserHydratedProgressionTreeVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004371 RID: 17265 RVA: 0x00070D81 File Offset: 0x0006EF81
	public void Clear()
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004372 RID: 17266 RVA: 0x00070D9B File Offset: 0x0006EF9B
	public void Add(UserHydratedProgressionTreeResponse x)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector_Add(this.swigCPtr, UserHydratedProgressionTreeResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004373 RID: 17267 RVA: 0x00070DBB File Offset: 0x0006EFBB
	private uint size()
	{
		uint result = MothershipApiPINVOKE.UserHydratedProgressionTreeVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004374 RID: 17268 RVA: 0x00070DD5 File Offset: 0x0006EFD5
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.UserHydratedProgressionTreeVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004375 RID: 17269 RVA: 0x00070DEF File Offset: 0x0006EFEF
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.UserHydratedProgressionTreeVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004376 RID: 17270 RVA: 0x00070E09 File Offset: 0x0006F009
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004377 RID: 17271 RVA: 0x00070E24 File Offset: 0x0006F024
	public UserHydratedProgressionTreeVector(int capacity) : this(MothershipApiPINVOKE.new_UserHydratedProgressionTreeVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004378 RID: 17272 RVA: 0x00070E40 File Offset: 0x0006F040
	private UserHydratedProgressionTreeResponse getitemcopy(int index)
	{
		UserHydratedProgressionTreeResponse result = new UserHydratedProgressionTreeResponse(MothershipApiPINVOKE.UserHydratedProgressionTreeVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004379 RID: 17273 RVA: 0x00070E61 File Offset: 0x0006F061
	private UserHydratedProgressionTreeResponse getitem(int index)
	{
		UserHydratedProgressionTreeResponse result = new UserHydratedProgressionTreeResponse(MothershipApiPINVOKE.UserHydratedProgressionTreeVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600437A RID: 17274 RVA: 0x00070E82 File Offset: 0x0006F082
	private void setitem(int index, UserHydratedProgressionTreeResponse val)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector_setitem(this.swigCPtr, index, UserHydratedProgressionTreeResponse.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600437B RID: 17275 RVA: 0x00070EA3 File Offset: 0x0006F0A3
	public void AddRange(UserHydratedProgressionTreeVector values)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector_AddRange(this.swigCPtr, UserHydratedProgressionTreeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600437C RID: 17276 RVA: 0x00070EC3 File Offset: 0x0006F0C3
	private void _insert(int index, UserHydratedProgressionTreeResponse x)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector__insert(this.swigCPtr, index, UserHydratedProgressionTreeResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600437D RID: 17277 RVA: 0x00070EE4 File Offset: 0x0006F0E4
	private void _insertRange(int index, UserHydratedProgressionTreeVector values)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector__insertRange(this.swigCPtr, index, UserHydratedProgressionTreeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600437E RID: 17278 RVA: 0x00070F05 File Offset: 0x0006F105
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600437F RID: 17279 RVA: 0x00070F20 File Offset: 0x0006F120
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004380 RID: 17280 RVA: 0x00070F3C File Offset: 0x0006F13C
	public void Reverse()
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004381 RID: 17281 RVA: 0x00070F56 File Offset: 0x0006F156
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004382 RID: 17282 RVA: 0x00070F72 File Offset: 0x0006F172
	private void _setRange(int index, UserHydratedProgressionTreeVector values)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTreeVector__setRange(this.swigCPtr, index, UserHydratedProgressionTreeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000614 RID: 1556
	private HandleRef swigCPtr;

	// Token: 0x04000615 RID: 1557
	protected bool swigCMemOwn;

	// Token: 0x020003F3 RID: 1011
	public sealed class UserHydratedProgressionTreeVectorEnumerator : IEnumerator, IEnumerator<UserHydratedProgressionTreeResponse>, IDisposable
	{
		// Token: 0x06004950 RID: 18768 RVA: 0x0007A472 File Offset: 0x00078672
		public UserHydratedProgressionTreeVectorEnumerator(UserHydratedProgressionTreeVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06004951 RID: 18769 RVA: 0x0007A4A0 File Offset: 0x000786A0
		public UserHydratedProgressionTreeResponse Current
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
				return (UserHydratedProgressionTreeResponse)this.currentObject;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06004952 RID: 18770 RVA: 0x0007A4FA File Offset: 0x000786FA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x0007A504 File Offset: 0x00078704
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

		// Token: 0x06004954 RID: 18772 RVA: 0x0007A564 File Offset: 0x00078764
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004955 RID: 18773 RVA: 0x0007A592 File Offset: 0x00078792
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000787 RID: 1927
		private UserHydratedProgressionTreeVector collectionRef;

		// Token: 0x04000788 RID: 1928
		private int currentIndex;

		// Token: 0x04000789 RID: 1929
		private object currentObject;

		// Token: 0x0400078A RID: 1930
		private int currentSize;
	}
}
