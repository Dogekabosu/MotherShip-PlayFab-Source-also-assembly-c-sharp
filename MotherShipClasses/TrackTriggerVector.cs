using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200026B RID: 619
public class TrackTriggerVector : IDisposable, IEnumerable, IEnumerable<TriggerDefinition>
{
	// Token: 0x06003E78 RID: 15992 RVA: 0x00062A63 File Offset: 0x00060C63
	internal TrackTriggerVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003E79 RID: 15993 RVA: 0x00062A7F File Offset: 0x00060C7F
	internal static HandleRef getCPtr(TrackTriggerVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003E7A RID: 15994 RVA: 0x00062A96 File Offset: 0x00060C96
	internal static HandleRef swigRelease(TrackTriggerVector obj)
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

	// Token: 0x06003E7B RID: 15995 RVA: 0x00062AD0 File Offset: 0x00060CD0
	~TrackTriggerVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003E7C RID: 15996 RVA: 0x00062B00 File Offset: 0x00060D00
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003E7D RID: 15997 RVA: 0x00062B10 File Offset: 0x00060D10
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TrackTriggerVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003E7E RID: 15998 RVA: 0x00062B88 File Offset: 0x00060D88
	public TrackTriggerVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			TriggerDefinition x = (TriggerDefinition)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003E7F RID: 15999 RVA: 0x00062BF0 File Offset: 0x00060DF0
	public TrackTriggerVector(IEnumerable<TriggerDefinition> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (TriggerDefinition x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700058F RID: 1423
	// (get) Token: 0x06003E80 RID: 16000 RVA: 0x00062C4C File Offset: 0x00060E4C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000590 RID: 1424
	// (get) Token: 0x06003E81 RID: 16001 RVA: 0x00062C4F File Offset: 0x00060E4F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000591 RID: 1425
	public TriggerDefinition this[int index]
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

	// Token: 0x06003E84 RID: 16004 RVA: 0x00062C95 File Offset: 0x00060E95
	public void Insert(int index, TriggerDefinition value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003E85 RID: 16005 RVA: 0x00062CBC File Offset: 0x00060EBC
	public void InsertRange(int index, TrackTriggerVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003E86 RID: 16006 RVA: 0x00062CE3 File Offset: 0x00060EE3
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003E87 RID: 16007 RVA: 0x00062D0C File Offset: 0x00060F0C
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

	// Token: 0x06003E88 RID: 16008 RVA: 0x00062D6C File Offset: 0x00060F6C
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

	// Token: 0x06003E89 RID: 16009 RVA: 0x00062DCC File Offset: 0x00060FCC
	public void SetRange(int index, TrackTriggerVector values)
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

	// Token: 0x17000592 RID: 1426
	// (get) Token: 0x06003E8A RID: 16010 RVA: 0x00062E22 File Offset: 0x00061022
	// (set) Token: 0x06003E8B RID: 16011 RVA: 0x00062E2A File Offset: 0x0006102A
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

	// Token: 0x17000593 RID: 1427
	// (get) Token: 0x06003E8C RID: 16012 RVA: 0x00062E4B File Offset: 0x0006104B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000594 RID: 1428
	// (get) Token: 0x06003E8D RID: 16013 RVA: 0x00062E53 File Offset: 0x00061053
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000595 RID: 1429
	// (get) Token: 0x06003E8E RID: 16014 RVA: 0x00062E5B File Offset: 0x0006105B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E8F RID: 16015 RVA: 0x00062E5E File Offset: 0x0006105E
	public void CopyTo(TriggerDefinition[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003E90 RID: 16016 RVA: 0x00062E6F File Offset: 0x0006106F
	public void CopyTo(TriggerDefinition[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003E91 RID: 16017 RVA: 0x00062E80 File Offset: 0x00061080
	public void CopyTo(int index, TriggerDefinition[] array, int arrayIndex, int count)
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

	// Token: 0x06003E92 RID: 16018 RVA: 0x00062F44 File Offset: 0x00061144
	public TriggerDefinition[] ToArray()
	{
		TriggerDefinition[] array = new TriggerDefinition[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003E93 RID: 16019 RVA: 0x00062F65 File Offset: 0x00061165
	IEnumerator<TriggerDefinition> IEnumerable<TriggerDefinition>.GetEnumerator()
	{
		return new TrackTriggerVector.TrackTriggerVectorEnumerator(this);
	}

	// Token: 0x06003E94 RID: 16020 RVA: 0x00062F6D File Offset: 0x0006116D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new TrackTriggerVector.TrackTriggerVectorEnumerator(this);
	}

	// Token: 0x06003E95 RID: 16021 RVA: 0x00062F75 File Offset: 0x00061175
	public TrackTriggerVector.TrackTriggerVectorEnumerator GetEnumerator()
	{
		return new TrackTriggerVector.TrackTriggerVectorEnumerator(this);
	}

	// Token: 0x06003E96 RID: 16022 RVA: 0x00062F7D File Offset: 0x0006117D
	public TrackTriggerVector() : this(MothershipApiPINVOKE.new_TrackTriggerVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E97 RID: 16023 RVA: 0x00062F98 File Offset: 0x00061198
	public TrackTriggerVector(TrackTriggerVector other) : this(MothershipApiPINVOKE.new_TrackTriggerVector__SWIG_1(TrackTriggerVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E98 RID: 16024 RVA: 0x00062FB9 File Offset: 0x000611B9
	public void Clear()
	{
		MothershipApiPINVOKE.TrackTriggerVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E99 RID: 16025 RVA: 0x00062FD3 File Offset: 0x000611D3
	public void Add(TriggerDefinition x)
	{
		MothershipApiPINVOKE.TrackTriggerVector_Add(this.swigCPtr, TriggerDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E9A RID: 16026 RVA: 0x00062FF3 File Offset: 0x000611F3
	private uint size()
	{
		uint result = MothershipApiPINVOKE.TrackTriggerVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E9B RID: 16027 RVA: 0x0006300D File Offset: 0x0006120D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.TrackTriggerVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E9C RID: 16028 RVA: 0x00063027 File Offset: 0x00061227
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.TrackTriggerVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E9D RID: 16029 RVA: 0x00063041 File Offset: 0x00061241
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.TrackTriggerVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E9E RID: 16030 RVA: 0x0006305C File Offset: 0x0006125C
	public TrackTriggerVector(int capacity) : this(MothershipApiPINVOKE.new_TrackTriggerVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E9F RID: 16031 RVA: 0x00063078 File Offset: 0x00061278
	private TriggerDefinition getitemcopy(int index)
	{
		TriggerDefinition result = new TriggerDefinition(MothershipApiPINVOKE.TrackTriggerVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EA0 RID: 16032 RVA: 0x00063099 File Offset: 0x00061299
	private TriggerDefinition getitem(int index)
	{
		TriggerDefinition result = new TriggerDefinition(MothershipApiPINVOKE.TrackTriggerVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EA1 RID: 16033 RVA: 0x000630BA File Offset: 0x000612BA
	private void setitem(int index, TriggerDefinition val)
	{
		MothershipApiPINVOKE.TrackTriggerVector_setitem(this.swigCPtr, index, TriggerDefinition.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA2 RID: 16034 RVA: 0x000630DB File Offset: 0x000612DB
	public void AddRange(TrackTriggerVector values)
	{
		MothershipApiPINVOKE.TrackTriggerVector_AddRange(this.swigCPtr, TrackTriggerVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA3 RID: 16035 RVA: 0x000630FB File Offset: 0x000612FB
	private void _insert(int index, TriggerDefinition x)
	{
		MothershipApiPINVOKE.TrackTriggerVector__insert(this.swigCPtr, index, TriggerDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA4 RID: 16036 RVA: 0x0006311C File Offset: 0x0006131C
	private void _insertRange(int index, TrackTriggerVector values)
	{
		MothershipApiPINVOKE.TrackTriggerVector__insertRange(this.swigCPtr, index, TrackTriggerVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA5 RID: 16037 RVA: 0x0006313D File Offset: 0x0006133D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.TrackTriggerVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA6 RID: 16038 RVA: 0x00063158 File Offset: 0x00061358
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.TrackTriggerVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA7 RID: 16039 RVA: 0x00063174 File Offset: 0x00061374
	public void Reverse()
	{
		MothershipApiPINVOKE.TrackTriggerVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA8 RID: 16040 RVA: 0x0006318E File Offset: 0x0006138E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.TrackTriggerVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EA9 RID: 16041 RVA: 0x000631AA File Offset: 0x000613AA
	private void _setRange(int index, TrackTriggerVector values)
	{
		MothershipApiPINVOKE.TrackTriggerVector__setRange(this.swigCPtr, index, TrackTriggerVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000566 RID: 1382
	private HandleRef swigCPtr;

	// Token: 0x04000567 RID: 1383
	protected bool swigCMemOwn;

	// Token: 0x020003D3 RID: 979
	public sealed class TrackTriggerVectorEnumerator : IEnumerator, IEnumerator<TriggerDefinition>, IDisposable
	{
		// Token: 0x060048C4 RID: 18628 RVA: 0x00079D52 File Offset: 0x00077F52
		public TrackTriggerVectorEnumerator(TrackTriggerVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x060048C5 RID: 18629 RVA: 0x00079D80 File Offset: 0x00077F80
		public TriggerDefinition Current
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
				return (TriggerDefinition)this.currentObject;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x060048C6 RID: 18630 RVA: 0x00079DDA File Offset: 0x00077FDA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048C7 RID: 18631 RVA: 0x00079DE4 File Offset: 0x00077FE4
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

		// Token: 0x060048C8 RID: 18632 RVA: 0x00079E44 File Offset: 0x00078044
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048C9 RID: 18633 RVA: 0x00079E72 File Offset: 0x00078072
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400076F RID: 1903
		private TrackTriggerVector collectionRef;

		// Token: 0x04000770 RID: 1904
		private int currentIndex;

		// Token: 0x04000771 RID: 1905
		private object currentObject;

		// Token: 0x04000772 RID: 1906
		private int currentSize;
	}
}
