using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000267 RID: 615
public class TitleDataShortVector : IDisposable, IEnumerable, IEnumerable<MothershipTitleDataShort>
{
	// Token: 0x06003DD8 RID: 15832 RVA: 0x0006129F File Offset: 0x0005F49F
	internal TitleDataShortVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003DD9 RID: 15833 RVA: 0x000612BB File Offset: 0x0005F4BB
	internal static HandleRef getCPtr(TitleDataShortVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003DDA RID: 15834 RVA: 0x000612D2 File Offset: 0x0005F4D2
	internal static HandleRef swigRelease(TitleDataShortVector obj)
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

	// Token: 0x06003DDB RID: 15835 RVA: 0x0006130C File Offset: 0x0005F50C
	~TitleDataShortVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003DDC RID: 15836 RVA: 0x0006133C File Offset: 0x0005F53C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003DDD RID: 15837 RVA: 0x0006134C File Offset: 0x0005F54C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TitleDataShortVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003DDE RID: 15838 RVA: 0x000613C4 File Offset: 0x0005F5C4
	public TitleDataShortVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipTitleDataShort x = (MothershipTitleDataShort)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003DDF RID: 15839 RVA: 0x0006142C File Offset: 0x0005F62C
	public TitleDataShortVector(IEnumerable<MothershipTitleDataShort> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipTitleDataShort x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000578 RID: 1400
	// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x00061488 File Offset: 0x0005F688
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000579 RID: 1401
	// (get) Token: 0x06003DE1 RID: 15841 RVA: 0x0006148B File Offset: 0x0005F68B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700057A RID: 1402
	public MothershipTitleDataShort this[int index]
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

	// Token: 0x06003DE4 RID: 15844 RVA: 0x000614D1 File Offset: 0x0005F6D1
	public void Insert(int index, MothershipTitleDataShort value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003DE5 RID: 15845 RVA: 0x000614F8 File Offset: 0x0005F6F8
	public void InsertRange(int index, TitleDataShortVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003DE6 RID: 15846 RVA: 0x0006151F File Offset: 0x0005F71F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003DE7 RID: 15847 RVA: 0x00061548 File Offset: 0x0005F748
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

	// Token: 0x06003DE8 RID: 15848 RVA: 0x000615A8 File Offset: 0x0005F7A8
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

	// Token: 0x06003DE9 RID: 15849 RVA: 0x00061608 File Offset: 0x0005F808
	public void SetRange(int index, TitleDataShortVector values)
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

	// Token: 0x1700057B RID: 1403
	// (get) Token: 0x06003DEA RID: 15850 RVA: 0x0006165E File Offset: 0x0005F85E
	// (set) Token: 0x06003DEB RID: 15851 RVA: 0x00061666 File Offset: 0x0005F866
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

	// Token: 0x1700057C RID: 1404
	// (get) Token: 0x06003DEC RID: 15852 RVA: 0x00061687 File Offset: 0x0005F887
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x06003DED RID: 15853 RVA: 0x0006168F File Offset: 0x0005F88F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700057E RID: 1406
	// (get) Token: 0x06003DEE RID: 15854 RVA: 0x00061697 File Offset: 0x0005F897
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003DEF RID: 15855 RVA: 0x0006169A File Offset: 0x0005F89A
	public void CopyTo(MothershipTitleDataShort[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003DF0 RID: 15856 RVA: 0x000616AB File Offset: 0x0005F8AB
	public void CopyTo(MothershipTitleDataShort[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003DF1 RID: 15857 RVA: 0x000616BC File Offset: 0x0005F8BC
	public void CopyTo(int index, MothershipTitleDataShort[] array, int arrayIndex, int count)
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

	// Token: 0x06003DF2 RID: 15858 RVA: 0x00061780 File Offset: 0x0005F980
	public MothershipTitleDataShort[] ToArray()
	{
		MothershipTitleDataShort[] array = new MothershipTitleDataShort[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003DF3 RID: 15859 RVA: 0x000617A1 File Offset: 0x0005F9A1
	IEnumerator<MothershipTitleDataShort> IEnumerable<MothershipTitleDataShort>.GetEnumerator()
	{
		return new TitleDataShortVector.TitleDataShortVectorEnumerator(this);
	}

	// Token: 0x06003DF4 RID: 15860 RVA: 0x000617A9 File Offset: 0x0005F9A9
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new TitleDataShortVector.TitleDataShortVectorEnumerator(this);
	}

	// Token: 0x06003DF5 RID: 15861 RVA: 0x000617B1 File Offset: 0x0005F9B1
	public TitleDataShortVector.TitleDataShortVectorEnumerator GetEnumerator()
	{
		return new TitleDataShortVector.TitleDataShortVectorEnumerator(this);
	}

	// Token: 0x06003DF6 RID: 15862 RVA: 0x000617B9 File Offset: 0x0005F9B9
	public TitleDataShortVector() : this(MothershipApiPINVOKE.new_TitleDataShortVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003DF7 RID: 15863 RVA: 0x000617D4 File Offset: 0x0005F9D4
	public TitleDataShortVector(TitleDataShortVector other) : this(MothershipApiPINVOKE.new_TitleDataShortVector__SWIG_1(TitleDataShortVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003DF8 RID: 15864 RVA: 0x000617F5 File Offset: 0x0005F9F5
	public void Clear()
	{
		MothershipApiPINVOKE.TitleDataShortVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003DF9 RID: 15865 RVA: 0x0006180F File Offset: 0x0005FA0F
	public void Add(MothershipTitleDataShort x)
	{
		MothershipApiPINVOKE.TitleDataShortVector_Add(this.swigCPtr, MothershipTitleDataShort.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003DFA RID: 15866 RVA: 0x0006182F File Offset: 0x0005FA2F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.TitleDataShortVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003DFB RID: 15867 RVA: 0x00061849 File Offset: 0x0005FA49
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.TitleDataShortVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003DFC RID: 15868 RVA: 0x00061863 File Offset: 0x0005FA63
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.TitleDataShortVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003DFD RID: 15869 RVA: 0x0006187D File Offset: 0x0005FA7D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.TitleDataShortVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003DFE RID: 15870 RVA: 0x00061898 File Offset: 0x0005FA98
	public TitleDataShortVector(int capacity) : this(MothershipApiPINVOKE.new_TitleDataShortVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003DFF RID: 15871 RVA: 0x000618B4 File Offset: 0x0005FAB4
	private MothershipTitleDataShort getitemcopy(int index)
	{
		MothershipTitleDataShort result = new MothershipTitleDataShort(MothershipApiPINVOKE.TitleDataShortVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E00 RID: 15872 RVA: 0x000618D5 File Offset: 0x0005FAD5
	private MothershipTitleDataShort getitem(int index)
	{
		MothershipTitleDataShort result = new MothershipTitleDataShort(MothershipApiPINVOKE.TitleDataShortVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E01 RID: 15873 RVA: 0x000618F6 File Offset: 0x0005FAF6
	private void setitem(int index, MothershipTitleDataShort val)
	{
		MothershipApiPINVOKE.TitleDataShortVector_setitem(this.swigCPtr, index, MothershipTitleDataShort.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E02 RID: 15874 RVA: 0x00061917 File Offset: 0x0005FB17
	public void AddRange(TitleDataShortVector values)
	{
		MothershipApiPINVOKE.TitleDataShortVector_AddRange(this.swigCPtr, TitleDataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E03 RID: 15875 RVA: 0x00061937 File Offset: 0x0005FB37
	private void _insert(int index, MothershipTitleDataShort x)
	{
		MothershipApiPINVOKE.TitleDataShortVector__insert(this.swigCPtr, index, MothershipTitleDataShort.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E04 RID: 15876 RVA: 0x00061958 File Offset: 0x0005FB58
	private void _insertRange(int index, TitleDataShortVector values)
	{
		MothershipApiPINVOKE.TitleDataShortVector__insertRange(this.swigCPtr, index, TitleDataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E05 RID: 15877 RVA: 0x00061979 File Offset: 0x0005FB79
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.TitleDataShortVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E06 RID: 15878 RVA: 0x00061994 File Offset: 0x0005FB94
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.TitleDataShortVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E07 RID: 15879 RVA: 0x000619B0 File Offset: 0x0005FBB0
	public void Reverse()
	{
		MothershipApiPINVOKE.TitleDataShortVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E08 RID: 15880 RVA: 0x000619CA File Offset: 0x0005FBCA
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.TitleDataShortVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E09 RID: 15881 RVA: 0x000619E6 File Offset: 0x0005FBE6
	private void _setRange(int index, TitleDataShortVector values)
	{
		MothershipApiPINVOKE.TitleDataShortVector__setRange(this.swigCPtr, index, TitleDataShortVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400055F RID: 1375
	private HandleRef swigCPtr;

	// Token: 0x04000560 RID: 1376
	protected bool swigCMemOwn;

	// Token: 0x020003D0 RID: 976
	public sealed class TitleDataShortVectorEnumerator : IEnumerator, IEnumerator<MothershipTitleDataShort>, IDisposable
	{
		// Token: 0x060048B2 RID: 18610 RVA: 0x000799C2 File Offset: 0x00077BC2
		public TitleDataShortVectorEnumerator(TitleDataShortVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060048B3 RID: 18611 RVA: 0x000799F0 File Offset: 0x00077BF0
		public MothershipTitleDataShort Current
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
				return (MothershipTitleDataShort)this.currentObject;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060048B4 RID: 18612 RVA: 0x00079A4A File Offset: 0x00077C4A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x00079A54 File Offset: 0x00077C54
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

		// Token: 0x060048B6 RID: 18614 RVA: 0x00079AB4 File Offset: 0x00077CB4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048B7 RID: 18615 RVA: 0x00079AE2 File Offset: 0x00077CE2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000763 RID: 1891
		private TitleDataShortVector collectionRef;

		// Token: 0x04000764 RID: 1892
		private int currentIndex;

		// Token: 0x04000765 RID: 1893
		private object currentObject;

		// Token: 0x04000766 RID: 1894
		private int currentSize;
	}
}
