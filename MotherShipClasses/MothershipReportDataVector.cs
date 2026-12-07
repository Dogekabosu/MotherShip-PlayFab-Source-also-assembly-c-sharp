using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001B4 RID: 436
public class MothershipReportDataVector : IDisposable, IEnumerable, IEnumerable<MothershipReportData>
{
	// Token: 0x0600320A RID: 12810 RVA: 0x00043076 File Offset: 0x00041276
	internal MothershipReportDataVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600320B RID: 12811 RVA: 0x00043092 File Offset: 0x00041292
	internal static HandleRef getCPtr(MothershipReportDataVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600320C RID: 12812 RVA: 0x000430A9 File Offset: 0x000412A9
	internal static HandleRef swigRelease(MothershipReportDataVector obj)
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

	// Token: 0x0600320D RID: 12813 RVA: 0x000430E0 File Offset: 0x000412E0
	~MothershipReportDataVector()
	{
		this.Dispose(false);
	}

	// Token: 0x0600320E RID: 12814 RVA: 0x00043110 File Offset: 0x00041310
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600320F RID: 12815 RVA: 0x00043120 File Offset: 0x00041320
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipReportDataVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003210 RID: 12816 RVA: 0x00043198 File Offset: 0x00041398
	public MothershipReportDataVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipReportData x = (MothershipReportData)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003211 RID: 12817 RVA: 0x00043200 File Offset: 0x00041400
	public MothershipReportDataVector(IEnumerable<MothershipReportData> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipReportData x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000380 RID: 896
	// (get) Token: 0x06003212 RID: 12818 RVA: 0x0004325C File Offset: 0x0004145C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x06003213 RID: 12819 RVA: 0x0004325F File Offset: 0x0004145F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000382 RID: 898
	public MothershipReportData this[int index]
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

	// Token: 0x06003216 RID: 12822 RVA: 0x000432A5 File Offset: 0x000414A5
	public void Insert(int index, MothershipReportData value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003217 RID: 12823 RVA: 0x000432CC File Offset: 0x000414CC
	public void InsertRange(int index, MothershipReportDataVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003218 RID: 12824 RVA: 0x000432F3 File Offset: 0x000414F3
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003219 RID: 12825 RVA: 0x0004331C File Offset: 0x0004151C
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

	// Token: 0x0600321A RID: 12826 RVA: 0x0004337C File Offset: 0x0004157C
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

	// Token: 0x0600321B RID: 12827 RVA: 0x000433DC File Offset: 0x000415DC
	public void SetRange(int index, MothershipReportDataVector values)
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

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x0600321C RID: 12828 RVA: 0x00043432 File Offset: 0x00041632
	// (set) Token: 0x0600321D RID: 12829 RVA: 0x0004343A File Offset: 0x0004163A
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

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x0600321E RID: 12830 RVA: 0x0004345B File Offset: 0x0004165B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x0600321F RID: 12831 RVA: 0x00043463 File Offset: 0x00041663
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06003220 RID: 12832 RVA: 0x0004346B File Offset: 0x0004166B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003221 RID: 12833 RVA: 0x0004346E File Offset: 0x0004166E
	public void CopyTo(MothershipReportData[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003222 RID: 12834 RVA: 0x0004347F File Offset: 0x0004167F
	public void CopyTo(MothershipReportData[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x00043490 File Offset: 0x00041690
	public void CopyTo(int index, MothershipReportData[] array, int arrayIndex, int count)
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

	// Token: 0x06003224 RID: 12836 RVA: 0x00043554 File Offset: 0x00041754
	public MothershipReportData[] ToArray()
	{
		MothershipReportData[] array = new MothershipReportData[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x00043575 File Offset: 0x00041775
	IEnumerator<MothershipReportData> IEnumerable<MothershipReportData>.GetEnumerator()
	{
		return new MothershipReportDataVector.MothershipReportDataVectorEnumerator(this);
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x0004357D File Offset: 0x0004177D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new MothershipReportDataVector.MothershipReportDataVectorEnumerator(this);
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x00043585 File Offset: 0x00041785
	public MothershipReportDataVector.MothershipReportDataVectorEnumerator GetEnumerator()
	{
		return new MothershipReportDataVector.MothershipReportDataVectorEnumerator(this);
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x0004358D File Offset: 0x0004178D
	public MothershipReportDataVector() : this(MothershipApiPINVOKE.new_MothershipReportDataVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003229 RID: 12841 RVA: 0x000435A8 File Offset: 0x000417A8
	public MothershipReportDataVector(MothershipReportDataVector other) : this(MothershipApiPINVOKE.new_MothershipReportDataVector__SWIG_1(MothershipReportDataVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600322A RID: 12842 RVA: 0x000435C9 File Offset: 0x000417C9
	public void Clear()
	{
		MothershipApiPINVOKE.MothershipReportDataVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x000435E3 File Offset: 0x000417E3
	public void Add(MothershipReportData x)
	{
		MothershipApiPINVOKE.MothershipReportDataVector_Add(this.swigCPtr, MothershipReportData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600322C RID: 12844 RVA: 0x00043603 File Offset: 0x00041803
	private uint size()
	{
		uint result = MothershipApiPINVOKE.MothershipReportDataVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600322D RID: 12845 RVA: 0x0004361D File Offset: 0x0004181D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.MothershipReportDataVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x00043637 File Offset: 0x00041837
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.MothershipReportDataVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600322F RID: 12847 RVA: 0x00043651 File Offset: 0x00041851
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.MothershipReportDataVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003230 RID: 12848 RVA: 0x0004366C File Offset: 0x0004186C
	public MothershipReportDataVector(int capacity) : this(MothershipApiPINVOKE.new_MothershipReportDataVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003231 RID: 12849 RVA: 0x00043688 File Offset: 0x00041888
	private MothershipReportData getitemcopy(int index)
	{
		MothershipReportData result = new MothershipReportData(MothershipApiPINVOKE.MothershipReportDataVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x000436A9 File Offset: 0x000418A9
	private MothershipReportData getitem(int index)
	{
		MothershipReportData result = new MothershipReportData(MothershipApiPINVOKE.MothershipReportDataVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003233 RID: 12851 RVA: 0x000436CA File Offset: 0x000418CA
	private void setitem(int index, MothershipReportData val)
	{
		MothershipApiPINVOKE.MothershipReportDataVector_setitem(this.swigCPtr, index, MothershipReportData.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003234 RID: 12852 RVA: 0x000436EB File Offset: 0x000418EB
	public void AddRange(MothershipReportDataVector values)
	{
		MothershipApiPINVOKE.MothershipReportDataVector_AddRange(this.swigCPtr, MothershipReportDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003235 RID: 12853 RVA: 0x0004370B File Offset: 0x0004190B
	private void _insert(int index, MothershipReportData x)
	{
		MothershipApiPINVOKE.MothershipReportDataVector__insert(this.swigCPtr, index, MothershipReportData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003236 RID: 12854 RVA: 0x0004372C File Offset: 0x0004192C
	private void _insertRange(int index, MothershipReportDataVector values)
	{
		MothershipApiPINVOKE.MothershipReportDataVector__insertRange(this.swigCPtr, index, MothershipReportDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003237 RID: 12855 RVA: 0x0004374D File Offset: 0x0004194D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.MothershipReportDataVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x00043768 File Offset: 0x00041968
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.MothershipReportDataVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003239 RID: 12857 RVA: 0x00043784 File Offset: 0x00041984
	public void Reverse()
	{
		MothershipApiPINVOKE.MothershipReportDataVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600323A RID: 12858 RVA: 0x0004379E File Offset: 0x0004199E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.MothershipReportDataVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600323B RID: 12859 RVA: 0x000437BA File Offset: 0x000419BA
	private void _setRange(int index, MothershipReportDataVector values)
	{
		MothershipApiPINVOKE.MothershipReportDataVector__setRange(this.swigCPtr, index, MothershipReportDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003EA RID: 1002
	private HandleRef swigCPtr;

	// Token: 0x040003EB RID: 1003
	protected bool swigCMemOwn;

	// Token: 0x02000392 RID: 914
	public sealed class MothershipReportDataVectorEnumerator : IEnumerator, IEnumerator<MothershipReportData>, IDisposable
	{
		// Token: 0x06004786 RID: 18310 RVA: 0x00077932 File Offset: 0x00075B32
		public MothershipReportDataVectorEnumerator(MothershipReportDataVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06004787 RID: 18311 RVA: 0x00077960 File Offset: 0x00075B60
		public MothershipReportData Current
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
				return (MothershipReportData)this.currentObject;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06004788 RID: 18312 RVA: 0x000779BA File Offset: 0x00075BBA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004789 RID: 18313 RVA: 0x000779C4 File Offset: 0x00075BC4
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

		// Token: 0x0600478A RID: 18314 RVA: 0x00077A24 File Offset: 0x00075C24
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600478B RID: 18315 RVA: 0x00077A52 File Offset: 0x00075C52
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006F2 RID: 1778
		private MothershipReportDataVector collectionRef;

		// Token: 0x040006F3 RID: 1779
		private int currentIndex;

		// Token: 0x040006F4 RID: 1780
		private object currentObject;

		// Token: 0x040006F5 RID: 1781
		private int currentSize;
	}
}
