using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000109 RID: 265
public class HydratedTrackVector : IDisposable, IEnumerable, IEnumerable<HydratedProgressionTrackResponse>
{
	// Token: 0x06000C05 RID: 3077 RVA: 0x000269FF File Offset: 0x00024BFF
	internal HydratedTrackVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x00026A1B File Offset: 0x00024C1B
	internal static HandleRef getCPtr(HydratedTrackVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x00026A32 File Offset: 0x00024C32
	internal static HandleRef swigRelease(HydratedTrackVector obj)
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

	// Token: 0x06000C08 RID: 3080 RVA: 0x00026A6C File Offset: 0x00024C6C
	~HydratedTrackVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x00026A9C File Offset: 0x00024C9C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x00026AAC File Offset: 0x00024CAC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_HydratedTrackVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x00026B24 File Offset: 0x00024D24
	public HydratedTrackVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			HydratedProgressionTrackResponse x = (HydratedProgressionTrackResponse)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x00026B8C File Offset: 0x00024D8C
	public HydratedTrackVector(IEnumerable<HydratedProgressionTrackResponse> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (HydratedProgressionTrackResponse x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00026BE8 File Offset: 0x00024DE8
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x06000C0E RID: 3086 RVA: 0x00026BEB File Offset: 0x00024DEB
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001AA RID: 426
	public HydratedProgressionTrackResponse this[int index]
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

	// Token: 0x06000C11 RID: 3089 RVA: 0x00026C31 File Offset: 0x00024E31
	public void Insert(int index, HydratedProgressionTrackResponse value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x00026C58 File Offset: 0x00024E58
	public void InsertRange(int index, HydratedTrackVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x00026C7F File Offset: 0x00024E7F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x00026CA8 File Offset: 0x00024EA8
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

	// Token: 0x06000C15 RID: 3093 RVA: 0x00026D08 File Offset: 0x00024F08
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

	// Token: 0x06000C16 RID: 3094 RVA: 0x00026D68 File Offset: 0x00024F68
	public void SetRange(int index, HydratedTrackVector values)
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

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x06000C17 RID: 3095 RVA: 0x00026DBE File Offset: 0x00024FBE
	// (set) Token: 0x06000C18 RID: 3096 RVA: 0x00026DC6 File Offset: 0x00024FC6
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

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00026DE7 File Offset: 0x00024FE7
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00026DEF File Offset: 0x00024FEF
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00026DF7 File Offset: 0x00024FF7
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x00026DFA File Offset: 0x00024FFA
	public void CopyTo(HydratedProgressionTrackResponse[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x00026E0B File Offset: 0x0002500B
	public void CopyTo(HydratedProgressionTrackResponse[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x00026E1C File Offset: 0x0002501C
	public void CopyTo(int index, HydratedProgressionTrackResponse[] array, int arrayIndex, int count)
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

	// Token: 0x06000C1F RID: 3103 RVA: 0x00026EE0 File Offset: 0x000250E0
	public HydratedProgressionTrackResponse[] ToArray()
	{
		HydratedProgressionTrackResponse[] array = new HydratedProgressionTrackResponse[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x00026F01 File Offset: 0x00025101
	IEnumerator<HydratedProgressionTrackResponse> IEnumerable<HydratedProgressionTrackResponse>.GetEnumerator()
	{
		return new HydratedTrackVector.HydratedTrackVectorEnumerator(this);
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x00026F09 File Offset: 0x00025109
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new HydratedTrackVector.HydratedTrackVectorEnumerator(this);
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x00026F11 File Offset: 0x00025111
	public HydratedTrackVector.HydratedTrackVectorEnumerator GetEnumerator()
	{
		return new HydratedTrackVector.HydratedTrackVectorEnumerator(this);
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x00026F19 File Offset: 0x00025119
	public HydratedTrackVector() : this(MothershipApiPINVOKE.new_HydratedTrackVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x00026F34 File Offset: 0x00025134
	public HydratedTrackVector(HydratedTrackVector other) : this(MothershipApiPINVOKE.new_HydratedTrackVector__SWIG_1(HydratedTrackVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x00026F55 File Offset: 0x00025155
	public void Clear()
	{
		MothershipApiPINVOKE.HydratedTrackVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C26 RID: 3110 RVA: 0x00026F6F File Offset: 0x0002516F
	public void Add(HydratedProgressionTrackResponse x)
	{
		MothershipApiPINVOKE.HydratedTrackVector_Add(this.swigCPtr, HydratedProgressionTrackResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x00026F8F File Offset: 0x0002518F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.HydratedTrackVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x00026FA9 File Offset: 0x000251A9
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.HydratedTrackVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x00026FC3 File Offset: 0x000251C3
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.HydratedTrackVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x00026FDD File Offset: 0x000251DD
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.HydratedTrackVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x00026FF8 File Offset: 0x000251F8
	public HydratedTrackVector(int capacity) : this(MothershipApiPINVOKE.new_HydratedTrackVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x00027014 File Offset: 0x00025214
	private HydratedProgressionTrackResponse getitemcopy(int index)
	{
		HydratedProgressionTrackResponse result = new HydratedProgressionTrackResponse(MothershipApiPINVOKE.HydratedTrackVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00027035 File Offset: 0x00025235
	private HydratedProgressionTrackResponse getitem(int index)
	{
		HydratedProgressionTrackResponse result = new HydratedProgressionTrackResponse(MothershipApiPINVOKE.HydratedTrackVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x00027056 File Offset: 0x00025256
	private void setitem(int index, HydratedProgressionTrackResponse val)
	{
		MothershipApiPINVOKE.HydratedTrackVector_setitem(this.swigCPtr, index, HydratedProgressionTrackResponse.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x00027077 File Offset: 0x00025277
	public void AddRange(HydratedTrackVector values)
	{
		MothershipApiPINVOKE.HydratedTrackVector_AddRange(this.swigCPtr, HydratedTrackVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x00027097 File Offset: 0x00025297
	private void _insert(int index, HydratedProgressionTrackResponse x)
	{
		MothershipApiPINVOKE.HydratedTrackVector__insert(this.swigCPtr, index, HydratedProgressionTrackResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x000270B8 File Offset: 0x000252B8
	private void _insertRange(int index, HydratedTrackVector values)
	{
		MothershipApiPINVOKE.HydratedTrackVector__insertRange(this.swigCPtr, index, HydratedTrackVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x000270D9 File Offset: 0x000252D9
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.HydratedTrackVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x000270F4 File Offset: 0x000252F4
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.HydratedTrackVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x00027110 File Offset: 0x00025310
	public void Reverse()
	{
		MothershipApiPINVOKE.HydratedTrackVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x0002712A File Offset: 0x0002532A
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.HydratedTrackVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x00027146 File Offset: 0x00025346
	private void _setRange(int index, HydratedTrackVector values)
	{
		MothershipApiPINVOKE.HydratedTrackVector__setRange(this.swigCPtr, index, HydratedTrackVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000273 RID: 627
	private HandleRef swigCPtr;

	// Token: 0x04000274 RID: 628
	protected bool swigCMemOwn;

	// Token: 0x0200035C RID: 860
	public sealed class HydratedTrackVectorEnumerator : IEnumerator, IEnumerator<HydratedProgressionTrackResponse>, IDisposable
	{
		// Token: 0x06004675 RID: 18037 RVA: 0x0007612A File Offset: 0x0007432A
		public HydratedTrackVectorEnumerator(HydratedTrackVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06004676 RID: 18038 RVA: 0x00076158 File Offset: 0x00074358
		public HydratedProgressionTrackResponse Current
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
				return (HydratedProgressionTrackResponse)this.currentObject;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06004677 RID: 18039 RVA: 0x000761B2 File Offset: 0x000743B2
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x000761BC File Offset: 0x000743BC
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

		// Token: 0x06004679 RID: 18041 RVA: 0x0007621C File Offset: 0x0007441C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x0007624A File Offset: 0x0007444A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006A2 RID: 1698
		private HydratedTrackVector collectionRef;

		// Token: 0x040006A3 RID: 1699
		private int currentIndex;

		// Token: 0x040006A4 RID: 1700
		private object currentObject;

		// Token: 0x040006A5 RID: 1701
		private int currentSize;
	}
}
