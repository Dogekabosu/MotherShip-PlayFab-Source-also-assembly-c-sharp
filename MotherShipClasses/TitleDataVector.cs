using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000268 RID: 616
public class TitleDataVector : IDisposable, IEnumerable, IEnumerable<MothershipTitleData>
{
	// Token: 0x06003E0A RID: 15882 RVA: 0x00061A07 File Offset: 0x0005FC07
	internal TitleDataVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003E0B RID: 15883 RVA: 0x00061A23 File Offset: 0x0005FC23
	internal static HandleRef getCPtr(TitleDataVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003E0C RID: 15884 RVA: 0x00061A3A File Offset: 0x0005FC3A
	internal static HandleRef swigRelease(TitleDataVector obj)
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

	// Token: 0x06003E0D RID: 15885 RVA: 0x00061A74 File Offset: 0x0005FC74
	~TitleDataVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003E0E RID: 15886 RVA: 0x00061AA4 File Offset: 0x0005FCA4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003E0F RID: 15887 RVA: 0x00061AB4 File Offset: 0x0005FCB4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TitleDataVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003E10 RID: 15888 RVA: 0x00061B2C File Offset: 0x0005FD2C
	public TitleDataVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipTitleData x = (MothershipTitleData)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003E11 RID: 15889 RVA: 0x00061B94 File Offset: 0x0005FD94
	public TitleDataVector(IEnumerable<MothershipTitleData> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipTitleData x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700057F RID: 1407
	// (get) Token: 0x06003E12 RID: 15890 RVA: 0x00061BF0 File Offset: 0x0005FDF0
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x06003E13 RID: 15891 RVA: 0x00061BF3 File Offset: 0x0005FDF3
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000581 RID: 1409
	public MothershipTitleData this[int index]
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

	// Token: 0x06003E16 RID: 15894 RVA: 0x00061C39 File Offset: 0x0005FE39
	public void Insert(int index, MothershipTitleData value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003E17 RID: 15895 RVA: 0x00061C60 File Offset: 0x0005FE60
	public void InsertRange(int index, TitleDataVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003E18 RID: 15896 RVA: 0x00061C87 File Offset: 0x0005FE87
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003E19 RID: 15897 RVA: 0x00061CB0 File Offset: 0x0005FEB0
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

	// Token: 0x06003E1A RID: 15898 RVA: 0x00061D10 File Offset: 0x0005FF10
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

	// Token: 0x06003E1B RID: 15899 RVA: 0x00061D70 File Offset: 0x0005FF70
	public void SetRange(int index, TitleDataVector values)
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

	// Token: 0x17000582 RID: 1410
	// (get) Token: 0x06003E1C RID: 15900 RVA: 0x00061DC6 File Offset: 0x0005FFC6
	// (set) Token: 0x06003E1D RID: 15901 RVA: 0x00061DCE File Offset: 0x0005FFCE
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

	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x06003E1E RID: 15902 RVA: 0x00061DEF File Offset: 0x0005FFEF
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x06003E1F RID: 15903 RVA: 0x00061DF7 File Offset: 0x0005FFF7
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x06003E20 RID: 15904 RVA: 0x00061DFF File Offset: 0x0005FFFF
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E21 RID: 15905 RVA: 0x00061E02 File Offset: 0x00060002
	public void CopyTo(MothershipTitleData[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003E22 RID: 15906 RVA: 0x00061E13 File Offset: 0x00060013
	public void CopyTo(MothershipTitleData[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003E23 RID: 15907 RVA: 0x00061E24 File Offset: 0x00060024
	public void CopyTo(int index, MothershipTitleData[] array, int arrayIndex, int count)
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

	// Token: 0x06003E24 RID: 15908 RVA: 0x00061EE8 File Offset: 0x000600E8
	public MothershipTitleData[] ToArray()
	{
		MothershipTitleData[] array = new MothershipTitleData[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003E25 RID: 15909 RVA: 0x00061F09 File Offset: 0x00060109
	IEnumerator<MothershipTitleData> IEnumerable<MothershipTitleData>.GetEnumerator()
	{
		return new TitleDataVector.TitleDataVectorEnumerator(this);
	}

	// Token: 0x06003E26 RID: 15910 RVA: 0x00061F11 File Offset: 0x00060111
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new TitleDataVector.TitleDataVectorEnumerator(this);
	}

	// Token: 0x06003E27 RID: 15911 RVA: 0x00061F19 File Offset: 0x00060119
	public TitleDataVector.TitleDataVectorEnumerator GetEnumerator()
	{
		return new TitleDataVector.TitleDataVectorEnumerator(this);
	}

	// Token: 0x06003E28 RID: 15912 RVA: 0x00061F21 File Offset: 0x00060121
	public TitleDataVector() : this(MothershipApiPINVOKE.new_TitleDataVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E29 RID: 15913 RVA: 0x00061F3C File Offset: 0x0006013C
	public TitleDataVector(TitleDataVector other) : this(MothershipApiPINVOKE.new_TitleDataVector__SWIG_1(TitleDataVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E2A RID: 15914 RVA: 0x00061F5D File Offset: 0x0006015D
	public void Clear()
	{
		MothershipApiPINVOKE.TitleDataVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E2B RID: 15915 RVA: 0x00061F77 File Offset: 0x00060177
	public void Add(MothershipTitleData x)
	{
		MothershipApiPINVOKE.TitleDataVector_Add(this.swigCPtr, MothershipTitleData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E2C RID: 15916 RVA: 0x00061F97 File Offset: 0x00060197
	private uint size()
	{
		uint result = MothershipApiPINVOKE.TitleDataVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E2D RID: 15917 RVA: 0x00061FB1 File Offset: 0x000601B1
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.TitleDataVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E2E RID: 15918 RVA: 0x00061FCB File Offset: 0x000601CB
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.TitleDataVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E2F RID: 15919 RVA: 0x00061FE5 File Offset: 0x000601E5
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.TitleDataVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E30 RID: 15920 RVA: 0x00062000 File Offset: 0x00060200
	public TitleDataVector(int capacity) : this(MothershipApiPINVOKE.new_TitleDataVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E31 RID: 15921 RVA: 0x0006201C File Offset: 0x0006021C
	private MothershipTitleData getitemcopy(int index)
	{
		MothershipTitleData result = new MothershipTitleData(MothershipApiPINVOKE.TitleDataVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E32 RID: 15922 RVA: 0x0006203D File Offset: 0x0006023D
	private MothershipTitleData getitem(int index)
	{
		MothershipTitleData result = new MothershipTitleData(MothershipApiPINVOKE.TitleDataVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003E33 RID: 15923 RVA: 0x0006205E File Offset: 0x0006025E
	private void setitem(int index, MothershipTitleData val)
	{
		MothershipApiPINVOKE.TitleDataVector_setitem(this.swigCPtr, index, MothershipTitleData.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E34 RID: 15924 RVA: 0x0006207F File Offset: 0x0006027F
	public void AddRange(TitleDataVector values)
	{
		MothershipApiPINVOKE.TitleDataVector_AddRange(this.swigCPtr, TitleDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E35 RID: 15925 RVA: 0x0006209F File Offset: 0x0006029F
	private void _insert(int index, MothershipTitleData x)
	{
		MothershipApiPINVOKE.TitleDataVector__insert(this.swigCPtr, index, MothershipTitleData.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E36 RID: 15926 RVA: 0x000620C0 File Offset: 0x000602C0
	private void _insertRange(int index, TitleDataVector values)
	{
		MothershipApiPINVOKE.TitleDataVector__insertRange(this.swigCPtr, index, TitleDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E37 RID: 15927 RVA: 0x000620E1 File Offset: 0x000602E1
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.TitleDataVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E38 RID: 15928 RVA: 0x000620FC File Offset: 0x000602FC
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.TitleDataVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E39 RID: 15929 RVA: 0x00062118 File Offset: 0x00060318
	public void Reverse()
	{
		MothershipApiPINVOKE.TitleDataVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E3A RID: 15930 RVA: 0x00062132 File Offset: 0x00060332
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.TitleDataVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003E3B RID: 15931 RVA: 0x0006214E File Offset: 0x0006034E
	private void _setRange(int index, TitleDataVector values)
	{
		MothershipApiPINVOKE.TitleDataVector__setRange(this.swigCPtr, index, TitleDataVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000561 RID: 1377
	private HandleRef swigCPtr;

	// Token: 0x04000562 RID: 1378
	protected bool swigCMemOwn;

	// Token: 0x020003D1 RID: 977
	public sealed class TitleDataVectorEnumerator : IEnumerator, IEnumerator<MothershipTitleData>, IDisposable
	{
		// Token: 0x060048B8 RID: 18616 RVA: 0x00079AF2 File Offset: 0x00077CF2
		public TitleDataVectorEnumerator(TitleDataVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060048B9 RID: 18617 RVA: 0x00079B20 File Offset: 0x00077D20
		public MothershipTitleData Current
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
				return (MothershipTitleData)this.currentObject;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060048BA RID: 18618 RVA: 0x00079B7A File Offset: 0x00077D7A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048BB RID: 18619 RVA: 0x00079B84 File Offset: 0x00077D84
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

		// Token: 0x060048BC RID: 18620 RVA: 0x00079BE4 File Offset: 0x00077DE4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x00079C12 File Offset: 0x00077E12
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000767 RID: 1895
		private TitleDataVector collectionRef;

		// Token: 0x04000768 RID: 1896
		private int currentIndex;

		// Token: 0x04000769 RID: 1897
		private object currentObject;

		// Token: 0x0400076A RID: 1898
		private int currentSize;
	}
}
