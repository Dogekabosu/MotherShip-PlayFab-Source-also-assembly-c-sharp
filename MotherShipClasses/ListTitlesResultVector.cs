using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200015C RID: 348
public class ListTitlesResultVector : IDisposable, IEnumerable, IEnumerable<TitleResult>
{
	// Token: 0x06001055 RID: 4181 RVA: 0x000331B4 File Offset: 0x000313B4
	internal ListTitlesResultVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x000331D0 File Offset: 0x000313D0
	internal static HandleRef getCPtr(ListTitlesResultVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x000331E7 File Offset: 0x000313E7
	internal static HandleRef swigRelease(ListTitlesResultVector obj)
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

	// Token: 0x06001058 RID: 4184 RVA: 0x00033220 File Offset: 0x00031420
	~ListTitlesResultVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x00033250 File Offset: 0x00031450
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x00033260 File Offset: 0x00031460
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTitlesResultVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x000332D8 File Offset: 0x000314D8
	public ListTitlesResultVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			TitleResult x = (TitleResult)obj;
			this.Add(x);
		}
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x00033340 File Offset: 0x00031540
	public ListTitlesResultVector(IEnumerable<TitleResult> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (TitleResult x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x0600105D RID: 4189 RVA: 0x0003339C File Offset: 0x0003159C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x0600105E RID: 4190 RVA: 0x0003339F File Offset: 0x0003159F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000248 RID: 584
	public TitleResult this[int index]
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

	// Token: 0x06001061 RID: 4193 RVA: 0x000333E5 File Offset: 0x000315E5
	public void Insert(int index, TitleResult value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x0003340C File Offset: 0x0003160C
	public void InsertRange(int index, ListTitlesResultVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x00033433 File Offset: 0x00031633
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x0003345C File Offset: 0x0003165C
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

	// Token: 0x06001065 RID: 4197 RVA: 0x000334BC File Offset: 0x000316BC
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

	// Token: 0x06001066 RID: 4198 RVA: 0x0003351C File Offset: 0x0003171C
	public void SetRange(int index, ListTitlesResultVector values)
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

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06001067 RID: 4199 RVA: 0x00033572 File Offset: 0x00031772
	// (set) Token: 0x06001068 RID: 4200 RVA: 0x0003357A File Offset: 0x0003177A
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

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x06001069 RID: 4201 RVA: 0x0003359B File Offset: 0x0003179B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x0600106A RID: 4202 RVA: 0x000335A3 File Offset: 0x000317A3
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x0600106B RID: 4203 RVA: 0x000335AB File Offset: 0x000317AB
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x000335AE File Offset: 0x000317AE
	public void CopyTo(TitleResult[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x000335BF File Offset: 0x000317BF
	public void CopyTo(TitleResult[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x000335D0 File Offset: 0x000317D0
	public void CopyTo(int index, TitleResult[] array, int arrayIndex, int count)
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

	// Token: 0x0600106F RID: 4207 RVA: 0x00033694 File Offset: 0x00031894
	public TitleResult[] ToArray()
	{
		TitleResult[] array = new TitleResult[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x000336B5 File Offset: 0x000318B5
	IEnumerator<TitleResult> IEnumerable<TitleResult>.GetEnumerator()
	{
		return new ListTitlesResultVector.ListTitlesResultVectorEnumerator(this);
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x000336BD File Offset: 0x000318BD
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ListTitlesResultVector.ListTitlesResultVectorEnumerator(this);
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x000336C5 File Offset: 0x000318C5
	public ListTitlesResultVector.ListTitlesResultVectorEnumerator GetEnumerator()
	{
		return new ListTitlesResultVector.ListTitlesResultVectorEnumerator(this);
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x000336CD File Offset: 0x000318CD
	public ListTitlesResultVector() : this(MothershipApiPINVOKE.new_ListTitlesResultVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x000336E8 File Offset: 0x000318E8
	public ListTitlesResultVector(ListTitlesResultVector other) : this(MothershipApiPINVOKE.new_ListTitlesResultVector__SWIG_1(ListTitlesResultVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00033709 File Offset: 0x00031909
	public void Clear()
	{
		MothershipApiPINVOKE.ListTitlesResultVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x00033723 File Offset: 0x00031923
	public void Add(TitleResult x)
	{
		MothershipApiPINVOKE.ListTitlesResultVector_Add(this.swigCPtr, TitleResult.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00033743 File Offset: 0x00031943
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ListTitlesResultVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x0003375D File Offset: 0x0003195D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ListTitlesResultVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00033777 File Offset: 0x00031977
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ListTitlesResultVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x00033791 File Offset: 0x00031991
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ListTitlesResultVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x000337AC File Offset: 0x000319AC
	public ListTitlesResultVector(int capacity) : this(MothershipApiPINVOKE.new_ListTitlesResultVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x000337C8 File Offset: 0x000319C8
	private TitleResult getitemcopy(int index)
	{
		TitleResult result = new TitleResult(MothershipApiPINVOKE.ListTitlesResultVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x000337E9 File Offset: 0x000319E9
	private TitleResult getitem(int index)
	{
		TitleResult result = new TitleResult(MothershipApiPINVOKE.ListTitlesResultVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x0003380A File Offset: 0x00031A0A
	private void setitem(int index, TitleResult val)
	{
		MothershipApiPINVOKE.ListTitlesResultVector_setitem(this.swigCPtr, index, TitleResult.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x0003382B File Offset: 0x00031A2B
	public void AddRange(ListTitlesResultVector values)
	{
		MothershipApiPINVOKE.ListTitlesResultVector_AddRange(this.swigCPtr, ListTitlesResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x0003384B File Offset: 0x00031A4B
	private void _insert(int index, TitleResult x)
	{
		MothershipApiPINVOKE.ListTitlesResultVector__insert(this.swigCPtr, index, TitleResult.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x0003386C File Offset: 0x00031A6C
	private void _insertRange(int index, ListTitlesResultVector values)
	{
		MothershipApiPINVOKE.ListTitlesResultVector__insertRange(this.swigCPtr, index, ListTitlesResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x0003388D File Offset: 0x00031A8D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ListTitlesResultVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x000338A8 File Offset: 0x00031AA8
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ListTitlesResultVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x000338C4 File Offset: 0x00031AC4
	public void Reverse()
	{
		MothershipApiPINVOKE.ListTitlesResultVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x000338DE File Offset: 0x00031ADE
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ListTitlesResultVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x000338FA File Offset: 0x00031AFA
	private void _setRange(int index, ListTitlesResultVector values)
	{
		MothershipApiPINVOKE.ListTitlesResultVector__setRange(this.swigCPtr, index, ListTitlesResultVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000324 RID: 804
	private HandleRef swigCPtr;

	// Token: 0x04000325 RID: 805
	protected bool swigCMemOwn;

	// Token: 0x0200037A RID: 890
	public sealed class ListTitlesResultVectorEnumerator : IEnumerator, IEnumerator<TitleResult>, IDisposable
	{
		// Token: 0x060046F9 RID: 18169 RVA: 0x0007684A File Offset: 0x00074A4A
		public ListTitlesResultVectorEnumerator(ListTitlesResultVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060046FA RID: 18170 RVA: 0x00076878 File Offset: 0x00074A78
		public TitleResult Current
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
				return (TitleResult)this.currentObject;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060046FB RID: 18171 RVA: 0x000768D2 File Offset: 0x00074AD2
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x000768DC File Offset: 0x00074ADC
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

		// Token: 0x060046FD RID: 18173 RVA: 0x0007693C File Offset: 0x00074B3C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060046FE RID: 18174 RVA: 0x0007696A File Offset: 0x00074B6A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006BA RID: 1722
		private ListTitlesResultVector collectionRef;

		// Token: 0x040006BB RID: 1723
		private int currentIndex;

		// Token: 0x040006BC RID: 1724
		private object currentObject;

		// Token: 0x040006BD RID: 1725
		private int currentSize;
	}
}
