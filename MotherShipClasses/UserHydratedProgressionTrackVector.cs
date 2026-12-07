using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020002C2 RID: 706
public class UserHydratedProgressionTrackVector : IDisposable, IEnumerable, IEnumerable<UserHydratedProgressionTrackResponse>
{
	// Token: 0x0600430E RID: 17166 RVA: 0x0006FDDB File Offset: 0x0006DFDB
	internal UserHydratedProgressionTrackVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600430F RID: 17167 RVA: 0x0006FDF7 File Offset: 0x0006DFF7
	internal static HandleRef getCPtr(UserHydratedProgressionTrackVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004310 RID: 17168 RVA: 0x0006FE0E File Offset: 0x0006E00E
	internal static HandleRef swigRelease(UserHydratedProgressionTrackVector obj)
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

	// Token: 0x06004311 RID: 17169 RVA: 0x0006FE48 File Offset: 0x0006E048
	~UserHydratedProgressionTrackVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06004312 RID: 17170 RVA: 0x0006FE78 File Offset: 0x0006E078
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004313 RID: 17171 RVA: 0x0006FE88 File Offset: 0x0006E088
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserHydratedProgressionTrackVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06004314 RID: 17172 RVA: 0x0006FF00 File Offset: 0x0006E100
	public UserHydratedProgressionTrackVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			UserHydratedProgressionTrackResponse x = (UserHydratedProgressionTrackResponse)obj;
			this.Add(x);
		}
	}

	// Token: 0x06004315 RID: 17173 RVA: 0x0006FF68 File Offset: 0x0006E168
	public UserHydratedProgressionTrackVector(IEnumerable<UserHydratedProgressionTrackResponse> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (UserHydratedProgressionTrackResponse x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000652 RID: 1618
	// (get) Token: 0x06004316 RID: 17174 RVA: 0x0006FFC4 File Offset: 0x0006E1C4
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000653 RID: 1619
	// (get) Token: 0x06004317 RID: 17175 RVA: 0x0006FFC7 File Offset: 0x0006E1C7
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000654 RID: 1620
	public UserHydratedProgressionTrackResponse this[int index]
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

	// Token: 0x0600431A RID: 17178 RVA: 0x0007000D File Offset: 0x0006E20D
	public void Insert(int index, UserHydratedProgressionTrackResponse value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600431B RID: 17179 RVA: 0x00070034 File Offset: 0x0006E234
	public void InsertRange(int index, UserHydratedProgressionTrackVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600431C RID: 17180 RVA: 0x0007005B File Offset: 0x0006E25B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x0600431D RID: 17181 RVA: 0x00070084 File Offset: 0x0006E284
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

	// Token: 0x0600431E RID: 17182 RVA: 0x000700E4 File Offset: 0x0006E2E4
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

	// Token: 0x0600431F RID: 17183 RVA: 0x00070144 File Offset: 0x0006E344
	public void SetRange(int index, UserHydratedProgressionTrackVector values)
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

	// Token: 0x17000655 RID: 1621
	// (get) Token: 0x06004320 RID: 17184 RVA: 0x0007019A File Offset: 0x0006E39A
	// (set) Token: 0x06004321 RID: 17185 RVA: 0x000701A2 File Offset: 0x0006E3A2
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

	// Token: 0x17000656 RID: 1622
	// (get) Token: 0x06004322 RID: 17186 RVA: 0x000701C3 File Offset: 0x0006E3C3
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000657 RID: 1623
	// (get) Token: 0x06004323 RID: 17187 RVA: 0x000701CB File Offset: 0x0006E3CB
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000658 RID: 1624
	// (get) Token: 0x06004324 RID: 17188 RVA: 0x000701D3 File Offset: 0x0006E3D3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004325 RID: 17189 RVA: 0x000701D6 File Offset: 0x0006E3D6
	public void CopyTo(UserHydratedProgressionTrackResponse[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06004326 RID: 17190 RVA: 0x000701E7 File Offset: 0x0006E3E7
	public void CopyTo(UserHydratedProgressionTrackResponse[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06004327 RID: 17191 RVA: 0x000701F8 File Offset: 0x0006E3F8
	public void CopyTo(int index, UserHydratedProgressionTrackResponse[] array, int arrayIndex, int count)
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

	// Token: 0x06004328 RID: 17192 RVA: 0x000702BC File Offset: 0x0006E4BC
	public UserHydratedProgressionTrackResponse[] ToArray()
	{
		UserHydratedProgressionTrackResponse[] array = new UserHydratedProgressionTrackResponse[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06004329 RID: 17193 RVA: 0x000702DD File Offset: 0x0006E4DD
	IEnumerator<UserHydratedProgressionTrackResponse> IEnumerable<UserHydratedProgressionTrackResponse>.GetEnumerator()
	{
		return new UserHydratedProgressionTrackVector.UserHydratedProgressionTrackVectorEnumerator(this);
	}

	// Token: 0x0600432A RID: 17194 RVA: 0x000702E5 File Offset: 0x0006E4E5
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new UserHydratedProgressionTrackVector.UserHydratedProgressionTrackVectorEnumerator(this);
	}

	// Token: 0x0600432B RID: 17195 RVA: 0x000702ED File Offset: 0x0006E4ED
	public UserHydratedProgressionTrackVector.UserHydratedProgressionTrackVectorEnumerator GetEnumerator()
	{
		return new UserHydratedProgressionTrackVector.UserHydratedProgressionTrackVectorEnumerator(this);
	}

	// Token: 0x0600432C RID: 17196 RVA: 0x000702F5 File Offset: 0x0006E4F5
	public UserHydratedProgressionTrackVector() : this(MothershipApiPINVOKE.new_UserHydratedProgressionTrackVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600432D RID: 17197 RVA: 0x00070310 File Offset: 0x0006E510
	public UserHydratedProgressionTrackVector(UserHydratedProgressionTrackVector other) : this(MothershipApiPINVOKE.new_UserHydratedProgressionTrackVector__SWIG_1(UserHydratedProgressionTrackVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600432E RID: 17198 RVA: 0x00070331 File Offset: 0x0006E531
	public void Clear()
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600432F RID: 17199 RVA: 0x0007034B File Offset: 0x0006E54B
	public void Add(UserHydratedProgressionTrackResponse x)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector_Add(this.swigCPtr, UserHydratedProgressionTrackResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004330 RID: 17200 RVA: 0x0007036B File Offset: 0x0006E56B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.UserHydratedProgressionTrackVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004331 RID: 17201 RVA: 0x00070385 File Offset: 0x0006E585
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.UserHydratedProgressionTrackVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004332 RID: 17202 RVA: 0x0007039F File Offset: 0x0006E59F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.UserHydratedProgressionTrackVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004333 RID: 17203 RVA: 0x000703B9 File Offset: 0x0006E5B9
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004334 RID: 17204 RVA: 0x000703D4 File Offset: 0x0006E5D4
	public UserHydratedProgressionTrackVector(int capacity) : this(MothershipApiPINVOKE.new_UserHydratedProgressionTrackVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004335 RID: 17205 RVA: 0x000703F0 File Offset: 0x0006E5F0
	private UserHydratedProgressionTrackResponse getitemcopy(int index)
	{
		UserHydratedProgressionTrackResponse result = new UserHydratedProgressionTrackResponse(MothershipApiPINVOKE.UserHydratedProgressionTrackVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004336 RID: 17206 RVA: 0x00070411 File Offset: 0x0006E611
	private UserHydratedProgressionTrackResponse getitem(int index)
	{
		UserHydratedProgressionTrackResponse result = new UserHydratedProgressionTrackResponse(MothershipApiPINVOKE.UserHydratedProgressionTrackVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004337 RID: 17207 RVA: 0x00070432 File Offset: 0x0006E632
	private void setitem(int index, UserHydratedProgressionTrackResponse val)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector_setitem(this.swigCPtr, index, UserHydratedProgressionTrackResponse.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004338 RID: 17208 RVA: 0x00070453 File Offset: 0x0006E653
	public void AddRange(UserHydratedProgressionTrackVector values)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector_AddRange(this.swigCPtr, UserHydratedProgressionTrackVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004339 RID: 17209 RVA: 0x00070473 File Offset: 0x0006E673
	private void _insert(int index, UserHydratedProgressionTrackResponse x)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector__insert(this.swigCPtr, index, UserHydratedProgressionTrackResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600433A RID: 17210 RVA: 0x00070494 File Offset: 0x0006E694
	private void _insertRange(int index, UserHydratedProgressionTrackVector values)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector__insertRange(this.swigCPtr, index, UserHydratedProgressionTrackVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600433B RID: 17211 RVA: 0x000704B5 File Offset: 0x0006E6B5
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600433C RID: 17212 RVA: 0x000704D0 File Offset: 0x0006E6D0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600433D RID: 17213 RVA: 0x000704EC File Offset: 0x0006E6EC
	public void Reverse()
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600433E RID: 17214 RVA: 0x00070506 File Offset: 0x0006E706
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600433F RID: 17215 RVA: 0x00070522 File Offset: 0x0006E722
	private void _setRange(int index, UserHydratedProgressionTrackVector values)
	{
		MothershipApiPINVOKE.UserHydratedProgressionTrackVector__setRange(this.swigCPtr, index, UserHydratedProgressionTrackVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000611 RID: 1553
	private HandleRef swigCPtr;

	// Token: 0x04000612 RID: 1554
	protected bool swigCMemOwn;

	// Token: 0x020003F2 RID: 1010
	public sealed class UserHydratedProgressionTrackVectorEnumerator : IEnumerator, IEnumerator<UserHydratedProgressionTrackResponse>, IDisposable
	{
		// Token: 0x0600494A RID: 18762 RVA: 0x0007A342 File Offset: 0x00078542
		public UserHydratedProgressionTrackVectorEnumerator(UserHydratedProgressionTrackVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600494B RID: 18763 RVA: 0x0007A370 File Offset: 0x00078570
		public UserHydratedProgressionTrackResponse Current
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
				return (UserHydratedProgressionTrackResponse)this.currentObject;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600494C RID: 18764 RVA: 0x0007A3CA File Offset: 0x000785CA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x0007A3D4 File Offset: 0x000785D4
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

		// Token: 0x0600494E RID: 18766 RVA: 0x0007A434 File Offset: 0x00078634
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600494F RID: 18767 RVA: 0x0007A462 File Offset: 0x00078662
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000783 RID: 1923
		private UserHydratedProgressionTrackVector collectionRef;

		// Token: 0x04000784 RID: 1924
		private int currentIndex;

		// Token: 0x04000785 RID: 1925
		private object currentObject;

		// Token: 0x04000786 RID: 1926
		private int currentSize;
	}
}
