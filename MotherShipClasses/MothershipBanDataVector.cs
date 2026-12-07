using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200018C RID: 396
public class MothershipBanDataVector : IDisposable, IEnumerable, IEnumerable<MothershipBanData>
{
	// Token: 0x06002F2F RID: 12079 RVA: 0x0003C5BC File Offset: 0x0003A7BC
	internal MothershipBanDataVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002F30 RID: 12080 RVA: 0x0003C5D8 File Offset: 0x0003A7D8
	internal static HandleRef getCPtr(MothershipBanDataVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002F31 RID: 12081 RVA: 0x0003C5EF File Offset: 0x0003A7EF
	internal static HandleRef swigRelease(MothershipBanDataVector obj)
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

	// Token: 0x06002F32 RID: 12082 RVA: 0x0003C628 File Offset: 0x0003A828
	~MothershipBanDataVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06002F33 RID: 12083 RVA: 0x0003C658 File Offset: 0x0003A858
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06002F34 RID: 12084 RVA: 0x0003C668 File Offset: 0x0003A868
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipBanDataVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06002F35 RID: 12085 RVA: 0x0003C6E0 File Offset: 0x0003A8E0
	public MothershipBanDataVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipBanData x = (MothershipBanData)obj;
			this.Add(x);
		}
	}

	// Token: 0x06002F36 RID: 12086 RVA: 0x0003C748 File Offset: 0x0003A948
	public MothershipBanDataVector(IEnumerable<MothershipBanData> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipBanData x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x06002F37 RID: 12087 RVA: 0x0003C7A4 File Offset: 0x0003A9A4
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x06002F38 RID: 12088 RVA: 0x0003C7A7 File Offset: 0x0003A9A7
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002E0 RID: 736
	public MothershipBanData this[int index]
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

	// Token: 0x06002F3B RID: 12091 RVA: 0x0003C7ED File Offset: 0x0003A9ED
	public void Insert(int index, MothershipBanData value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06002F3C RID: 12092 RVA: 0x0003C814 File Offset: 0x0003AA14
	public void InsertRange(int index, MothershipBanDataVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06002F3D RID: 12093 RVA: 0x0003C83B File Offset: 0x0003AA3B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06002F3E RID: 12094 RVA: 0x0003C864 File Offset: 0x0003AA64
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

	// Token: 0x06002F3F RID: 12095 RVA: 0x0003C8C4 File Offset: 0x0003AAC4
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

	// Token: 0x06002F40 RID: 12096 RVA: 0x0003C924 File Offset: 0x0003AB24
	public void SetRange(int index, MothershipBanDataVector values)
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

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06002F41 RID: 12097 RVA: 0x0003C97A File Offset: 0x0003AB7A
	// (set) Token: 0x06002F42 RID: 12098 RVA: 0x0003C982 File Offset: 0x0003AB82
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

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06002F43 RID: 12099 RVA: 0x0003C9A3 File Offset: 0x0003ABA3
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06002F44 RID: 12100 RVA: 0x0003C9AB File Offset: 0x0003ABAB
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06002F45 RID: 12101 RVA: 0x0003C9B3 File Offset: 0x0003ABB3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002F46 RID: 12102 RVA: 0x0003C9B6 File Offset: 0x0003ABB6
	public void CopyTo(MothershipBanData[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06002F47 RID: 12103 RVA: 0x0003C9C7 File Offset: 0x0003ABC7
	public void CopyTo(MothershipBanData[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06002F48 RID: 12104 RVA: 0x0003C9D8 File Offset: 0x0003ABD8
	public void CopyTo(int index, MothershipBanData[] array, int arrayIndex, int count)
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

	// Token: 0x06002F49 RID: 12105 RVA: 0x0003CA9C File Offset: 0x0003AC9C
	public MothershipBanData[] ToArray()
	{
		MothershipBanData[] array = new MothershipBanData[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06002F4A RID: 12106 RVA: 0x0003CABD File Offset: 0x0003ACBD
	IEnumerator<MothershipBanData> IEnumerable<MothershipBanData>.GetEnumerator()
	{
		return new MothershipBanDataVector.MothershipBanDataVectorEnumerator(this);
	}

	// Token: 0x06002F4B RID: 12107 RVA: 0x0003CAC5 File Offset: 0x0003ACC5
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new MothershipBanDataVector.MothershipBanDataVectorEnumerator(this);
	}

	// Token: 0x06002F4C RID: 12108 RVA: 0x0003CACD File Offset: 0x0003ACCD
	public MothershipBanDataVector.MothershipBanDataVectorEnumerator GetEnumerator()
	{
		return new MothershipBanDataVector.MothershipBanDataVectorEnumerator(this);
	}

	// Token: 0x06002F4D RID: 12109 RVA: 0x0003CAD5 File Offset: 0x0003ACD5
	public MothershipBanDataVector() : this(MothershipApiPINVOKE.new_MothershipBanDataVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F4E RID: 12110 RVA: 0x0003CAF0 File Offset: 0x0003ACF0
	public MothershipBanDataVector(MothershipBanDataVector other) : this(MothershipApiPINVOKE.new_MothershipBanDataVector__SWIG_1(MothershipBanDataVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F4F RID: 12111 RVA: 0x0003CB11 File Offset: 0x0003AD11
	public void Clear()
	{
		MothershipApiPINVOKE.MothershipBanDataVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F50 RID: 12112 RVA: 0x0003CB2B File Offset: 0x0003AD2B
	public void Add(MothershipBanData x)
	{
		MothershipApiPINVOKE.MothershipBanDataVector_Add(this.swigCPtr, MothershipBanData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F51 RID: 12113 RVA: 0x0003CB4B File Offset: 0x0003AD4B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.MothershipBanDataVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F52 RID: 12114 RVA: 0x0003CB65 File Offset: 0x0003AD65
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.MothershipBanDataVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F53 RID: 12115 RVA: 0x0003CB7F File Offset: 0x0003AD7F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.MothershipBanDataVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F54 RID: 12116 RVA: 0x0003CB99 File Offset: 0x0003AD99
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.MothershipBanDataVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F55 RID: 12117 RVA: 0x0003CBB4 File Offset: 0x0003ADB4
	public MothershipBanDataVector(int capacity) : this(MothershipApiPINVOKE.new_MothershipBanDataVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F56 RID: 12118 RVA: 0x0003CBD0 File Offset: 0x0003ADD0
	private MothershipBanData getitemcopy(int index)
	{
		MothershipBanData result = new MothershipBanData(MothershipApiPINVOKE.MothershipBanDataVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F57 RID: 12119 RVA: 0x0003CBF1 File Offset: 0x0003ADF1
	private MothershipBanData getitem(int index)
	{
		MothershipBanData result = new MothershipBanData(MothershipApiPINVOKE.MothershipBanDataVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F58 RID: 12120 RVA: 0x0003CC12 File Offset: 0x0003AE12
	private void setitem(int index, MothershipBanData val)
	{
		MothershipApiPINVOKE.MothershipBanDataVector_setitem(this.swigCPtr, index, MothershipBanData.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F59 RID: 12121 RVA: 0x0003CC33 File Offset: 0x0003AE33
	public void AddRange(MothershipBanDataVector values)
	{
		MothershipApiPINVOKE.MothershipBanDataVector_AddRange(this.swigCPtr, MothershipBanDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F5A RID: 12122 RVA: 0x0003CC53 File Offset: 0x0003AE53
	private void _insert(int index, MothershipBanData x)
	{
		MothershipApiPINVOKE.MothershipBanDataVector__insert(this.swigCPtr, index, MothershipBanData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F5B RID: 12123 RVA: 0x0003CC74 File Offset: 0x0003AE74
	private void _insertRange(int index, MothershipBanDataVector values)
	{
		MothershipApiPINVOKE.MothershipBanDataVector__insertRange(this.swigCPtr, index, MothershipBanDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F5C RID: 12124 RVA: 0x0003CC95 File Offset: 0x0003AE95
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.MothershipBanDataVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F5D RID: 12125 RVA: 0x0003CCB0 File Offset: 0x0003AEB0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.MothershipBanDataVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F5E RID: 12126 RVA: 0x0003CCCC File Offset: 0x0003AECC
	public void Reverse()
	{
		MothershipApiPINVOKE.MothershipBanDataVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F5F RID: 12127 RVA: 0x0003CCE6 File Offset: 0x0003AEE6
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.MothershipBanDataVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F60 RID: 12128 RVA: 0x0003CD02 File Offset: 0x0003AF02
	private void _setRange(int index, MothershipBanDataVector values)
	{
		MothershipApiPINVOKE.MothershipBanDataVector__setRange(this.swigCPtr, index, MothershipBanDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000392 RID: 914
	private HandleRef swigCPtr;

	// Token: 0x04000393 RID: 915
	protected bool swigCMemOwn;

	// Token: 0x0200038E RID: 910
	public sealed class MothershipBanDataVectorEnumerator : IEnumerator, IEnumerator<MothershipBanData>, IDisposable
	{
		// Token: 0x06004778 RID: 18296 RVA: 0x00077800 File Offset: 0x00075A00
		public MothershipBanDataVectorEnumerator(MothershipBanDataVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06004779 RID: 18297 RVA: 0x00077830 File Offset: 0x00075A30
		public MothershipBanData Current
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
				return (MothershipBanData)this.currentObject;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x0600477A RID: 18298 RVA: 0x0007788A File Offset: 0x00075A8A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600477B RID: 18299 RVA: 0x00077894 File Offset: 0x00075A94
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

		// Token: 0x0600477C RID: 18300 RVA: 0x000778F4 File Offset: 0x00075AF4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600477D RID: 18301 RVA: 0x00077922 File Offset: 0x00075B22
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006EA RID: 1770
		private MothershipBanDataVector collectionRef;

		// Token: 0x040006EB RID: 1771
		private int currentIndex;

		// Token: 0x040006EC RID: 1772
		private object currentObject;

		// Token: 0x040006ED RID: 1773
		private int currentSize;
	}
}
