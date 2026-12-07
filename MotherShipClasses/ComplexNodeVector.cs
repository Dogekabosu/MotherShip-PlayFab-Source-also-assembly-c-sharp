using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000034 RID: 52
public class ComplexNodeVector : IDisposable, IEnumerable, IEnumerable<SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t>
{
	// Token: 0x060002B9 RID: 697 RVA: 0x00009EC0 File Offset: 0x000080C0
	internal ComplexNodeVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00009EDC File Offset: 0x000080DC
	internal static HandleRef getCPtr(ComplexNodeVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00009EF3 File Offset: 0x000080F3
	internal static HandleRef swigRelease(ComplexNodeVector obj)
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

	// Token: 0x060002BC RID: 700 RVA: 0x00009F2C File Offset: 0x0000812C
	~ComplexNodeVector()
	{
		this.Dispose(false);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00009F5C File Offset: 0x0000815C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060002BE RID: 702 RVA: 0x00009F6C File Offset: 0x0000816C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ComplexNodeVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060002BF RID: 703 RVA: 0x00009FE4 File Offset: 0x000081E4
	public ComplexNodeVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t x = (SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t)obj;
			this.Add(x);
		}
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x0000A04C File Offset: 0x0000824C
	public ComplexNodeVector(IEnumerable<SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000A0A8 File Offset: 0x000082A8
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000A0AB File Offset: 0x000082AB
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700005C RID: 92
	public SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t this[int index]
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

	// Token: 0x060002C5 RID: 709 RVA: 0x0000A0F1 File Offset: 0x000082F1
	public void Insert(int index, SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0000A118 File Offset: 0x00008318
	public void InsertRange(int index, ComplexNodeVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x0000A13F File Offset: 0x0000833F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0000A168 File Offset: 0x00008368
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

	// Token: 0x060002C9 RID: 713 RVA: 0x0000A1C8 File Offset: 0x000083C8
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

	// Token: 0x060002CA RID: 714 RVA: 0x0000A228 File Offset: 0x00008428
	public void SetRange(int index, ComplexNodeVector values)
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

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x060002CB RID: 715 RVA: 0x0000A27E File Offset: 0x0000847E
	// (set) Token: 0x060002CC RID: 716 RVA: 0x0000A286 File Offset: 0x00008486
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

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x060002CD RID: 717 RVA: 0x0000A2A7 File Offset: 0x000084A7
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x060002CE RID: 718 RVA: 0x0000A2AF File Offset: 0x000084AF
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x060002CF RID: 719 RVA: 0x0000A2B7 File Offset: 0x000084B7
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0000A2BA File Offset: 0x000084BA
	public void CopyTo(SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0000A2CB File Offset: 0x000084CB
	public void CopyTo(SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x0000A2DC File Offset: 0x000084DC
	public void CopyTo(int index, SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t[] array, int arrayIndex, int count)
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

	// Token: 0x060002D3 RID: 723 RVA: 0x0000A3A0 File Offset: 0x000085A0
	public SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t[] ToArray()
	{
		SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t[] array = new SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x0000A3C1 File Offset: 0x000085C1
	IEnumerator<SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t> IEnumerable<SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t>.GetEnumerator()
	{
		return new ComplexNodeVector.ComplexNodeVectorEnumerator(this);
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x0000A3C9 File Offset: 0x000085C9
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ComplexNodeVector.ComplexNodeVectorEnumerator(this);
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x0000A3D1 File Offset: 0x000085D1
	public ComplexNodeVector.ComplexNodeVectorEnumerator GetEnumerator()
	{
		return new ComplexNodeVector.ComplexNodeVectorEnumerator(this);
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x0000A3D9 File Offset: 0x000085D9
	public ComplexNodeVector() : this(MothershipApiPINVOKE.new_ComplexNodeVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x0000A3F4 File Offset: 0x000085F4
	public ComplexNodeVector(ComplexNodeVector other) : this(MothershipApiPINVOKE.new_ComplexNodeVector__SWIG_1(ComplexNodeVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x0000A415 File Offset: 0x00008615
	public void Clear()
	{
		MothershipApiPINVOKE.ComplexNodeVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002DA RID: 730 RVA: 0x0000A42F File Offset: 0x0000862F
	public void Add(SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t x)
	{
		MothershipApiPINVOKE.ComplexNodeVector_Add(this.swigCPtr, SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002DB RID: 731 RVA: 0x0000A44F File Offset: 0x0000864F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ComplexNodeVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002DC RID: 732 RVA: 0x0000A469 File Offset: 0x00008669
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ComplexNodeVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0000A483 File Offset: 0x00008683
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ComplexNodeVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002DE RID: 734 RVA: 0x0000A49D File Offset: 0x0000869D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ComplexNodeVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0000A4B8 File Offset: 0x000086B8
	public ComplexNodeVector(int capacity) : this(MothershipApiPINVOKE.new_ComplexNodeVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0000A4D4 File Offset: 0x000086D4
	private SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t getitemcopy(int index)
	{
		SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t result = new SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t(MothershipApiPINVOKE.ComplexNodeVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0000A4F5 File Offset: 0x000086F5
	private SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t getitem(int index)
	{
		SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t result = new SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t(MothershipApiPINVOKE.ComplexNodeVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x0000A516 File Offset: 0x00008716
	private void setitem(int index, SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t val)
	{
		MothershipApiPINVOKE.ComplexNodeVector_setitem(this.swigCPtr, index, SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x0000A537 File Offset: 0x00008737
	public void AddRange(ComplexNodeVector values)
	{
		MothershipApiPINVOKE.ComplexNodeVector_AddRange(this.swigCPtr, ComplexNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x0000A557 File Offset: 0x00008757
	private void _insert(int index, SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t x)
	{
		MothershipApiPINVOKE.ComplexNodeVector__insert(this.swigCPtr, index, SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0000A578 File Offset: 0x00008778
	private void _insertRange(int index, ComplexNodeVector values)
	{
		MothershipApiPINVOKE.ComplexNodeVector__insertRange(this.swigCPtr, index, ComplexNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x0000A599 File Offset: 0x00008799
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ComplexNodeVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x0000A5B4 File Offset: 0x000087B4
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ComplexNodeVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x0000A5D0 File Offset: 0x000087D0
	public void Reverse()
	{
		MothershipApiPINVOKE.ComplexNodeVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x0000A5EA File Offset: 0x000087EA
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ComplexNodeVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060002EA RID: 746 RVA: 0x0000A606 File Offset: 0x00008806
	private void _setRange(int index, ComplexNodeVector values)
	{
		MothershipApiPINVOKE.ComplexNodeVector__setRange(this.swigCPtr, index, ComplexNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400007C RID: 124
	private HandleRef swigCPtr;

	// Token: 0x0400007D RID: 125
	protected bool swigCMemOwn;

	// Token: 0x0200030C RID: 780
	public sealed class ComplexNodeVectorEnumerator : IEnumerator, IEnumerator<SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t>, IDisposable
	{
		// Token: 0x0600452D RID: 17709 RVA: 0x00075C3A File Offset: 0x00073E3A
		public ComplexNodeVectorEnumerator(ComplexNodeVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x0600452E RID: 17710 RVA: 0x00075C68 File Offset: 0x00073E68
		public SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t Current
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
				return (SWIGTYPE_p_std__variantT_MothershipApiShared__NodeReference_MothershipApiShared__ComplexPrerequisiteNodes_t)this.currentObject;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x00075CC2 File Offset: 0x00073EC2
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004530 RID: 17712 RVA: 0x00075CCC File Offset: 0x00073ECC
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

		// Token: 0x06004531 RID: 17713 RVA: 0x00075D2C File Offset: 0x00073F2C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004532 RID: 17714 RVA: 0x00075D5A File Offset: 0x00073F5A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000691 RID: 1681
		private ComplexNodeVector collectionRef;

		// Token: 0x04000692 RID: 1682
		private int currentIndex;

		// Token: 0x04000693 RID: 1683
		private object currentObject;

		// Token: 0x04000694 RID: 1684
		private int currentSize;
	}
}
