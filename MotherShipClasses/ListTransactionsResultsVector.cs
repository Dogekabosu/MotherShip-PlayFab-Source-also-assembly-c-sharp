using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000161 RID: 353
public class ListTransactionsResultsVector : IDisposable, IEnumerable, IEnumerable<MothershipTransactionCatalogItem>
{
	// Token: 0x060010AA RID: 4266 RVA: 0x00034038 File Offset: 0x00032238
	internal ListTransactionsResultsVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x00034054 File Offset: 0x00032254
	internal static HandleRef getCPtr(ListTransactionsResultsVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x0003406B File Offset: 0x0003226B
	internal static HandleRef swigRelease(ListTransactionsResultsVector obj)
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

	// Token: 0x060010AD RID: 4269 RVA: 0x000340A4 File Offset: 0x000322A4
	~ListTransactionsResultsVector()
	{
		this.Dispose(false);
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x000340D4 File Offset: 0x000322D4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x000340E4 File Offset: 0x000322E4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTransactionsResultsVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x0003415C File Offset: 0x0003235C
	public ListTransactionsResultsVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipTransactionCatalogItem x = (MothershipTransactionCatalogItem)obj;
			this.Add(x);
		}
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x000341C4 File Offset: 0x000323C4
	public ListTransactionsResultsVector(IEnumerable<MothershipTransactionCatalogItem> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipTransactionCatalogItem x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x060010B2 RID: 4274 RVA: 0x00034220 File Offset: 0x00032420
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x060010B3 RID: 4275 RVA: 0x00034223 File Offset: 0x00032423
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000252 RID: 594
	public MothershipTransactionCatalogItem this[int index]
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

	// Token: 0x060010B6 RID: 4278 RVA: 0x00034269 File Offset: 0x00032469
	public void Insert(int index, MothershipTransactionCatalogItem value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00034290 File Offset: 0x00032490
	public void InsertRange(int index, ListTransactionsResultsVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x000342B7 File Offset: 0x000324B7
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x000342E0 File Offset: 0x000324E0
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

	// Token: 0x060010BA RID: 4282 RVA: 0x00034340 File Offset: 0x00032540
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

	// Token: 0x060010BB RID: 4283 RVA: 0x000343A0 File Offset: 0x000325A0
	public void SetRange(int index, ListTransactionsResultsVector values)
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

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x060010BC RID: 4284 RVA: 0x000343F6 File Offset: 0x000325F6
	// (set) Token: 0x060010BD RID: 4285 RVA: 0x000343FE File Offset: 0x000325FE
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

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x060010BE RID: 4286 RVA: 0x0003441F File Offset: 0x0003261F
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x060010BF RID: 4287 RVA: 0x00034427 File Offset: 0x00032627
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0003442F File Offset: 0x0003262F
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x00034432 File Offset: 0x00032632
	public void CopyTo(MothershipTransactionCatalogItem[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00034443 File Offset: 0x00032643
	public void CopyTo(MothershipTransactionCatalogItem[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x00034454 File Offset: 0x00032654
	public void CopyTo(int index, MothershipTransactionCatalogItem[] array, int arrayIndex, int count)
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

	// Token: 0x060010C4 RID: 4292 RVA: 0x00034518 File Offset: 0x00032718
	public MothershipTransactionCatalogItem[] ToArray()
	{
		MothershipTransactionCatalogItem[] array = new MothershipTransactionCatalogItem[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x00034539 File Offset: 0x00032739
	IEnumerator<MothershipTransactionCatalogItem> IEnumerable<MothershipTransactionCatalogItem>.GetEnumerator()
	{
		return new ListTransactionsResultsVector.ListTransactionsResultsVectorEnumerator(this);
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x00034541 File Offset: 0x00032741
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ListTransactionsResultsVector.ListTransactionsResultsVectorEnumerator(this);
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x00034549 File Offset: 0x00032749
	public ListTransactionsResultsVector.ListTransactionsResultsVectorEnumerator GetEnumerator()
	{
		return new ListTransactionsResultsVector.ListTransactionsResultsVectorEnumerator(this);
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x00034551 File Offset: 0x00032751
	public ListTransactionsResultsVector() : this(MothershipApiPINVOKE.new_ListTransactionsResultsVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0003456C File Offset: 0x0003276C
	public ListTransactionsResultsVector(ListTransactionsResultsVector other) : this(MothershipApiPINVOKE.new_ListTransactionsResultsVector__SWIG_1(ListTransactionsResultsVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x0003458D File Offset: 0x0003278D
	public void Clear()
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x000345A7 File Offset: 0x000327A7
	public void Add(MothershipTransactionCatalogItem x)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector_Add(this.swigCPtr, MothershipTransactionCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x000345C7 File Offset: 0x000327C7
	private uint size()
	{
		uint result = MothershipApiPINVOKE.ListTransactionsResultsVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x000345E1 File Offset: 0x000327E1
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.ListTransactionsResultsVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x000345FB File Offset: 0x000327FB
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.ListTransactionsResultsVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x00034615 File Offset: 0x00032815
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x00034630 File Offset: 0x00032830
	public ListTransactionsResultsVector(int capacity) : this(MothershipApiPINVOKE.new_ListTransactionsResultsVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x0003464C File Offset: 0x0003284C
	private MothershipTransactionCatalogItem getitemcopy(int index)
	{
		MothershipTransactionCatalogItem result = new MothershipTransactionCatalogItem(MothershipApiPINVOKE.ListTransactionsResultsVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0003466D File Offset: 0x0003286D
	private MothershipTransactionCatalogItem getitem(int index)
	{
		MothershipTransactionCatalogItem result = new MothershipTransactionCatalogItem(MothershipApiPINVOKE.ListTransactionsResultsVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x0003468E File Offset: 0x0003288E
	private void setitem(int index, MothershipTransactionCatalogItem val)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector_setitem(this.swigCPtr, index, MothershipTransactionCatalogItem.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x000346AF File Offset: 0x000328AF
	public void AddRange(ListTransactionsResultsVector values)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector_AddRange(this.swigCPtr, ListTransactionsResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x000346CF File Offset: 0x000328CF
	private void _insert(int index, MothershipTransactionCatalogItem x)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector__insert(this.swigCPtr, index, MothershipTransactionCatalogItem.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x000346F0 File Offset: 0x000328F0
	private void _insertRange(int index, ListTransactionsResultsVector values)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector__insertRange(this.swigCPtr, index, ListTransactionsResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00034711 File Offset: 0x00032911
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x0003472C File Offset: 0x0003292C
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x00034748 File Offset: 0x00032948
	public void Reverse()
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x00034762 File Offset: 0x00032962
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x0003477E File Offset: 0x0003297E
	private void _setRange(int index, ListTransactionsResultsVector values)
	{
		MothershipApiPINVOKE.ListTransactionsResultsVector__setRange(this.swigCPtr, index, ListTransactionsResultsVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400032D RID: 813
	private HandleRef swigCPtr;

	// Token: 0x0400032E RID: 814
	protected bool swigCMemOwn;

	// Token: 0x0200037C RID: 892
	public sealed class ListTransactionsResultsVectorEnumerator : IEnumerator, IEnumerator<MothershipTransactionCatalogItem>, IDisposable
	{
		// Token: 0x06004703 RID: 18179 RVA: 0x0007697A File Offset: 0x00074B7A
		public ListTransactionsResultsVectorEnumerator(ListTransactionsResultsVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06004704 RID: 18180 RVA: 0x000769A8 File Offset: 0x00074BA8
		public MothershipTransactionCatalogItem Current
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
				return (MothershipTransactionCatalogItem)this.currentObject;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06004705 RID: 18181 RVA: 0x00076A02 File Offset: 0x00074C02
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x00076A0C File Offset: 0x00074C0C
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

		// Token: 0x06004707 RID: 18183 RVA: 0x00076A6C File Offset: 0x00074C6C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004708 RID: 18184 RVA: 0x00076A9A File Offset: 0x00074C9A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006BE RID: 1726
		private ListTransactionsResultsVector collectionRef;

		// Token: 0x040006BF RID: 1727
		private int currentIndex;

		// Token: 0x040006C0 RID: 1728
		private object currentObject;

		// Token: 0x040006C1 RID: 1729
		private int currentSize;
	}
}
