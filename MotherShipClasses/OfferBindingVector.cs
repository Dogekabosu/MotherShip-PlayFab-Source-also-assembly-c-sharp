using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001D8 RID: 472
public class OfferBindingVector : IDisposable, IEnumerable, IEnumerable<OfferBinding>
{
	// Token: 0x060034E0 RID: 13536 RVA: 0x00049C85 File Offset: 0x00047E85
	internal OfferBindingVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060034E1 RID: 13537 RVA: 0x00049CA1 File Offset: 0x00047EA1
	internal static HandleRef getCPtr(OfferBindingVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060034E2 RID: 13538 RVA: 0x00049CB8 File Offset: 0x00047EB8
	internal static HandleRef swigRelease(OfferBindingVector obj)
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

	// Token: 0x060034E3 RID: 13539 RVA: 0x00049CF0 File Offset: 0x00047EF0
	~OfferBindingVector()
	{
		this.Dispose(false);
	}

	// Token: 0x060034E4 RID: 13540 RVA: 0x00049D20 File Offset: 0x00047F20
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060034E5 RID: 13541 RVA: 0x00049D30 File Offset: 0x00047F30
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_OfferBindingVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x060034E6 RID: 13542 RVA: 0x00049DA8 File Offset: 0x00047FA8
	public OfferBindingVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			OfferBinding x = (OfferBinding)obj;
			this.Add(x);
		}
	}

	// Token: 0x060034E7 RID: 13543 RVA: 0x00049E10 File Offset: 0x00048010
	public OfferBindingVector(IEnumerable<OfferBinding> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (OfferBinding x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700040F RID: 1039
	// (get) Token: 0x060034E8 RID: 13544 RVA: 0x00049E6C File Offset: 0x0004806C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000410 RID: 1040
	// (get) Token: 0x060034E9 RID: 13545 RVA: 0x00049E6F File Offset: 0x0004806F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000411 RID: 1041
	public OfferBinding this[int index]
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

	// Token: 0x060034EC RID: 13548 RVA: 0x00049EB5 File Offset: 0x000480B5
	public void Insert(int index, OfferBinding value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x060034ED RID: 13549 RVA: 0x00049EDC File Offset: 0x000480DC
	public void InsertRange(int index, OfferBindingVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x060034EE RID: 13550 RVA: 0x00049F03 File Offset: 0x00048103
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x060034EF RID: 13551 RVA: 0x00049F2C File Offset: 0x0004812C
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

	// Token: 0x060034F0 RID: 13552 RVA: 0x00049F8C File Offset: 0x0004818C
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

	// Token: 0x060034F1 RID: 13553 RVA: 0x00049FEC File Offset: 0x000481EC
	public void SetRange(int index, OfferBindingVector values)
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

	// Token: 0x17000412 RID: 1042
	// (get) Token: 0x060034F2 RID: 13554 RVA: 0x0004A042 File Offset: 0x00048242
	// (set) Token: 0x060034F3 RID: 13555 RVA: 0x0004A04A File Offset: 0x0004824A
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

	// Token: 0x17000413 RID: 1043
	// (get) Token: 0x060034F4 RID: 13556 RVA: 0x0004A06B File Offset: 0x0004826B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000414 RID: 1044
	// (get) Token: 0x060034F5 RID: 13557 RVA: 0x0004A073 File Offset: 0x00048273
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000415 RID: 1045
	// (get) Token: 0x060034F6 RID: 13558 RVA: 0x0004A07B File Offset: 0x0004827B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060034F7 RID: 13559 RVA: 0x0004A07E File Offset: 0x0004827E
	public void CopyTo(OfferBinding[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x060034F8 RID: 13560 RVA: 0x0004A08F File Offset: 0x0004828F
	public void CopyTo(OfferBinding[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x060034F9 RID: 13561 RVA: 0x0004A0A0 File Offset: 0x000482A0
	public void CopyTo(int index, OfferBinding[] array, int arrayIndex, int count)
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

	// Token: 0x060034FA RID: 13562 RVA: 0x0004A164 File Offset: 0x00048364
	public OfferBinding[] ToArray()
	{
		OfferBinding[] array = new OfferBinding[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x060034FB RID: 13563 RVA: 0x0004A185 File Offset: 0x00048385
	IEnumerator<OfferBinding> IEnumerable<OfferBinding>.GetEnumerator()
	{
		return new OfferBindingVector.OfferBindingVectorEnumerator(this);
	}

	// Token: 0x060034FC RID: 13564 RVA: 0x0004A18D File Offset: 0x0004838D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new OfferBindingVector.OfferBindingVectorEnumerator(this);
	}

	// Token: 0x060034FD RID: 13565 RVA: 0x0004A195 File Offset: 0x00048395
	public OfferBindingVector.OfferBindingVectorEnumerator GetEnumerator()
	{
		return new OfferBindingVector.OfferBindingVectorEnumerator(this);
	}

	// Token: 0x060034FE RID: 13566 RVA: 0x0004A19D File Offset: 0x0004839D
	public OfferBindingVector() : this(MothershipApiPINVOKE.new_OfferBindingVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060034FF RID: 13567 RVA: 0x0004A1B8 File Offset: 0x000483B8
	public OfferBindingVector(OfferBindingVector other) : this(MothershipApiPINVOKE.new_OfferBindingVector__SWIG_1(OfferBindingVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003500 RID: 13568 RVA: 0x0004A1D9 File Offset: 0x000483D9
	public void Clear()
	{
		MothershipApiPINVOKE.OfferBindingVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003501 RID: 13569 RVA: 0x0004A1F3 File Offset: 0x000483F3
	public void Add(OfferBinding x)
	{
		MothershipApiPINVOKE.OfferBindingVector_Add(this.swigCPtr, OfferBinding.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003502 RID: 13570 RVA: 0x0004A213 File Offset: 0x00048413
	private uint size()
	{
		uint result = MothershipApiPINVOKE.OfferBindingVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003503 RID: 13571 RVA: 0x0004A22D File Offset: 0x0004842D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.OfferBindingVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003504 RID: 13572 RVA: 0x0004A247 File Offset: 0x00048447
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.OfferBindingVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003505 RID: 13573 RVA: 0x0004A261 File Offset: 0x00048461
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.OfferBindingVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003506 RID: 13574 RVA: 0x0004A27C File Offset: 0x0004847C
	public OfferBindingVector(int capacity) : this(MothershipApiPINVOKE.new_OfferBindingVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003507 RID: 13575 RVA: 0x0004A298 File Offset: 0x00048498
	private OfferBinding getitemcopy(int index)
	{
		OfferBinding result = new OfferBinding(MothershipApiPINVOKE.OfferBindingVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003508 RID: 13576 RVA: 0x0004A2B9 File Offset: 0x000484B9
	private OfferBinding getitem(int index)
	{
		OfferBinding result = new OfferBinding(MothershipApiPINVOKE.OfferBindingVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003509 RID: 13577 RVA: 0x0004A2DA File Offset: 0x000484DA
	private void setitem(int index, OfferBinding val)
	{
		MothershipApiPINVOKE.OfferBindingVector_setitem(this.swigCPtr, index, OfferBinding.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600350A RID: 13578 RVA: 0x0004A2FB File Offset: 0x000484FB
	public void AddRange(OfferBindingVector values)
	{
		MothershipApiPINVOKE.OfferBindingVector_AddRange(this.swigCPtr, OfferBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600350B RID: 13579 RVA: 0x0004A31B File Offset: 0x0004851B
	private void _insert(int index, OfferBinding x)
	{
		MothershipApiPINVOKE.OfferBindingVector__insert(this.swigCPtr, index, OfferBinding.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600350C RID: 13580 RVA: 0x0004A33C File Offset: 0x0004853C
	private void _insertRange(int index, OfferBindingVector values)
	{
		MothershipApiPINVOKE.OfferBindingVector__insertRange(this.swigCPtr, index, OfferBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600350D RID: 13581 RVA: 0x0004A35D File Offset: 0x0004855D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.OfferBindingVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600350E RID: 13582 RVA: 0x0004A378 File Offset: 0x00048578
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.OfferBindingVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600350F RID: 13583 RVA: 0x0004A394 File Offset: 0x00048594
	public void Reverse()
	{
		MothershipApiPINVOKE.OfferBindingVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003510 RID: 13584 RVA: 0x0004A3AE File Offset: 0x000485AE
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.OfferBindingVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003511 RID: 13585 RVA: 0x0004A3CA File Offset: 0x000485CA
	private void _setRange(int index, OfferBindingVector values)
	{
		MothershipApiPINVOKE.OfferBindingVector__setRange(this.swigCPtr, index, OfferBindingVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400043F RID: 1087
	private HandleRef swigCPtr;

	// Token: 0x04000440 RID: 1088
	protected bool swigCMemOwn;

	// Token: 0x0200039C RID: 924
	public sealed class OfferBindingVectorEnumerator : IEnumerator, IEnumerator<OfferBinding>, IDisposable
	{
		// Token: 0x060047B4 RID: 18356 RVA: 0x00077CC2 File Offset: 0x00075EC2
		public OfferBindingVectorEnumerator(OfferBindingVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060047B5 RID: 18357 RVA: 0x00077CF0 File Offset: 0x00075EF0
		public OfferBinding Current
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
				return (OfferBinding)this.currentObject;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060047B6 RID: 18358 RVA: 0x00077D4A File Offset: 0x00075F4A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x00077D54 File Offset: 0x00075F54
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

		// Token: 0x060047B8 RID: 18360 RVA: 0x00077DB4 File Offset: 0x00075FB4
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x00077DE2 File Offset: 0x00075FE2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006FE RID: 1790
		private OfferBindingVector collectionRef;

		// Token: 0x040006FF RID: 1791
		private int currentIndex;

		// Token: 0x04000700 RID: 1792
		private object currentObject;

		// Token: 0x04000701 RID: 1793
		private int currentSize;
	}
}
