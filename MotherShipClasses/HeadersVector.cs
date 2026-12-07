using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000104 RID: 260
public class HeadersVector : IDisposable, IEnumerable, IEnumerable<MothershipHttpHeader>
{
	// Token: 0x06000B8B RID: 2955 RVA: 0x000256C4 File Offset: 0x000238C4
	internal HeadersVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x000256E0 File Offset: 0x000238E0
	internal static HandleRef getCPtr(HeadersVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x000256F7 File Offset: 0x000238F7
	internal static HandleRef swigRelease(HeadersVector obj)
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

	// Token: 0x06000B8E RID: 2958 RVA: 0x00025730 File Offset: 0x00023930
	~HeadersVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x00025760 File Offset: 0x00023960
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00025770 File Offset: 0x00023970
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_HeadersVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x000257E8 File Offset: 0x000239E8
	public HeadersVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipHttpHeader x = (MothershipHttpHeader)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x00025850 File Offset: 0x00023A50
	public HeadersVector(IEnumerable<MothershipHttpHeader> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipHttpHeader x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x06000B93 RID: 2963 RVA: 0x000258AC File Offset: 0x00023AAC
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x06000B94 RID: 2964 RVA: 0x000258AF File Offset: 0x00023AAF
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000197 RID: 407
	public MothershipHttpHeader this[int index]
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

	// Token: 0x06000B97 RID: 2967 RVA: 0x000258F5 File Offset: 0x00023AF5
	public void Insert(int index, MothershipHttpHeader value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x0002591C File Offset: 0x00023B1C
	public void InsertRange(int index, HeadersVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x00025943 File Offset: 0x00023B43
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x0002596C File Offset: 0x00023B6C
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

	// Token: 0x06000B9B RID: 2971 RVA: 0x000259CC File Offset: 0x00023BCC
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

	// Token: 0x06000B9C RID: 2972 RVA: 0x00025A2C File Offset: 0x00023C2C
	public void SetRange(int index, HeadersVector values)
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

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00025A82 File Offset: 0x00023C82
	// (set) Token: 0x06000B9E RID: 2974 RVA: 0x00025A8A File Offset: 0x00023C8A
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

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00025AAB File Offset: 0x00023CAB
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00025AB3 File Offset: 0x00023CB3
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00025ABB File Offset: 0x00023CBB
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x00025ABE File Offset: 0x00023CBE
	public void CopyTo(MothershipHttpHeader[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x00025ACF File Offset: 0x00023CCF
	public void CopyTo(MothershipHttpHeader[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00025AE0 File Offset: 0x00023CE0
	public void CopyTo(int index, MothershipHttpHeader[] array, int arrayIndex, int count)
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

	// Token: 0x06000BA5 RID: 2981 RVA: 0x00025BA4 File Offset: 0x00023DA4
	public MothershipHttpHeader[] ToArray()
	{
		MothershipHttpHeader[] array = new MothershipHttpHeader[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x00025BC5 File Offset: 0x00023DC5
	IEnumerator<MothershipHttpHeader> IEnumerable<MothershipHttpHeader>.GetEnumerator()
	{
		return new HeadersVector.HeadersVectorEnumerator(this);
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x00025BCD File Offset: 0x00023DCD
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new HeadersVector.HeadersVectorEnumerator(this);
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x00025BD5 File Offset: 0x00023DD5
	public HeadersVector.HeadersVectorEnumerator GetEnumerator()
	{
		return new HeadersVector.HeadersVectorEnumerator(this);
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x00025BDD File Offset: 0x00023DDD
	public HeadersVector() : this(MothershipApiPINVOKE.new_HeadersVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x00025BF8 File Offset: 0x00023DF8
	public HeadersVector(HeadersVector other) : this(MothershipApiPINVOKE.new_HeadersVector__SWIG_1(HeadersVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x00025C19 File Offset: 0x00023E19
	public void Clear()
	{
		MothershipApiPINVOKE.HeadersVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x00025C33 File Offset: 0x00023E33
	public void Add(MothershipHttpHeader x)
	{
		MothershipApiPINVOKE.HeadersVector_Add(this.swigCPtr, MothershipHttpHeader.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x00025C53 File Offset: 0x00023E53
	private uint size()
	{
		uint result = MothershipApiPINVOKE.HeadersVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x00025C6D File Offset: 0x00023E6D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.HeadersVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x00025C87 File Offset: 0x00023E87
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.HeadersVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x00025CA1 File Offset: 0x00023EA1
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.HeadersVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x00025CBC File Offset: 0x00023EBC
	public HeadersVector(int capacity) : this(MothershipApiPINVOKE.new_HeadersVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x00025CD8 File Offset: 0x00023ED8
	private MothershipHttpHeader getitemcopy(int index)
	{
		MothershipHttpHeader result = new MothershipHttpHeader(MothershipApiPINVOKE.HeadersVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x00025CF9 File Offset: 0x00023EF9
	private MothershipHttpHeader getitem(int index)
	{
		MothershipHttpHeader result = new MothershipHttpHeader(MothershipApiPINVOKE.HeadersVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x00025D1A File Offset: 0x00023F1A
	private void setitem(int index, MothershipHttpHeader val)
	{
		MothershipApiPINVOKE.HeadersVector_setitem(this.swigCPtr, index, MothershipHttpHeader.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x00025D3B File Offset: 0x00023F3B
	public void AddRange(HeadersVector values)
	{
		MothershipApiPINVOKE.HeadersVector_AddRange(this.swigCPtr, HeadersVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BB6 RID: 2998 RVA: 0x00025D5B File Offset: 0x00023F5B
	private void _insert(int index, MothershipHttpHeader x)
	{
		MothershipApiPINVOKE.HeadersVector__insert(this.swigCPtr, index, MothershipHttpHeader.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x00025D7C File Offset: 0x00023F7C
	private void _insertRange(int index, HeadersVector values)
	{
		MothershipApiPINVOKE.HeadersVector__insertRange(this.swigCPtr, index, HeadersVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x00025D9D File Offset: 0x00023F9D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.HeadersVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x00025DB8 File Offset: 0x00023FB8
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.HeadersVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x00025DD4 File Offset: 0x00023FD4
	public void Reverse()
	{
		MothershipApiPINVOKE.HeadersVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x00025DEE File Offset: 0x00023FEE
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.HeadersVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x00025E0A File Offset: 0x0002400A
	private void _setRange(int index, HeadersVector values)
	{
		MothershipApiPINVOKE.HeadersVector__setRange(this.swigCPtr, index, HeadersVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400026B RID: 619
	private HandleRef swigCPtr;

	// Token: 0x0400026C RID: 620
	protected bool swigCMemOwn;

	// Token: 0x0200035A RID: 858
	public sealed class HeadersVectorEnumerator : IEnumerator, IEnumerator<MothershipHttpHeader>, IDisposable
	{
		// Token: 0x06004669 RID: 18025 RVA: 0x00075E9A File Offset: 0x0007409A
		public HeadersVectorEnumerator(HeadersVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x0600466A RID: 18026 RVA: 0x00075EC8 File Offset: 0x000740C8
		public MothershipHttpHeader Current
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
				return (MothershipHttpHeader)this.currentObject;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600466B RID: 18027 RVA: 0x00075F22 File Offset: 0x00074122
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x00075F2C File Offset: 0x0007412C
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

		// Token: 0x0600466D RID: 18029 RVA: 0x00075F8C File Offset: 0x0007418C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x00075FBA File Offset: 0x000741BA
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000699 RID: 1689
		private HeadersVector collectionRef;

		// Token: 0x0400069A RID: 1690
		private int currentIndex;

		// Token: 0x0400069B RID: 1691
		private object currentObject;

		// Token: 0x0400069C RID: 1692
		private int currentSize;
	}
}
