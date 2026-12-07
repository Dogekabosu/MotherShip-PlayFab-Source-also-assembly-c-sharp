using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001D2 RID: 466
public class MuteDataVector : IDisposable, IEnumerable, IEnumerable<MothershipMuteData>
{
	// Token: 0x0600343F RID: 13375 RVA: 0x00048344 File Offset: 0x00046544
	internal MuteDataVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003440 RID: 13376 RVA: 0x00048360 File Offset: 0x00046560
	internal static HandleRef getCPtr(MuteDataVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003441 RID: 13377 RVA: 0x00048377 File Offset: 0x00046577
	internal static HandleRef swigRelease(MuteDataVector obj)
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

	// Token: 0x06003442 RID: 13378 RVA: 0x000483B0 File Offset: 0x000465B0
	~MuteDataVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003443 RID: 13379 RVA: 0x000483E0 File Offset: 0x000465E0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x000483F0 File Offset: 0x000465F0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MuteDataVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x00048468 File Offset: 0x00046668
	public MuteDataVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipMuteData x = (MothershipMuteData)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x000484D0 File Offset: 0x000466D0
	public MuteDataVector(IEnumerable<MothershipMuteData> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipMuteData x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06003447 RID: 13383 RVA: 0x0004852C File Offset: 0x0004672C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x06003448 RID: 13384 RVA: 0x0004852F File Offset: 0x0004672F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170003F7 RID: 1015
	public MothershipMuteData this[int index]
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

	// Token: 0x0600344B RID: 13387 RVA: 0x00048575 File Offset: 0x00046775
	public void Insert(int index, MothershipMuteData value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600344C RID: 13388 RVA: 0x0004859C File Offset: 0x0004679C
	public void InsertRange(int index, MuteDataVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600344D RID: 13389 RVA: 0x000485C3 File Offset: 0x000467C3
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x0600344E RID: 13390 RVA: 0x000485EC File Offset: 0x000467EC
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

	// Token: 0x0600344F RID: 13391 RVA: 0x0004864C File Offset: 0x0004684C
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

	// Token: 0x06003450 RID: 13392 RVA: 0x000486AC File Offset: 0x000468AC
	public void SetRange(int index, MuteDataVector values)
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

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06003451 RID: 13393 RVA: 0x00048702 File Offset: 0x00046902
	// (set) Token: 0x06003452 RID: 13394 RVA: 0x0004870A File Offset: 0x0004690A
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

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x06003453 RID: 13395 RVA: 0x0004872B File Offset: 0x0004692B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x06003454 RID: 13396 RVA: 0x00048733 File Offset: 0x00046933
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x06003455 RID: 13397 RVA: 0x0004873B File Offset: 0x0004693B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003456 RID: 13398 RVA: 0x0004873E File Offset: 0x0004693E
	public void CopyTo(MothershipMuteData[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003457 RID: 13399 RVA: 0x0004874F File Offset: 0x0004694F
	public void CopyTo(MothershipMuteData[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003458 RID: 13400 RVA: 0x00048760 File Offset: 0x00046960
	public void CopyTo(int index, MothershipMuteData[] array, int arrayIndex, int count)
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

	// Token: 0x06003459 RID: 13401 RVA: 0x00048824 File Offset: 0x00046A24
	public MothershipMuteData[] ToArray()
	{
		MothershipMuteData[] array = new MothershipMuteData[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x0600345A RID: 13402 RVA: 0x00048845 File Offset: 0x00046A45
	IEnumerator<MothershipMuteData> IEnumerable<MothershipMuteData>.GetEnumerator()
	{
		return new MuteDataVector.MuteDataVectorEnumerator(this);
	}

	// Token: 0x0600345B RID: 13403 RVA: 0x0004884D File Offset: 0x00046A4D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new MuteDataVector.MuteDataVectorEnumerator(this);
	}

	// Token: 0x0600345C RID: 13404 RVA: 0x00048855 File Offset: 0x00046A55
	public MuteDataVector.MuteDataVectorEnumerator GetEnumerator()
	{
		return new MuteDataVector.MuteDataVectorEnumerator(this);
	}

	// Token: 0x0600345D RID: 13405 RVA: 0x0004885D File Offset: 0x00046A5D
	public MuteDataVector() : this(MothershipApiPINVOKE.new_MuteDataVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600345E RID: 13406 RVA: 0x00048878 File Offset: 0x00046A78
	public MuteDataVector(MuteDataVector other) : this(MothershipApiPINVOKE.new_MuteDataVector__SWIG_1(MuteDataVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600345F RID: 13407 RVA: 0x00048899 File Offset: 0x00046A99
	public void Clear()
	{
		MothershipApiPINVOKE.MuteDataVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003460 RID: 13408 RVA: 0x000488B3 File Offset: 0x00046AB3
	public void Add(MothershipMuteData x)
	{
		MothershipApiPINVOKE.MuteDataVector_Add(this.swigCPtr, MothershipMuteData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003461 RID: 13409 RVA: 0x000488D3 File Offset: 0x00046AD3
	private uint size()
	{
		uint result = MothershipApiPINVOKE.MuteDataVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003462 RID: 13410 RVA: 0x000488ED File Offset: 0x00046AED
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.MuteDataVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003463 RID: 13411 RVA: 0x00048907 File Offset: 0x00046B07
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.MuteDataVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003464 RID: 13412 RVA: 0x00048921 File Offset: 0x00046B21
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.MuteDataVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003465 RID: 13413 RVA: 0x0004893C File Offset: 0x00046B3C
	public MuteDataVector(int capacity) : this(MothershipApiPINVOKE.new_MuteDataVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003466 RID: 13414 RVA: 0x00048958 File Offset: 0x00046B58
	private MothershipMuteData getitemcopy(int index)
	{
		MothershipMuteData result = new MothershipMuteData(MothershipApiPINVOKE.MuteDataVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003467 RID: 13415 RVA: 0x00048979 File Offset: 0x00046B79
	private MothershipMuteData getitem(int index)
	{
		MothershipMuteData result = new MothershipMuteData(MothershipApiPINVOKE.MuteDataVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003468 RID: 13416 RVA: 0x0004899A File Offset: 0x00046B9A
	private void setitem(int index, MothershipMuteData val)
	{
		MothershipApiPINVOKE.MuteDataVector_setitem(this.swigCPtr, index, MothershipMuteData.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003469 RID: 13417 RVA: 0x000489BB File Offset: 0x00046BBB
	public void AddRange(MuteDataVector values)
	{
		MothershipApiPINVOKE.MuteDataVector_AddRange(this.swigCPtr, MuteDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600346A RID: 13418 RVA: 0x000489DB File Offset: 0x00046BDB
	private void _insert(int index, MothershipMuteData x)
	{
		MothershipApiPINVOKE.MuteDataVector__insert(this.swigCPtr, index, MothershipMuteData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600346B RID: 13419 RVA: 0x000489FC File Offset: 0x00046BFC
	private void _insertRange(int index, MuteDataVector values)
	{
		MothershipApiPINVOKE.MuteDataVector__insertRange(this.swigCPtr, index, MuteDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600346C RID: 13420 RVA: 0x00048A1D File Offset: 0x00046C1D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.MuteDataVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600346D RID: 13421 RVA: 0x00048A38 File Offset: 0x00046C38
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.MuteDataVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600346E RID: 13422 RVA: 0x00048A54 File Offset: 0x00046C54
	public void Reverse()
	{
		MothershipApiPINVOKE.MuteDataVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600346F RID: 13423 RVA: 0x00048A6E File Offset: 0x00046C6E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.MuteDataVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003470 RID: 13424 RVA: 0x00048A8A File Offset: 0x00046C8A
	private void _setRange(int index, MuteDataVector values)
	{
		MothershipApiPINVOKE.MuteDataVector__setRange(this.swigCPtr, index, MuteDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000424 RID: 1060
	private HandleRef swigCPtr;

	// Token: 0x04000425 RID: 1061
	protected bool swigCMemOwn;

	// Token: 0x02000396 RID: 918
	public sealed class MuteDataVectorEnumerator : IEnumerator, IEnumerator<MothershipMuteData>, IDisposable
	{
		// Token: 0x06004798 RID: 18328 RVA: 0x00077A62 File Offset: 0x00075C62
		public MuteDataVectorEnumerator(MuteDataVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06004799 RID: 18329 RVA: 0x00077A90 File Offset: 0x00075C90
		public MothershipMuteData Current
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
				return (MothershipMuteData)this.currentObject;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600479A RID: 18330 RVA: 0x00077AEA File Offset: 0x00075CEA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x00077AF4 File Offset: 0x00075CF4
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

		// Token: 0x0600479C RID: 18332 RVA: 0x00077B54 File Offset: 0x00075D54
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600479D RID: 18333 RVA: 0x00077B82 File Offset: 0x00075D82
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006F6 RID: 1782
		private MuteDataVector collectionRef;

		// Token: 0x040006F7 RID: 1783
		private int currentIndex;

		// Token: 0x040006F8 RID: 1784
		private object currentObject;

		// Token: 0x040006F9 RID: 1785
		private int currentSize;
	}
}
