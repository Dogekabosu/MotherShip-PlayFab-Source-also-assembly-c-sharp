using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001D4 RID: 468
public class NormalizedOffersVector : IDisposable, IEnumerable, IEnumerable<MothershipNormalizedOffer>
{
	// Token: 0x0600347C RID: 13436 RVA: 0x00048C61 File Offset: 0x00046E61
	internal NormalizedOffersVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600347D RID: 13437 RVA: 0x00048C7D File Offset: 0x00046E7D
	internal static HandleRef getCPtr(NormalizedOffersVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600347E RID: 13438 RVA: 0x00048C94 File Offset: 0x00046E94
	internal static HandleRef swigRelease(NormalizedOffersVector obj)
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

	// Token: 0x0600347F RID: 13439 RVA: 0x00048CCC File Offset: 0x00046ECC
	~NormalizedOffersVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003480 RID: 13440 RVA: 0x00048CFC File Offset: 0x00046EFC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003481 RID: 13441 RVA: 0x00048D0C File Offset: 0x00046F0C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_NormalizedOffersVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003482 RID: 13442 RVA: 0x00048D84 File Offset: 0x00046F84
	public NormalizedOffersVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MothershipNormalizedOffer x = (MothershipNormalizedOffer)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003483 RID: 13443 RVA: 0x00048DEC File Offset: 0x00046FEC
	public NormalizedOffersVector(IEnumerable<MothershipNormalizedOffer> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MothershipNormalizedOffer x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x06003484 RID: 13444 RVA: 0x00048E48 File Offset: 0x00047048
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06003485 RID: 13445 RVA: 0x00048E4B File Offset: 0x0004704B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170003FF RID: 1023
	public MothershipNormalizedOffer this[int index]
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

	// Token: 0x06003488 RID: 13448 RVA: 0x00048E91 File Offset: 0x00047091
	public void Insert(int index, MothershipNormalizedOffer value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003489 RID: 13449 RVA: 0x00048EB8 File Offset: 0x000470B8
	public void InsertRange(int index, NormalizedOffersVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600348A RID: 13450 RVA: 0x00048EDF File Offset: 0x000470DF
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x0600348B RID: 13451 RVA: 0x00048F08 File Offset: 0x00047108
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

	// Token: 0x0600348C RID: 13452 RVA: 0x00048F68 File Offset: 0x00047168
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

	// Token: 0x0600348D RID: 13453 RVA: 0x00048FC8 File Offset: 0x000471C8
	public void SetRange(int index, NormalizedOffersVector values)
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

	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x0600348E RID: 13454 RVA: 0x0004901E File Offset: 0x0004721E
	// (set) Token: 0x0600348F RID: 13455 RVA: 0x00049026 File Offset: 0x00047226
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

	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x06003490 RID: 13456 RVA: 0x00049047 File Offset: 0x00047247
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x06003491 RID: 13457 RVA: 0x0004904F File Offset: 0x0004724F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x06003492 RID: 13458 RVA: 0x00049057 File Offset: 0x00047257
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003493 RID: 13459 RVA: 0x0004905A File Offset: 0x0004725A
	public void CopyTo(MothershipNormalizedOffer[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003494 RID: 13460 RVA: 0x0004906B File Offset: 0x0004726B
	public void CopyTo(MothershipNormalizedOffer[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003495 RID: 13461 RVA: 0x0004907C File Offset: 0x0004727C
	public void CopyTo(int index, MothershipNormalizedOffer[] array, int arrayIndex, int count)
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

	// Token: 0x06003496 RID: 13462 RVA: 0x00049140 File Offset: 0x00047340
	public MothershipNormalizedOffer[] ToArray()
	{
		MothershipNormalizedOffer[] array = new MothershipNormalizedOffer[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003497 RID: 13463 RVA: 0x00049161 File Offset: 0x00047361
	IEnumerator<MothershipNormalizedOffer> IEnumerable<MothershipNormalizedOffer>.GetEnumerator()
	{
		return new NormalizedOffersVector.NormalizedOffersVectorEnumerator(this);
	}

	// Token: 0x06003498 RID: 13464 RVA: 0x00049169 File Offset: 0x00047369
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new NormalizedOffersVector.NormalizedOffersVectorEnumerator(this);
	}

	// Token: 0x06003499 RID: 13465 RVA: 0x00049171 File Offset: 0x00047371
	public NormalizedOffersVector.NormalizedOffersVectorEnumerator GetEnumerator()
	{
		return new NormalizedOffersVector.NormalizedOffersVectorEnumerator(this);
	}

	// Token: 0x0600349A RID: 13466 RVA: 0x00049179 File Offset: 0x00047379
	public NormalizedOffersVector() : this(MothershipApiPINVOKE.new_NormalizedOffersVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600349B RID: 13467 RVA: 0x00049194 File Offset: 0x00047394
	public NormalizedOffersVector(NormalizedOffersVector other) : this(MothershipApiPINVOKE.new_NormalizedOffersVector__SWIG_1(NormalizedOffersVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600349C RID: 13468 RVA: 0x000491B5 File Offset: 0x000473B5
	public void Clear()
	{
		MothershipApiPINVOKE.NormalizedOffersVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600349D RID: 13469 RVA: 0x000491CF File Offset: 0x000473CF
	public void Add(MothershipNormalizedOffer x)
	{
		MothershipApiPINVOKE.NormalizedOffersVector_Add(this.swigCPtr, MothershipNormalizedOffer.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600349E RID: 13470 RVA: 0x000491EF File Offset: 0x000473EF
	private uint size()
	{
		uint result = MothershipApiPINVOKE.NormalizedOffersVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600349F RID: 13471 RVA: 0x00049209 File Offset: 0x00047409
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.NormalizedOffersVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060034A0 RID: 13472 RVA: 0x00049223 File Offset: 0x00047423
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.NormalizedOffersVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060034A1 RID: 13473 RVA: 0x0004923D File Offset: 0x0004743D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.NormalizedOffersVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x00049258 File Offset: 0x00047458
	public NormalizedOffersVector(int capacity) : this(MothershipApiPINVOKE.new_NormalizedOffersVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x00049274 File Offset: 0x00047474
	private MothershipNormalizedOffer getitemcopy(int index)
	{
		MothershipNormalizedOffer result = new MothershipNormalizedOffer(MothershipApiPINVOKE.NormalizedOffersVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060034A4 RID: 13476 RVA: 0x00049295 File Offset: 0x00047495
	private MothershipNormalizedOffer getitem(int index)
	{
		MothershipNormalizedOffer result = new MothershipNormalizedOffer(MothershipApiPINVOKE.NormalizedOffersVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060034A5 RID: 13477 RVA: 0x000492B6 File Offset: 0x000474B6
	private void setitem(int index, MothershipNormalizedOffer val)
	{
		MothershipApiPINVOKE.NormalizedOffersVector_setitem(this.swigCPtr, index, MothershipNormalizedOffer.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034A6 RID: 13478 RVA: 0x000492D7 File Offset: 0x000474D7
	public void AddRange(NormalizedOffersVector values)
	{
		MothershipApiPINVOKE.NormalizedOffersVector_AddRange(this.swigCPtr, NormalizedOffersVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034A7 RID: 13479 RVA: 0x000492F7 File Offset: 0x000474F7
	private void _insert(int index, MothershipNormalizedOffer x)
	{
		MothershipApiPINVOKE.NormalizedOffersVector__insert(this.swigCPtr, index, MothershipNormalizedOffer.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034A8 RID: 13480 RVA: 0x00049318 File Offset: 0x00047518
	private void _insertRange(int index, NormalizedOffersVector values)
	{
		MothershipApiPINVOKE.NormalizedOffersVector__insertRange(this.swigCPtr, index, NormalizedOffersVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034A9 RID: 13481 RVA: 0x00049339 File Offset: 0x00047539
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.NormalizedOffersVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034AA RID: 13482 RVA: 0x00049354 File Offset: 0x00047554
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.NormalizedOffersVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034AB RID: 13483 RVA: 0x00049370 File Offset: 0x00047570
	public void Reverse()
	{
		MothershipApiPINVOKE.NormalizedOffersVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034AC RID: 13484 RVA: 0x0004938A File Offset: 0x0004758A
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.NormalizedOffersVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034AD RID: 13485 RVA: 0x000493A6 File Offset: 0x000475A6
	private void _setRange(int index, NormalizedOffersVector values)
	{
		MothershipApiPINVOKE.NormalizedOffersVector__setRange(this.swigCPtr, index, NormalizedOffersVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000428 RID: 1064
	private HandleRef swigCPtr;

	// Token: 0x04000429 RID: 1065
	protected bool swigCMemOwn;

	// Token: 0x02000397 RID: 919
	public sealed class NormalizedOffersVectorEnumerator : IEnumerator, IEnumerator<MothershipNormalizedOffer>, IDisposable
	{
		// Token: 0x0600479E RID: 18334 RVA: 0x00077B92 File Offset: 0x00075D92
		public NormalizedOffersVectorEnumerator(NormalizedOffersVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x0600479F RID: 18335 RVA: 0x00077BC0 File Offset: 0x00075DC0
		public MothershipNormalizedOffer Current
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
				return (MothershipNormalizedOffer)this.currentObject;
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060047A0 RID: 18336 RVA: 0x00077C1A File Offset: 0x00075E1A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047A1 RID: 18337 RVA: 0x00077C24 File Offset: 0x00075E24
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

		// Token: 0x060047A2 RID: 18338 RVA: 0x00077C84 File Offset: 0x00075E84
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047A3 RID: 18339 RVA: 0x00077CB2 File Offset: 0x00075EB2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006FA RID: 1786
		private NormalizedOffersVector collectionRef;

		// Token: 0x040006FB RID: 1787
		private int currentIndex;

		// Token: 0x040006FC RID: 1788
		private object currentObject;

		// Token: 0x040006FD RID: 1789
		private int currentSize;
	}
}
