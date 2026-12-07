using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001ED RID: 493
public class PrerequisiteLevelVector : IDisposable, IEnumerable, IEnumerable<PrerequisiteLevel>
{
	// Token: 0x06003713 RID: 14099 RVA: 0x0004F0B1 File Offset: 0x0004D2B1
	internal PrerequisiteLevelVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003714 RID: 14100 RVA: 0x0004F0CD File Offset: 0x0004D2CD
	internal static HandleRef getCPtr(PrerequisiteLevelVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003715 RID: 14101 RVA: 0x0004F0E4 File Offset: 0x0004D2E4
	internal static HandleRef swigRelease(PrerequisiteLevelVector obj)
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

	// Token: 0x06003716 RID: 14102 RVA: 0x0004F11C File Offset: 0x0004D31C
	~PrerequisiteLevelVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003717 RID: 14103 RVA: 0x0004F14C File Offset: 0x0004D34C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003718 RID: 14104 RVA: 0x0004F15C File Offset: 0x0004D35C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PrerequisiteLevelVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003719 RID: 14105 RVA: 0x0004F1D4 File Offset: 0x0004D3D4
	public PrerequisiteLevelVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			PrerequisiteLevel x = (PrerequisiteLevel)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600371A RID: 14106 RVA: 0x0004F23C File Offset: 0x0004D43C
	public PrerequisiteLevelVector(IEnumerable<PrerequisiteLevel> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (PrerequisiteLevel x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700046B RID: 1131
	// (get) Token: 0x0600371B RID: 14107 RVA: 0x0004F298 File Offset: 0x0004D498
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700046C RID: 1132
	// (get) Token: 0x0600371C RID: 14108 RVA: 0x0004F29B File Offset: 0x0004D49B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700046D RID: 1133
	public PrerequisiteLevel this[int index]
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

	// Token: 0x0600371F RID: 14111 RVA: 0x0004F2E1 File Offset: 0x0004D4E1
	public void Insert(int index, PrerequisiteLevel value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003720 RID: 14112 RVA: 0x0004F308 File Offset: 0x0004D508
	public void InsertRange(int index, PrerequisiteLevelVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003721 RID: 14113 RVA: 0x0004F32F File Offset: 0x0004D52F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003722 RID: 14114 RVA: 0x0004F358 File Offset: 0x0004D558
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

	// Token: 0x06003723 RID: 14115 RVA: 0x0004F3B8 File Offset: 0x0004D5B8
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

	// Token: 0x06003724 RID: 14116 RVA: 0x0004F418 File Offset: 0x0004D618
	public void SetRange(int index, PrerequisiteLevelVector values)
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

	// Token: 0x1700046E RID: 1134
	// (get) Token: 0x06003725 RID: 14117 RVA: 0x0004F46E File Offset: 0x0004D66E
	// (set) Token: 0x06003726 RID: 14118 RVA: 0x0004F476 File Offset: 0x0004D676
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

	// Token: 0x1700046F RID: 1135
	// (get) Token: 0x06003727 RID: 14119 RVA: 0x0004F497 File Offset: 0x0004D697
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000470 RID: 1136
	// (get) Token: 0x06003728 RID: 14120 RVA: 0x0004F49F File Offset: 0x0004D69F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x06003729 RID: 14121 RVA: 0x0004F4A7 File Offset: 0x0004D6A7
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600372A RID: 14122 RVA: 0x0004F4AA File Offset: 0x0004D6AA
	public void CopyTo(PrerequisiteLevel[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600372B RID: 14123 RVA: 0x0004F4BB File Offset: 0x0004D6BB
	public void CopyTo(PrerequisiteLevel[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600372C RID: 14124 RVA: 0x0004F4CC File Offset: 0x0004D6CC
	public void CopyTo(int index, PrerequisiteLevel[] array, int arrayIndex, int count)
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

	// Token: 0x0600372D RID: 14125 RVA: 0x0004F590 File Offset: 0x0004D790
	public PrerequisiteLevel[] ToArray()
	{
		PrerequisiteLevel[] array = new PrerequisiteLevel[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x0600372E RID: 14126 RVA: 0x0004F5B1 File Offset: 0x0004D7B1
	IEnumerator<PrerequisiteLevel> IEnumerable<PrerequisiteLevel>.GetEnumerator()
	{
		return new PrerequisiteLevelVector.PrerequisiteLevelVectorEnumerator(this);
	}

	// Token: 0x0600372F RID: 14127 RVA: 0x0004F5B9 File Offset: 0x0004D7B9
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new PrerequisiteLevelVector.PrerequisiteLevelVectorEnumerator(this);
	}

	// Token: 0x06003730 RID: 14128 RVA: 0x0004F5C1 File Offset: 0x0004D7C1
	public PrerequisiteLevelVector.PrerequisiteLevelVectorEnumerator GetEnumerator()
	{
		return new PrerequisiteLevelVector.PrerequisiteLevelVectorEnumerator(this);
	}

	// Token: 0x06003731 RID: 14129 RVA: 0x0004F5C9 File Offset: 0x0004D7C9
	public PrerequisiteLevelVector() : this(MothershipApiPINVOKE.new_PrerequisiteLevelVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003732 RID: 14130 RVA: 0x0004F5E4 File Offset: 0x0004D7E4
	public PrerequisiteLevelVector(PrerequisiteLevelVector other) : this(MothershipApiPINVOKE.new_PrerequisiteLevelVector__SWIG_1(PrerequisiteLevelVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003733 RID: 14131 RVA: 0x0004F605 File Offset: 0x0004D805
	public void Clear()
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003734 RID: 14132 RVA: 0x0004F61F File Offset: 0x0004D81F
	public void Add(PrerequisiteLevel x)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector_Add(this.swigCPtr, PrerequisiteLevel.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003735 RID: 14133 RVA: 0x0004F63F File Offset: 0x0004D83F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.PrerequisiteLevelVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003736 RID: 14134 RVA: 0x0004F659 File Offset: 0x0004D859
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.PrerequisiteLevelVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003737 RID: 14135 RVA: 0x0004F673 File Offset: 0x0004D873
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.PrerequisiteLevelVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003738 RID: 14136 RVA: 0x0004F68D File Offset: 0x0004D88D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003739 RID: 14137 RVA: 0x0004F6A8 File Offset: 0x0004D8A8
	public PrerequisiteLevelVector(int capacity) : this(MothershipApiPINVOKE.new_PrerequisiteLevelVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600373A RID: 14138 RVA: 0x0004F6C4 File Offset: 0x0004D8C4
	private PrerequisiteLevel getitemcopy(int index)
	{
		PrerequisiteLevel result = new PrerequisiteLevel(MothershipApiPINVOKE.PrerequisiteLevelVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600373B RID: 14139 RVA: 0x0004F6E5 File Offset: 0x0004D8E5
	private PrerequisiteLevel getitem(int index)
	{
		PrerequisiteLevel result = new PrerequisiteLevel(MothershipApiPINVOKE.PrerequisiteLevelVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600373C RID: 14140 RVA: 0x0004F706 File Offset: 0x0004D906
	private void setitem(int index, PrerequisiteLevel val)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector_setitem(this.swigCPtr, index, PrerequisiteLevel.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600373D RID: 14141 RVA: 0x0004F727 File Offset: 0x0004D927
	public void AddRange(PrerequisiteLevelVector values)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector_AddRange(this.swigCPtr, PrerequisiteLevelVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600373E RID: 14142 RVA: 0x0004F747 File Offset: 0x0004D947
	private void _insert(int index, PrerequisiteLevel x)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector__insert(this.swigCPtr, index, PrerequisiteLevel.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600373F RID: 14143 RVA: 0x0004F768 File Offset: 0x0004D968
	private void _insertRange(int index, PrerequisiteLevelVector values)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector__insertRange(this.swigCPtr, index, PrerequisiteLevelVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003740 RID: 14144 RVA: 0x0004F789 File Offset: 0x0004D989
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003741 RID: 14145 RVA: 0x0004F7A4 File Offset: 0x0004D9A4
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003742 RID: 14146 RVA: 0x0004F7C0 File Offset: 0x0004D9C0
	public void Reverse()
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003743 RID: 14147 RVA: 0x0004F7DA File Offset: 0x0004D9DA
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003744 RID: 14148 RVA: 0x0004F7F6 File Offset: 0x0004D9F6
	private void _setRange(int index, PrerequisiteLevelVector values)
	{
		MothershipApiPINVOKE.PrerequisiteLevelVector__setRange(this.swigCPtr, index, PrerequisiteLevelVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000476 RID: 1142
	private HandleRef swigCPtr;

	// Token: 0x04000477 RID: 1143
	protected bool swigCMemOwn;

	// Token: 0x020003A6 RID: 934
	public sealed class PrerequisiteLevelVectorEnumerator : IEnumerator, IEnumerator<PrerequisiteLevel>, IDisposable
	{
		// Token: 0x060047EE RID: 18414 RVA: 0x00078802 File Offset: 0x00076A02
		public PrerequisiteLevelVectorEnumerator(PrerequisiteLevelVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060047EF RID: 18415 RVA: 0x00078830 File Offset: 0x00076A30
		public PrerequisiteLevel Current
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
				return (PrerequisiteLevel)this.currentObject;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060047F0 RID: 18416 RVA: 0x0007888A File Offset: 0x00076A8A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047F1 RID: 18417 RVA: 0x00078894 File Offset: 0x00076A94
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

		// Token: 0x060047F2 RID: 18418 RVA: 0x000788F4 File Offset: 0x00076AF4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047F3 RID: 18419 RVA: 0x00078922 File Offset: 0x00076B22
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000725 RID: 1829
		private PrerequisiteLevelVector collectionRef;

		// Token: 0x04000726 RID: 1830
		private int currentIndex;

		// Token: 0x04000727 RID: 1831
		private object currentObject;

		// Token: 0x04000728 RID: 1832
		private int currentSize;
	}
}
