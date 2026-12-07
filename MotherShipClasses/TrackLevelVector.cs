using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200026A RID: 618
public class TrackLevelVector : IDisposable, IEnumerable, IEnumerable<LevelDefinition>
{
	// Token: 0x06003E46 RID: 15942 RVA: 0x000622FE File Offset: 0x000604FE
	internal TrackLevelVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003E47 RID: 15943 RVA: 0x0006231A File Offset: 0x0006051A
	internal static HandleRef getCPtr(TrackLevelVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003E48 RID: 15944 RVA: 0x00062331 File Offset: 0x00060531
	internal static HandleRef swigRelease(TrackLevelVector obj)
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

	// Token: 0x06003E49 RID: 15945 RVA: 0x00062368 File Offset: 0x00060568
	~TrackLevelVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003E4A RID: 15946 RVA: 0x00062398 File Offset: 0x00060598
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003E4B RID: 15947 RVA: 0x000623A8 File Offset: 0x000605A8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TrackLevelVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003E4C RID: 15948 RVA: 0x00062420 File Offset: 0x00060620
	public TrackLevelVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			LevelDefinition x = (LevelDefinition)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003E4D RID: 15949 RVA: 0x00062488 File Offset: 0x00060688
	public TrackLevelVector(IEnumerable<LevelDefinition> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (LevelDefinition x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000588 RID: 1416
	// (get) Token: 0x06003E4E RID: 15950 RVA: 0x000624E4 File Offset: 0x000606E4
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000589 RID: 1417
	// (get) Token: 0x06003E4F RID: 15951 RVA: 0x000624E7 File Offset: 0x000606E7
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700058A RID: 1418
	public LevelDefinition this[int index]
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

	// Token: 0x06003E52 RID: 15954 RVA: 0x0006252D File Offset: 0x0006072D
	public void Insert(int index, LevelDefinition value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003E53 RID: 15955 RVA: 0x00062554 File Offset: 0x00060754
	public void InsertRange(int index, TrackLevelVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003E54 RID: 15956 RVA: 0x0006257B File Offset: 0x0006077B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003E55 RID: 15957 RVA: 0x000625A4 File Offset: 0x000607A4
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

	// Token: 0x06003E56 RID: 15958 RVA: 0x00062604 File Offset: 0x00060804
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

	// Token: 0x06003E57 RID: 15959 RVA: 0x00062664 File Offset: 0x00060864
	public void SetRange(int index, TrackLevelVector values)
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

	// Token: 0x1700058B RID: 1419
	// (get) Token: 0x06003E58 RID: 15960 RVA: 0x000626BA File Offset: 0x000608BA
	// (set) Token: 0x06003E59 RID: 15961 RVA: 0x000626C2 File Offset: 0x000608C2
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

	// Token: 0x1700058C RID: 1420
	// (get) Token: 0x06003E5A RID: 15962 RVA: 0x000626E3 File Offset: 0x000608E3
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700058D RID: 1421
	// (get) Token: 0x06003E5B RID: 15963 RVA: 0x000626EB File Offset: 0x000608EB
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700058E RID: 1422
	// (get) Token: 0x06003E5C RID: 15964 RVA: 0x000626F3 File Offset: 0x000608F3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E5D RID: 15965 RVA: 0x000626F6 File Offset: 0x000608F6
	public void CopyTo(LevelDefinition[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003E5E RID: 15966 RVA: 0x00062707 File Offset: 0x00060907
	public void CopyTo(LevelDefinition[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003E5F RID: 15967 RVA: 0x00062718 File Offset: 0x00060918
	public void CopyTo(int index, LevelDefinition[] array, int arrayIndex, int count)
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

	// Token: 0x06003E60 RID: 15968 RVA: 0x000627DC File Offset: 0x000609DC
	public LevelDefinition[] ToArray()
	{
		LevelDefinition[] array = new LevelDefinition[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003E61 RID: 15969 RVA: 0x000627FD File Offset: 0x000609FD
	IEnumerator<LevelDefinition> IEnumerable<LevelDefinition>.GetEnumerator()
	{
		return new TrackLevelVector.TrackLevelVectorEnumerator(this);
	}

	// Token: 0x06003E62 RID: 15970 RVA: 0x00062805 File Offset: 0x00060A05
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new TrackLevelVector.TrackLevelVectorEnumerator(this);
	}

	// Token: 0x06003E63 RID: 15971 RVA: 0x0006280D File Offset: 0x00060A0D
	public TrackLevelVector.TrackLevelVectorEnumerator GetEnumerator()
	{
		return new TrackLevelVector.TrackLevelVectorEnumerator(this);
	}

	// Token: 0x06003E64 RID: 15972 RVA: 0x00062815 File Offset: 0x00060A15
	public TrackLevelVector() : this(MothershipApiPINVOKE.new_TrackLevelVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E65 RID: 15973 RVA: 0x00062830 File Offset: 0x00060A30
	public TrackLevelVector(TrackLevelVector other) : this(MothershipApiPINVOKE.new_TrackLevelVector__SWIG_1(TrackLevelVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E66 RID: 15974 RVA: 0x00062851 File Offset: 0x00060A51
	public void Clear()
	{
		MothershipApiPINVOKE.TrackLevelVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E67 RID: 15975 RVA: 0x0006286B File Offset: 0x00060A6B
	public void Add(LevelDefinition x)
	{
		MothershipApiPINVOKE.TrackLevelVector_Add(this.swigCPtr, LevelDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E68 RID: 15976 RVA: 0x0006288B File Offset: 0x00060A8B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.TrackLevelVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E69 RID: 15977 RVA: 0x000628A5 File Offset: 0x00060AA5
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.TrackLevelVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E6A RID: 15978 RVA: 0x000628BF File Offset: 0x00060ABF
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.TrackLevelVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E6B RID: 15979 RVA: 0x000628D9 File Offset: 0x00060AD9
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.TrackLevelVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E6C RID: 15980 RVA: 0x000628F4 File Offset: 0x00060AF4
	public TrackLevelVector(int capacity) : this(MothershipApiPINVOKE.new_TrackLevelVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E6D RID: 15981 RVA: 0x00062910 File Offset: 0x00060B10
	private LevelDefinition getitemcopy(int index)
	{
		LevelDefinition result = new LevelDefinition(MothershipApiPINVOKE.TrackLevelVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E6E RID: 15982 RVA: 0x00062931 File Offset: 0x00060B31
	private LevelDefinition getitem(int index)
	{
		LevelDefinition result = new LevelDefinition(MothershipApiPINVOKE.TrackLevelVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E6F RID: 15983 RVA: 0x00062952 File Offset: 0x00060B52
	private void setitem(int index, LevelDefinition val)
	{
		MothershipApiPINVOKE.TrackLevelVector_setitem(this.swigCPtr, index, LevelDefinition.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E70 RID: 15984 RVA: 0x00062973 File Offset: 0x00060B73
	public void AddRange(TrackLevelVector values)
	{
		MothershipApiPINVOKE.TrackLevelVector_AddRange(this.swigCPtr, TrackLevelVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E71 RID: 15985 RVA: 0x00062993 File Offset: 0x00060B93
	private void _insert(int index, LevelDefinition x)
	{
		MothershipApiPINVOKE.TrackLevelVector__insert(this.swigCPtr, index, LevelDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E72 RID: 15986 RVA: 0x000629B4 File Offset: 0x00060BB4
	private void _insertRange(int index, TrackLevelVector values)
	{
		MothershipApiPINVOKE.TrackLevelVector__insertRange(this.swigCPtr, index, TrackLevelVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E73 RID: 15987 RVA: 0x000629D5 File Offset: 0x00060BD5
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.TrackLevelVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E74 RID: 15988 RVA: 0x000629F0 File Offset: 0x00060BF0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.TrackLevelVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E75 RID: 15989 RVA: 0x00062A0C File Offset: 0x00060C0C
	public void Reverse()
	{
		MothershipApiPINVOKE.TrackLevelVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E76 RID: 15990 RVA: 0x00062A26 File Offset: 0x00060C26
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.TrackLevelVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E77 RID: 15991 RVA: 0x00062A42 File Offset: 0x00060C42
	private void _setRange(int index, TrackLevelVector values)
	{
		MothershipApiPINVOKE.TrackLevelVector__setRange(this.swigCPtr, index, TrackLevelVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000564 RID: 1380
	private HandleRef swigCPtr;

	// Token: 0x04000565 RID: 1381
	protected bool swigCMemOwn;

	// Token: 0x020003D2 RID: 978
	public sealed class TrackLevelVectorEnumerator : IEnumerator, IEnumerator<LevelDefinition>, IDisposable
	{
		// Token: 0x060048BE RID: 18622 RVA: 0x00079C22 File Offset: 0x00077E22
		public TrackLevelVectorEnumerator(TrackLevelVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x060048BF RID: 18623 RVA: 0x00079C50 File Offset: 0x00077E50
		public LevelDefinition Current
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
				return (LevelDefinition)this.currentObject;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x060048C0 RID: 18624 RVA: 0x00079CAA File Offset: 0x00077EAA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048C1 RID: 18625 RVA: 0x00079CB4 File Offset: 0x00077EB4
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

		// Token: 0x060048C2 RID: 18626 RVA: 0x00079D14 File Offset: 0x00077F14
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048C3 RID: 18627 RVA: 0x00079D42 File Offset: 0x00077F42
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400076B RID: 1899
		private TrackLevelVector collectionRef;

		// Token: 0x0400076C RID: 1900
		private int currentIndex;

		// Token: 0x0400076D RID: 1901
		private object currentObject;

		// Token: 0x0400076E RID: 1902
		private int currentSize;
	}
}
