using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001E0 RID: 480
public class PlatformAndSkuVector : IDisposable, IEnumerable, IEnumerable<SubscriptionPlatformAndSku>
{
	// Token: 0x060035FC RID: 13820 RVA: 0x0004C5B3 File Offset: 0x0004A7B3
	internal PlatformAndSkuVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060035FD RID: 13821 RVA: 0x0004C5CF File Offset: 0x0004A7CF
	internal static HandleRef getCPtr(PlatformAndSkuVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060035FE RID: 13822 RVA: 0x0004C5E6 File Offset: 0x0004A7E6
	internal static HandleRef swigRelease(PlatformAndSkuVector obj)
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

	// Token: 0x060035FF RID: 13823 RVA: 0x0004C620 File Offset: 0x0004A820
	~PlatformAndSkuVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003600 RID: 13824 RVA: 0x0004C650 File Offset: 0x0004A850
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003601 RID: 13825 RVA: 0x0004C660 File Offset: 0x0004A860
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlatformAndSkuVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003602 RID: 13826 RVA: 0x0004C6D8 File Offset: 0x0004A8D8
	public PlatformAndSkuVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			SubscriptionPlatformAndSku x = (SubscriptionPlatformAndSku)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003603 RID: 13827 RVA: 0x0004C740 File Offset: 0x0004A940
	public PlatformAndSkuVector(IEnumerable<SubscriptionPlatformAndSku> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (SubscriptionPlatformAndSku x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000441 RID: 1089
	// (get) Token: 0x06003604 RID: 13828 RVA: 0x0004C79C File Offset: 0x0004A99C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000442 RID: 1090
	// (get) Token: 0x06003605 RID: 13829 RVA: 0x0004C79F File Offset: 0x0004A99F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000443 RID: 1091
	public SubscriptionPlatformAndSku this[int index]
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

	// Token: 0x06003608 RID: 13832 RVA: 0x0004C7E5 File Offset: 0x0004A9E5
	public void Insert(int index, SubscriptionPlatformAndSku value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003609 RID: 13833 RVA: 0x0004C80C File Offset: 0x0004AA0C
	public void InsertRange(int index, PlatformAndSkuVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600360A RID: 13834 RVA: 0x0004C833 File Offset: 0x0004AA33
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x0600360B RID: 13835 RVA: 0x0004C85C File Offset: 0x0004AA5C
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

	// Token: 0x0600360C RID: 13836 RVA: 0x0004C8BC File Offset: 0x0004AABC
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

	// Token: 0x0600360D RID: 13837 RVA: 0x0004C91C File Offset: 0x0004AB1C
	public void SetRange(int index, PlatformAndSkuVector values)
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

	// Token: 0x17000444 RID: 1092
	// (get) Token: 0x0600360E RID: 13838 RVA: 0x0004C972 File Offset: 0x0004AB72
	// (set) Token: 0x0600360F RID: 13839 RVA: 0x0004C97A File Offset: 0x0004AB7A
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

	// Token: 0x17000445 RID: 1093
	// (get) Token: 0x06003610 RID: 13840 RVA: 0x0004C99B File Offset: 0x0004AB9B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000446 RID: 1094
	// (get) Token: 0x06003611 RID: 13841 RVA: 0x0004C9A3 File Offset: 0x0004ABA3
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000447 RID: 1095
	// (get) Token: 0x06003612 RID: 13842 RVA: 0x0004C9AB File Offset: 0x0004ABAB
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003613 RID: 13843 RVA: 0x0004C9AE File Offset: 0x0004ABAE
	public void CopyTo(SubscriptionPlatformAndSku[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003614 RID: 13844 RVA: 0x0004C9BF File Offset: 0x0004ABBF
	public void CopyTo(SubscriptionPlatformAndSku[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003615 RID: 13845 RVA: 0x0004C9D0 File Offset: 0x0004ABD0
	public void CopyTo(int index, SubscriptionPlatformAndSku[] array, int arrayIndex, int count)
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

	// Token: 0x06003616 RID: 13846 RVA: 0x0004CA94 File Offset: 0x0004AC94
	public SubscriptionPlatformAndSku[] ToArray()
	{
		SubscriptionPlatformAndSku[] array = new SubscriptionPlatformAndSku[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003617 RID: 13847 RVA: 0x0004CAB5 File Offset: 0x0004ACB5
	IEnumerator<SubscriptionPlatformAndSku> IEnumerable<SubscriptionPlatformAndSku>.GetEnumerator()
	{
		return new PlatformAndSkuVector.PlatformAndSkuVectorEnumerator(this);
	}

	// Token: 0x06003618 RID: 13848 RVA: 0x0004CABD File Offset: 0x0004ACBD
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new PlatformAndSkuVector.PlatformAndSkuVectorEnumerator(this);
	}

	// Token: 0x06003619 RID: 13849 RVA: 0x0004CAC5 File Offset: 0x0004ACC5
	public PlatformAndSkuVector.PlatformAndSkuVectorEnumerator GetEnumerator()
	{
		return new PlatformAndSkuVector.PlatformAndSkuVectorEnumerator(this);
	}

	// Token: 0x0600361A RID: 13850 RVA: 0x0004CACD File Offset: 0x0004ACCD
	public PlatformAndSkuVector() : this(MothershipApiPINVOKE.new_PlatformAndSkuVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600361B RID: 13851 RVA: 0x0004CAE8 File Offset: 0x0004ACE8
	public PlatformAndSkuVector(PlatformAndSkuVector other) : this(MothershipApiPINVOKE.new_PlatformAndSkuVector__SWIG_1(PlatformAndSkuVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600361C RID: 13852 RVA: 0x0004CB09 File Offset: 0x0004AD09
	public void Clear()
	{
		MothershipApiPINVOKE.PlatformAndSkuVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600361D RID: 13853 RVA: 0x0004CB23 File Offset: 0x0004AD23
	public void Add(SubscriptionPlatformAndSku x)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector_Add(this.swigCPtr, SubscriptionPlatformAndSku.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600361E RID: 13854 RVA: 0x0004CB43 File Offset: 0x0004AD43
	private uint size()
	{
		uint result = MothershipApiPINVOKE.PlatformAndSkuVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600361F RID: 13855 RVA: 0x0004CB5D File Offset: 0x0004AD5D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.PlatformAndSkuVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003620 RID: 13856 RVA: 0x0004CB77 File Offset: 0x0004AD77
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.PlatformAndSkuVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003621 RID: 13857 RVA: 0x0004CB91 File Offset: 0x0004AD91
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003622 RID: 13858 RVA: 0x0004CBAC File Offset: 0x0004ADAC
	public PlatformAndSkuVector(int capacity) : this(MothershipApiPINVOKE.new_PlatformAndSkuVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003623 RID: 13859 RVA: 0x0004CBC8 File Offset: 0x0004ADC8
	private SubscriptionPlatformAndSku getitemcopy(int index)
	{
		SubscriptionPlatformAndSku result = new SubscriptionPlatformAndSku(MothershipApiPINVOKE.PlatformAndSkuVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003624 RID: 13860 RVA: 0x0004CBE9 File Offset: 0x0004ADE9
	private SubscriptionPlatformAndSku getitem(int index)
	{
		SubscriptionPlatformAndSku result = new SubscriptionPlatformAndSku(MothershipApiPINVOKE.PlatformAndSkuVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003625 RID: 13861 RVA: 0x0004CC0A File Offset: 0x0004AE0A
	private void setitem(int index, SubscriptionPlatformAndSku val)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector_setitem(this.swigCPtr, index, SubscriptionPlatformAndSku.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003626 RID: 13862 RVA: 0x0004CC2B File Offset: 0x0004AE2B
	public void AddRange(PlatformAndSkuVector values)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector_AddRange(this.swigCPtr, PlatformAndSkuVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003627 RID: 13863 RVA: 0x0004CC4B File Offset: 0x0004AE4B
	private void _insert(int index, SubscriptionPlatformAndSku x)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector__insert(this.swigCPtr, index, SubscriptionPlatformAndSku.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003628 RID: 13864 RVA: 0x0004CC6C File Offset: 0x0004AE6C
	private void _insertRange(int index, PlatformAndSkuVector values)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector__insertRange(this.swigCPtr, index, PlatformAndSkuVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003629 RID: 13865 RVA: 0x0004CC8D File Offset: 0x0004AE8D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600362A RID: 13866 RVA: 0x0004CCA8 File Offset: 0x0004AEA8
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600362B RID: 13867 RVA: 0x0004CCC4 File Offset: 0x0004AEC4
	public void Reverse()
	{
		MothershipApiPINVOKE.PlatformAndSkuVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600362C RID: 13868 RVA: 0x0004CCDE File Offset: 0x0004AEDE
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600362D RID: 13869 RVA: 0x0004CCFA File Offset: 0x0004AEFA
	private void _setRange(int index, PlatformAndSkuVector values)
	{
		MothershipApiPINVOKE.PlatformAndSkuVector__setRange(this.swigCPtr, index, PlatformAndSkuVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000460 RID: 1120
	private HandleRef swigCPtr;

	// Token: 0x04000461 RID: 1121
	protected bool swigCMemOwn;

	// Token: 0x020003A1 RID: 929
	public sealed class PlatformAndSkuVectorEnumerator : IEnumerator, IEnumerator<SubscriptionPlatformAndSku>, IDisposable
	{
		// Token: 0x060047D2 RID: 18386 RVA: 0x00078312 File Offset: 0x00076512
		public PlatformAndSkuVectorEnumerator(PlatformAndSkuVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060047D3 RID: 18387 RVA: 0x00078340 File Offset: 0x00076540
		public SubscriptionPlatformAndSku Current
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
				return (SubscriptionPlatformAndSku)this.currentObject;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060047D4 RID: 18388 RVA: 0x0007839A File Offset: 0x0007659A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047D5 RID: 18389 RVA: 0x000783A4 File Offset: 0x000765A4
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

		// Token: 0x060047D6 RID: 18390 RVA: 0x00078404 File Offset: 0x00076604
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047D7 RID: 18391 RVA: 0x00078432 File Offset: 0x00076632
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000714 RID: 1812
		private PlatformAndSkuVector collectionRef;

		// Token: 0x04000715 RID: 1813
		private int currentIndex;

		// Token: 0x04000716 RID: 1814
		private object currentObject;

		// Token: 0x04000717 RID: 1815
		private int currentSize;
	}
}
