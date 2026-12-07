using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020002C6 RID: 710
public class UserLedgerEntryVector : IDisposable, IEnumerable, IEnumerable<MothershipUserLedgerEntry>
{
	// Token: 0x060043A5 RID: 17317 RVA: 0x0007146F File Offset: 0x0006F66F
	internal UserLedgerEntryVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060043A6 RID: 17318 RVA: 0x0007148B File Offset: 0x0006F68B
	internal static HandleRef getCPtr(UserLedgerEntryVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060043A7 RID: 17319 RVA: 0x000714A2 File Offset: 0x0006F6A2
	internal static HandleRef swigRelease(UserLedgerEntryVector obj)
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

	// Token: 0x060043A8 RID: 17320 RVA: 0x000714DC File Offset: 0x0006F6DC
	~UserLedgerEntryVector()
	{
		this.Dispose(false);
	}

	// Token: 0x060043A9 RID: 17321 RVA: 0x0007150C File Offset: 0x0006F70C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060043AA RID: 17322 RVA: 0x0007151C File Offset: 0x0006F71C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UserLedgerEntryVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060043AB RID: 17323 RVA: 0x00071594 File Offset: 0x0006F794
	public UserLedgerEntryVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipUserLedgerEntry x = (MothershipUserLedgerEntry)obj;
			this.Add(x);
		}
	}

	// Token: 0x060043AC RID: 17324 RVA: 0x000715FC File Offset: 0x0006F7FC
	public UserLedgerEntryVector(IEnumerable<MothershipUserLedgerEntry> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipUserLedgerEntry x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700066A RID: 1642
	// (get) Token: 0x060043AD RID: 17325 RVA: 0x00071658 File Offset: 0x0006F858
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700066B RID: 1643
	// (get) Token: 0x060043AE RID: 17326 RVA: 0x0007165B File Offset: 0x0006F85B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700066C RID: 1644
	public MothershipUserLedgerEntry this[int index]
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

	// Token: 0x060043B1 RID: 17329 RVA: 0x000716A1 File Offset: 0x0006F8A1
	public void Insert(int index, MothershipUserLedgerEntry value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x000716C8 File Offset: 0x0006F8C8
	public void InsertRange(int index, UserLedgerEntryVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060043B3 RID: 17331 RVA: 0x000716EF File Offset: 0x0006F8EF
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060043B4 RID: 17332 RVA: 0x00071718 File Offset: 0x0006F918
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

	// Token: 0x060043B5 RID: 17333 RVA: 0x00071778 File Offset: 0x0006F978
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

	// Token: 0x060043B6 RID: 17334 RVA: 0x000717D8 File Offset: 0x0006F9D8
	public void SetRange(int index, UserLedgerEntryVector values)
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

	// Token: 0x1700066D RID: 1645
	// (get) Token: 0x060043B7 RID: 17335 RVA: 0x0007182E File Offset: 0x0006FA2E
	// (set) Token: 0x060043B8 RID: 17336 RVA: 0x00071836 File Offset: 0x0006FA36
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

	// Token: 0x1700066E RID: 1646
	// (get) Token: 0x060043B9 RID: 17337 RVA: 0x00071857 File Offset: 0x0006FA57
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700066F RID: 1647
	// (get) Token: 0x060043BA RID: 17338 RVA: 0x0007185F File Offset: 0x0006FA5F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000670 RID: 1648
	// (get) Token: 0x060043BB RID: 17339 RVA: 0x00071867 File Offset: 0x0006FA67
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060043BC RID: 17340 RVA: 0x0007186A File Offset: 0x0006FA6A
	public void CopyTo(MothershipUserLedgerEntry[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060043BD RID: 17341 RVA: 0x0007187B File Offset: 0x0006FA7B
	public void CopyTo(MothershipUserLedgerEntry[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060043BE RID: 17342 RVA: 0x0007188C File Offset: 0x0006FA8C
	public void CopyTo(int index, MothershipUserLedgerEntry[] array, int arrayIndex, int count)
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

	// Token: 0x060043BF RID: 17343 RVA: 0x00071950 File Offset: 0x0006FB50
	public MothershipUserLedgerEntry[] ToArray()
	{
		MothershipUserLedgerEntry[] array = new MothershipUserLedgerEntry[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060043C0 RID: 17344 RVA: 0x00071971 File Offset: 0x0006FB71
	IEnumerator<MothershipUserLedgerEntry> IEnumerable<MothershipUserLedgerEntry>.GetEnumerator()
	{
		return new UserLedgerEntryVector.UserLedgerEntryVectorEnumerator(this);
	}

	// Token: 0x060043C1 RID: 17345 RVA: 0x00071979 File Offset: 0x0006FB79
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new UserLedgerEntryVector.UserLedgerEntryVectorEnumerator(this);
	}

	// Token: 0x060043C2 RID: 17346 RVA: 0x00071981 File Offset: 0x0006FB81
	public UserLedgerEntryVector.UserLedgerEntryVectorEnumerator GetEnumerator()
	{
		return new UserLedgerEntryVector.UserLedgerEntryVectorEnumerator(this);
	}

	// Token: 0x060043C3 RID: 17347 RVA: 0x00071989 File Offset: 0x0006FB89
	public UserLedgerEntryVector() : this(MothershipApiPINVOKE.new_UserLedgerEntryVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043C4 RID: 17348 RVA: 0x000719A4 File Offset: 0x0006FBA4
	public UserLedgerEntryVector(UserLedgerEntryVector other) : this(MothershipApiPINVOKE.new_UserLedgerEntryVector__SWIG_1(UserLedgerEntryVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043C5 RID: 17349 RVA: 0x000719C5 File Offset: 0x0006FBC5
	public void Clear()
	{
		MothershipApiPINVOKE.UserLedgerEntryVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043C6 RID: 17350 RVA: 0x000719DF File Offset: 0x0006FBDF
	public void Add(MothershipUserLedgerEntry x)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector_Add(this.swigCPtr, MothershipUserLedgerEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043C7 RID: 17351 RVA: 0x000719FF File Offset: 0x0006FBFF
	private uint size()
	{
		uint result = MothershipApiPINVOKE.UserLedgerEntryVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043C8 RID: 17352 RVA: 0x00071A19 File Offset: 0x0006FC19
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.UserLedgerEntryVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043C9 RID: 17353 RVA: 0x00071A33 File Offset: 0x0006FC33
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.UserLedgerEntryVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043CA RID: 17354 RVA: 0x00071A4D File Offset: 0x0006FC4D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043CB RID: 17355 RVA: 0x00071A68 File Offset: 0x0006FC68
	public UserLedgerEntryVector(int capacity) : this(MothershipApiPINVOKE.new_UserLedgerEntryVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043CC RID: 17356 RVA: 0x00071A84 File Offset: 0x0006FC84
	private MothershipUserLedgerEntry getitemcopy(int index)
	{
		MothershipUserLedgerEntry result = new MothershipUserLedgerEntry(MothershipApiPINVOKE.UserLedgerEntryVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043CD RID: 17357 RVA: 0x00071AA5 File Offset: 0x0006FCA5
	private MothershipUserLedgerEntry getitem(int index)
	{
		MothershipUserLedgerEntry result = new MothershipUserLedgerEntry(MothershipApiPINVOKE.UserLedgerEntryVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043CE RID: 17358 RVA: 0x00071AC6 File Offset: 0x0006FCC6
	private void setitem(int index, MothershipUserLedgerEntry val)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector_setitem(this.swigCPtr, index, MothershipUserLedgerEntry.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043CF RID: 17359 RVA: 0x00071AE7 File Offset: 0x0006FCE7
	public void AddRange(UserLedgerEntryVector values)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector_AddRange(this.swigCPtr, UserLedgerEntryVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043D0 RID: 17360 RVA: 0x00071B07 File Offset: 0x0006FD07
	private void _insert(int index, MothershipUserLedgerEntry x)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector__insert(this.swigCPtr, index, MothershipUserLedgerEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043D1 RID: 17361 RVA: 0x00071B28 File Offset: 0x0006FD28
	private void _insertRange(int index, UserLedgerEntryVector values)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector__insertRange(this.swigCPtr, index, UserLedgerEntryVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043D2 RID: 17362 RVA: 0x00071B49 File Offset: 0x0006FD49
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043D3 RID: 17363 RVA: 0x00071B64 File Offset: 0x0006FD64
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043D4 RID: 17364 RVA: 0x00071B80 File Offset: 0x0006FD80
	public void Reverse()
	{
		MothershipApiPINVOKE.UserLedgerEntryVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043D5 RID: 17365 RVA: 0x00071B9A File Offset: 0x0006FD9A
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043D6 RID: 17366 RVA: 0x00071BB6 File Offset: 0x0006FDB6
	private void _setRange(int index, UserLedgerEntryVector values)
	{
		MothershipApiPINVOKE.UserLedgerEntryVector__setRange(this.swigCPtr, index, UserLedgerEntryVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000618 RID: 1560
	private HandleRef swigCPtr;

	// Token: 0x04000619 RID: 1561
	protected bool swigCMemOwn;

	// Token: 0x020003F5 RID: 1013
	public sealed class UserLedgerEntryVectorEnumerator : IEnumerator, IEnumerator<MothershipUserLedgerEntry>, IDisposable
	{
		// Token: 0x0600495C RID: 18780 RVA: 0x0007A702 File Offset: 0x00078902
		public UserLedgerEntryVectorEnumerator(UserLedgerEntryVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x0600495D RID: 18781 RVA: 0x0007A730 File Offset: 0x00078930
		public MothershipUserLedgerEntry Current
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
				return (MothershipUserLedgerEntry)this.currentObject;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x0600495E RID: 18782 RVA: 0x0007A78A File Offset: 0x0007898A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600495F RID: 18783 RVA: 0x0007A794 File Offset: 0x00078994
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

		// Token: 0x06004960 RID: 18784 RVA: 0x0007A7F4 File Offset: 0x000789F4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004961 RID: 18785 RVA: 0x0007A822 File Offset: 0x00078A22
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000790 RID: 1936
		private UserLedgerEntryVector collectionRef;

		// Token: 0x04000791 RID: 1937
		private int currentIndex;

		// Token: 0x04000792 RID: 1938
		private object currentObject;

		// Token: 0x04000793 RID: 1939
		private int currentSize;
	}
}
