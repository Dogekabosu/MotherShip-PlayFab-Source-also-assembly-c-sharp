using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001F4 RID: 500
public class ProgressionTreeBindingVector : IDisposable, IEnumerable, IEnumerable<ProgressionTreeBindingResponse>
{
	// Token: 0x060037CA RID: 14282 RVA: 0x00050B10 File Offset: 0x0004ED10
	internal ProgressionTreeBindingVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060037CB RID: 14283 RVA: 0x00050B2C File Offset: 0x0004ED2C
	internal static HandleRef getCPtr(ProgressionTreeBindingVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060037CC RID: 14284 RVA: 0x00050B43 File Offset: 0x0004ED43
	internal static HandleRef swigRelease(ProgressionTreeBindingVector obj)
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

	// Token: 0x060037CD RID: 14285 RVA: 0x00050B7C File Offset: 0x0004ED7C
	~ProgressionTreeBindingVector()
	{
		this.Dispose(false);
	}

	// Token: 0x060037CE RID: 14286 RVA: 0x00050BAC File Offset: 0x0004EDAC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060037CF RID: 14287 RVA: 0x00050BBC File Offset: 0x0004EDBC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ProgressionTreeBindingVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060037D0 RID: 14288 RVA: 0x00050C34 File Offset: 0x0004EE34
	public ProgressionTreeBindingVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			ProgressionTreeBindingResponse x = (ProgressionTreeBindingResponse)obj;
			this.Add(x);
		}
	}

	// Token: 0x060037D1 RID: 14289 RVA: 0x00050C9C File Offset: 0x0004EE9C
	public ProgressionTreeBindingVector(IEnumerable<ProgressionTreeBindingResponse> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (ProgressionTreeBindingResponse x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000490 RID: 1168
	// (get) Token: 0x060037D2 RID: 14290 RVA: 0x00050CF8 File Offset: 0x0004EEF8
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000491 RID: 1169
	// (get) Token: 0x060037D3 RID: 14291 RVA: 0x00050CFB File Offset: 0x0004EEFB
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000492 RID: 1170
	public ProgressionTreeBindingResponse this[int index]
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

	// Token: 0x060037D6 RID: 14294 RVA: 0x00050D41 File Offset: 0x0004EF41
	public void Insert(int index, ProgressionTreeBindingResponse value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060037D7 RID: 14295 RVA: 0x00050D68 File Offset: 0x0004EF68
	public void InsertRange(int index, ProgressionTreeBindingVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060037D8 RID: 14296 RVA: 0x00050D8F File Offset: 0x0004EF8F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060037D9 RID: 14297 RVA: 0x00050DB8 File Offset: 0x0004EFB8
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

	// Token: 0x060037DA RID: 14298 RVA: 0x00050E18 File Offset: 0x0004F018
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

	// Token: 0x060037DB RID: 14299 RVA: 0x00050E78 File Offset: 0x0004F078
	public void SetRange(int index, ProgressionTreeBindingVector values)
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

	// Token: 0x17000493 RID: 1171
	// (get) Token: 0x060037DC RID: 14300 RVA: 0x00050ECE File Offset: 0x0004F0CE
	// (set) Token: 0x060037DD RID: 14301 RVA: 0x00050ED6 File Offset: 0x0004F0D6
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

	// Token: 0x17000494 RID: 1172
	// (get) Token: 0x060037DE RID: 14302 RVA: 0x00050EF7 File Offset: 0x0004F0F7
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000495 RID: 1173
	// (get) Token: 0x060037DF RID: 14303 RVA: 0x00050EFF File Offset: 0x0004F0FF
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000496 RID: 1174
	// (get) Token: 0x060037E0 RID: 14304 RVA: 0x00050F07 File Offset: 0x0004F107
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060037E1 RID: 14305 RVA: 0x00050F0A File Offset: 0x0004F10A
	public void CopyTo(ProgressionTreeBindingResponse[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060037E2 RID: 14306 RVA: 0x00050F1B File Offset: 0x0004F11B
	public void CopyTo(ProgressionTreeBindingResponse[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060037E3 RID: 14307 RVA: 0x00050F2C File Offset: 0x0004F12C
	public void CopyTo(int index, ProgressionTreeBindingResponse[] array, int arrayIndex, int count)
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

	// Token: 0x060037E4 RID: 14308 RVA: 0x00050FF0 File Offset: 0x0004F1F0
	public ProgressionTreeBindingResponse[] ToArray()
	{
		ProgressionTreeBindingResponse[] array = new ProgressionTreeBindingResponse[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060037E5 RID: 14309 RVA: 0x00051011 File Offset: 0x0004F211
	IEnumerator<ProgressionTreeBindingResponse> IEnumerable<ProgressionTreeBindingResponse>.GetEnumerator()
	{
		return new ProgressionTreeBindingVector.ProgressionTreeBindingVectorEnumerator(this);
	}

	// Token: 0x060037E6 RID: 14310 RVA: 0x00051019 File Offset: 0x0004F219
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ProgressionTreeBindingVector.ProgressionTreeBindingVectorEnumerator(this);
	}

	// Token: 0x060037E7 RID: 14311 RVA: 0x00051021 File Offset: 0x0004F221
	public ProgressionTreeBindingVector.ProgressionTreeBindingVectorEnumerator GetEnumerator()
	{
		return new ProgressionTreeBindingVector.ProgressionTreeBindingVectorEnumerator(this);
	}

	// Token: 0x060037E8 RID: 14312 RVA: 0x00051029 File Offset: 0x0004F229
	public ProgressionTreeBindingVector() : this(MothershipApiPINVOKE.new_ProgressionTreeBindingVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037E9 RID: 14313 RVA: 0x00051044 File Offset: 0x0004F244
	public ProgressionTreeBindingVector(ProgressionTreeBindingVector other) : this(MothershipApiPINVOKE.new_ProgressionTreeBindingVector__SWIG_1(ProgressionTreeBindingVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037EA RID: 14314 RVA: 0x00051065 File Offset: 0x0004F265
	public void Clear()
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037EB RID: 14315 RVA: 0x0005107F File Offset: 0x0004F27F
	public void Add(ProgressionTreeBindingResponse x)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector_Add(this.swigCPtr, ProgressionTreeBindingResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037EC RID: 14316 RVA: 0x0005109F File Offset: 0x0004F29F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ProgressionTreeBindingVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037ED RID: 14317 RVA: 0x000510B9 File Offset: 0x0004F2B9
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ProgressionTreeBindingVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037EE RID: 14318 RVA: 0x000510D3 File Offset: 0x0004F2D3
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ProgressionTreeBindingVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037EF RID: 14319 RVA: 0x000510ED File Offset: 0x0004F2ED
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F0 RID: 14320 RVA: 0x00051108 File Offset: 0x0004F308
	public ProgressionTreeBindingVector(int capacity) : this(MothershipApiPINVOKE.new_ProgressionTreeBindingVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F1 RID: 14321 RVA: 0x00051124 File Offset: 0x0004F324
	private ProgressionTreeBindingResponse getitemcopy(int index)
	{
		ProgressionTreeBindingResponse result = new ProgressionTreeBindingResponse(MothershipApiPINVOKE.ProgressionTreeBindingVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037F2 RID: 14322 RVA: 0x00051145 File Offset: 0x0004F345
	private ProgressionTreeBindingResponse getitem(int index)
	{
		ProgressionTreeBindingResponse result = new ProgressionTreeBindingResponse(MothershipApiPINVOKE.ProgressionTreeBindingVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037F3 RID: 14323 RVA: 0x00051166 File Offset: 0x0004F366
	private void setitem(int index, ProgressionTreeBindingResponse val)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector_setitem(this.swigCPtr, index, ProgressionTreeBindingResponse.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F4 RID: 14324 RVA: 0x00051187 File Offset: 0x0004F387
	public void AddRange(ProgressionTreeBindingVector values)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector_AddRange(this.swigCPtr, ProgressionTreeBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F5 RID: 14325 RVA: 0x000511A7 File Offset: 0x0004F3A7
	private void _insert(int index, ProgressionTreeBindingResponse x)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector__insert(this.swigCPtr, index, ProgressionTreeBindingResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F6 RID: 14326 RVA: 0x000511C8 File Offset: 0x0004F3C8
	private void _insertRange(int index, ProgressionTreeBindingVector values)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector__insertRange(this.swigCPtr, index, ProgressionTreeBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F7 RID: 14327 RVA: 0x000511E9 File Offset: 0x0004F3E9
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F8 RID: 14328 RVA: 0x00051204 File Offset: 0x0004F404
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037F9 RID: 14329 RVA: 0x00051220 File Offset: 0x0004F420
	public void Reverse()
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037FA RID: 14330 RVA: 0x0005123A File Offset: 0x0004F43A
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060037FB RID: 14331 RVA: 0x00051256 File Offset: 0x0004F456
	private void _setRange(int index, ProgressionTreeBindingVector values)
	{
		MothershipApiPINVOKE.ProgressionTreeBindingVector__setRange(this.swigCPtr, index, ProgressionTreeBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000482 RID: 1154
	private HandleRef swigCPtr;

	// Token: 0x04000483 RID: 1155
	protected bool swigCMemOwn;

	// Token: 0x020003A8 RID: 936
	public sealed class ProgressionTreeBindingVectorEnumerator : IEnumerator, IEnumerator<ProgressionTreeBindingResponse>, IDisposable
	{
		// Token: 0x060047FA RID: 18426 RVA: 0x00078A62 File Offset: 0x00076C62
		public ProgressionTreeBindingVectorEnumerator(ProgressionTreeBindingVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060047FB RID: 18427 RVA: 0x00078A90 File Offset: 0x00076C90
		public ProgressionTreeBindingResponse Current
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
				return (ProgressionTreeBindingResponse)this.currentObject;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060047FC RID: 18428 RVA: 0x00078AEA File Offset: 0x00076CEA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047FD RID: 18429 RVA: 0x00078AF4 File Offset: 0x00076CF4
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

		// Token: 0x060047FE RID: 18430 RVA: 0x00078B54 File Offset: 0x00076D54
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047FF RID: 18431 RVA: 0x00078B82 File Offset: 0x00076D82
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400072D RID: 1837
		private ProgressionTreeBindingVector collectionRef;

		// Token: 0x0400072E RID: 1838
		private int currentIndex;

		// Token: 0x0400072F RID: 1839
		private object currentObject;

		// Token: 0x04000730 RID: 1840
		private int currentSize;
	}
}
