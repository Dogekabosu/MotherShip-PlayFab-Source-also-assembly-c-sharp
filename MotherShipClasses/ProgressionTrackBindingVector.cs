using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001F0 RID: 496
public class ProgressionTrackBindingVector : IDisposable, IEnumerable, IEnumerable<ProgressionTrackBindingResponse>
{
	// Token: 0x06003769 RID: 14185 RVA: 0x0004FCDC File Offset: 0x0004DEDC
	internal ProgressionTrackBindingVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600376A RID: 14186 RVA: 0x0004FCF8 File Offset: 0x0004DEF8
	internal static HandleRef getCPtr(ProgressionTrackBindingVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600376B RID: 14187 RVA: 0x0004FD0F File Offset: 0x0004DF0F
	internal static HandleRef swigRelease(ProgressionTrackBindingVector obj)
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

	// Token: 0x0600376C RID: 14188 RVA: 0x0004FD48 File Offset: 0x0004DF48
	~ProgressionTrackBindingVector()
	{
		this.Dispose(false);
	}

	// Token: 0x0600376D RID: 14189 RVA: 0x0004FD78 File Offset: 0x0004DF78
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600376E RID: 14190 RVA: 0x0004FD88 File Offset: 0x0004DF88
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ProgressionTrackBindingVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600376F RID: 14191 RVA: 0x0004FE00 File Offset: 0x0004E000
	public ProgressionTrackBindingVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			ProgressionTrackBindingResponse x = (ProgressionTrackBindingResponse)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003770 RID: 14192 RVA: 0x0004FE68 File Offset: 0x0004E068
	public ProgressionTrackBindingVector(IEnumerable<ProgressionTrackBindingResponse> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (ProgressionTrackBindingResponse x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x06003771 RID: 14193 RVA: 0x0004FEC4 File Offset: 0x0004E0C4
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700047E RID: 1150
	// (get) Token: 0x06003772 RID: 14194 RVA: 0x0004FEC7 File Offset: 0x0004E0C7
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700047F RID: 1151
	public ProgressionTrackBindingResponse this[int index]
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

	// Token: 0x06003775 RID: 14197 RVA: 0x0004FF0D File Offset: 0x0004E10D
	public void Insert(int index, ProgressionTrackBindingResponse value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003776 RID: 14198 RVA: 0x0004FF34 File Offset: 0x0004E134
	public void InsertRange(int index, ProgressionTrackBindingVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003777 RID: 14199 RVA: 0x0004FF5B File Offset: 0x0004E15B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003778 RID: 14200 RVA: 0x0004FF84 File Offset: 0x0004E184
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

	// Token: 0x06003779 RID: 14201 RVA: 0x0004FFE4 File Offset: 0x0004E1E4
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

	// Token: 0x0600377A RID: 14202 RVA: 0x00050044 File Offset: 0x0004E244
	public void SetRange(int index, ProgressionTrackBindingVector values)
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

	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x0600377B RID: 14203 RVA: 0x0005009A File Offset: 0x0004E29A
	// (set) Token: 0x0600377C RID: 14204 RVA: 0x000500A2 File Offset: 0x0004E2A2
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

	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x0600377D RID: 14205 RVA: 0x000500C3 File Offset: 0x0004E2C3
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x0600377E RID: 14206 RVA: 0x000500CB File Offset: 0x0004E2CB
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x0600377F RID: 14207 RVA: 0x000500D3 File Offset: 0x0004E2D3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003780 RID: 14208 RVA: 0x000500D6 File Offset: 0x0004E2D6
	public void CopyTo(ProgressionTrackBindingResponse[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003781 RID: 14209 RVA: 0x000500E7 File Offset: 0x0004E2E7
	public void CopyTo(ProgressionTrackBindingResponse[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003782 RID: 14210 RVA: 0x000500F8 File Offset: 0x0004E2F8
	public void CopyTo(int index, ProgressionTrackBindingResponse[] array, int arrayIndex, int count)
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

	// Token: 0x06003783 RID: 14211 RVA: 0x000501BC File Offset: 0x0004E3BC
	public ProgressionTrackBindingResponse[] ToArray()
	{
		ProgressionTrackBindingResponse[] array = new ProgressionTrackBindingResponse[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003784 RID: 14212 RVA: 0x000501DD File Offset: 0x0004E3DD
	IEnumerator<ProgressionTrackBindingResponse> IEnumerable<ProgressionTrackBindingResponse>.GetEnumerator()
	{
		return new ProgressionTrackBindingVector.ProgressionTrackBindingVectorEnumerator(this);
	}

	// Token: 0x06003785 RID: 14213 RVA: 0x000501E5 File Offset: 0x0004E3E5
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ProgressionTrackBindingVector.ProgressionTrackBindingVectorEnumerator(this);
	}

	// Token: 0x06003786 RID: 14214 RVA: 0x000501ED File Offset: 0x0004E3ED
	public ProgressionTrackBindingVector.ProgressionTrackBindingVectorEnumerator GetEnumerator()
	{
		return new ProgressionTrackBindingVector.ProgressionTrackBindingVectorEnumerator(this);
	}

	// Token: 0x06003787 RID: 14215 RVA: 0x000501F5 File Offset: 0x0004E3F5
	public ProgressionTrackBindingVector() : this(MothershipApiPINVOKE.new_ProgressionTrackBindingVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003788 RID: 14216 RVA: 0x00050210 File Offset: 0x0004E410
	public ProgressionTrackBindingVector(ProgressionTrackBindingVector other) : this(MothershipApiPINVOKE.new_ProgressionTrackBindingVector__SWIG_1(ProgressionTrackBindingVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003789 RID: 14217 RVA: 0x00050231 File Offset: 0x0004E431
	public void Clear()
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600378A RID: 14218 RVA: 0x0005024B File Offset: 0x0004E44B
	public void Add(ProgressionTrackBindingResponse x)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector_Add(this.swigCPtr, ProgressionTrackBindingResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600378B RID: 14219 RVA: 0x0005026B File Offset: 0x0004E46B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ProgressionTrackBindingVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600378C RID: 14220 RVA: 0x00050285 File Offset: 0x0004E485
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ProgressionTrackBindingVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600378D RID: 14221 RVA: 0x0005029F File Offset: 0x0004E49F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ProgressionTrackBindingVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600378E RID: 14222 RVA: 0x000502B9 File Offset: 0x0004E4B9
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600378F RID: 14223 RVA: 0x000502D4 File Offset: 0x0004E4D4
	public ProgressionTrackBindingVector(int capacity) : this(MothershipApiPINVOKE.new_ProgressionTrackBindingVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003790 RID: 14224 RVA: 0x000502F0 File Offset: 0x0004E4F0
	private ProgressionTrackBindingResponse getitemcopy(int index)
	{
		ProgressionTrackBindingResponse result = new ProgressionTrackBindingResponse(MothershipApiPINVOKE.ProgressionTrackBindingVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003791 RID: 14225 RVA: 0x00050311 File Offset: 0x0004E511
	private ProgressionTrackBindingResponse getitem(int index)
	{
		ProgressionTrackBindingResponse result = new ProgressionTrackBindingResponse(MothershipApiPINVOKE.ProgressionTrackBindingVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003792 RID: 14226 RVA: 0x00050332 File Offset: 0x0004E532
	private void setitem(int index, ProgressionTrackBindingResponse val)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector_setitem(this.swigCPtr, index, ProgressionTrackBindingResponse.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003793 RID: 14227 RVA: 0x00050353 File Offset: 0x0004E553
	public void AddRange(ProgressionTrackBindingVector values)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector_AddRange(this.swigCPtr, ProgressionTrackBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003794 RID: 14228 RVA: 0x00050373 File Offset: 0x0004E573
	private void _insert(int index, ProgressionTrackBindingResponse x)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector__insert(this.swigCPtr, index, ProgressionTrackBindingResponse.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003795 RID: 14229 RVA: 0x00050394 File Offset: 0x0004E594
	private void _insertRange(int index, ProgressionTrackBindingVector values)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector__insertRange(this.swigCPtr, index, ProgressionTrackBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003796 RID: 14230 RVA: 0x000503B5 File Offset: 0x0004E5B5
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003797 RID: 14231 RVA: 0x000503D0 File Offset: 0x0004E5D0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003798 RID: 14232 RVA: 0x000503EC File Offset: 0x0004E5EC
	public void Reverse()
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003799 RID: 14233 RVA: 0x00050406 File Offset: 0x0004E606
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600379A RID: 14234 RVA: 0x00050422 File Offset: 0x0004E622
	private void _setRange(int index, ProgressionTrackBindingVector values)
	{
		MothershipApiPINVOKE.ProgressionTrackBindingVector__setRange(this.swigCPtr, index, ProgressionTrackBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400047B RID: 1147
	private HandleRef swigCPtr;

	// Token: 0x0400047C RID: 1148
	protected bool swigCMemOwn;

	// Token: 0x020003A7 RID: 935
	public sealed class ProgressionTrackBindingVectorEnumerator : IEnumerator, IEnumerator<ProgressionTrackBindingResponse>, IDisposable
	{
		// Token: 0x060047F4 RID: 18420 RVA: 0x00078932 File Offset: 0x00076B32
		public ProgressionTrackBindingVectorEnumerator(ProgressionTrackBindingVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060047F5 RID: 18421 RVA: 0x00078960 File Offset: 0x00076B60
		public ProgressionTrackBindingResponse Current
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
				return (ProgressionTrackBindingResponse)this.currentObject;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060047F6 RID: 18422 RVA: 0x000789BA File Offset: 0x00076BBA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047F7 RID: 18423 RVA: 0x000789C4 File Offset: 0x00076BC4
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

		// Token: 0x060047F8 RID: 18424 RVA: 0x00078A24 File Offset: 0x00076C24
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047F9 RID: 18425 RVA: 0x00078A52 File Offset: 0x00076C52
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000729 RID: 1833
		private ProgressionTrackBindingVector collectionRef;

		// Token: 0x0400072A RID: 1834
		private int currentIndex;

		// Token: 0x0400072B RID: 1835
		private object currentObject;

		// Token: 0x0400072C RID: 1836
		private int currentSize;
	}
}
