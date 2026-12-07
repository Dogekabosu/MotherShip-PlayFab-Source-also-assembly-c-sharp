using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200024F RID: 591
public class StringVector : IDisposable, IEnumerable, IList<string>, ICollection<string>, IEnumerable<string>
{
	// Token: 0x06003C4D RID: 15437 RVA: 0x0005DE13 File Offset: 0x0005C013
	internal StringVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003C4E RID: 15438 RVA: 0x0005DE2F File Offset: 0x0005C02F
	internal static HandleRef getCPtr(StringVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003C4F RID: 15439 RVA: 0x0005DE46 File Offset: 0x0005C046
	internal static HandleRef swigRelease(StringVector obj)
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

	// Token: 0x06003C50 RID: 15440 RVA: 0x0005DE80 File Offset: 0x0005C080
	~StringVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003C51 RID: 15441 RVA: 0x0005DEB0 File Offset: 0x0005C0B0
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003C52 RID: 15442 RVA: 0x0005DEC0 File Offset: 0x0005C0C0
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StringVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003C53 RID: 15443 RVA: 0x0005DF38 File Offset: 0x0005C138
	public StringVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			string x = (string)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003C54 RID: 15444 RVA: 0x0005DFA0 File Offset: 0x0005C1A0
	public StringVector(IEnumerable<string> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (string x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000538 RID: 1336
	// (get) Token: 0x06003C55 RID: 15445 RVA: 0x0005DFFC File Offset: 0x0005C1FC
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000539 RID: 1337
	// (get) Token: 0x06003C56 RID: 15446 RVA: 0x0005DFFF File Offset: 0x0005C1FF
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700053A RID: 1338
	public string this[int index]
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

	// Token: 0x06003C59 RID: 15449 RVA: 0x0005E045 File Offset: 0x0005C245
	public void Insert(int index, string value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003C5A RID: 15450 RVA: 0x0005E06C File Offset: 0x0005C26C
	public void InsertRange(int index, StringVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003C5B RID: 15451 RVA: 0x0005E093 File Offset: 0x0005C293
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003C5C RID: 15452 RVA: 0x0005E0BC File Offset: 0x0005C2BC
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

	// Token: 0x06003C5D RID: 15453 RVA: 0x0005E11C File Offset: 0x0005C31C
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

	// Token: 0x06003C5E RID: 15454 RVA: 0x0005E17C File Offset: 0x0005C37C
	public void SetRange(int index, StringVector values)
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

	// Token: 0x1700053B RID: 1339
	// (get) Token: 0x06003C5F RID: 15455 RVA: 0x0005E1D2 File Offset: 0x0005C3D2
	// (set) Token: 0x06003C60 RID: 15456 RVA: 0x0005E1DA File Offset: 0x0005C3DA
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

	// Token: 0x1700053C RID: 1340
	// (get) Token: 0x06003C61 RID: 15457 RVA: 0x0005E1FB File Offset: 0x0005C3FB
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700053D RID: 1341
	// (get) Token: 0x06003C62 RID: 15458 RVA: 0x0005E203 File Offset: 0x0005C403
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700053E RID: 1342
	// (get) Token: 0x06003C63 RID: 15459 RVA: 0x0005E20B File Offset: 0x0005C40B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003C64 RID: 15460 RVA: 0x0005E20E File Offset: 0x0005C40E
	public void CopyTo(string[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003C65 RID: 15461 RVA: 0x0005E21F File Offset: 0x0005C41F
	public void CopyTo(string[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003C66 RID: 15462 RVA: 0x0005E230 File Offset: 0x0005C430
	public void CopyTo(int index, string[] array, int arrayIndex, int count)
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

	// Token: 0x06003C67 RID: 15463 RVA: 0x0005E2F4 File Offset: 0x0005C4F4
	public string[] ToArray()
	{
		string[] array = new string[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003C68 RID: 15464 RVA: 0x0005E315 File Offset: 0x0005C515
	IEnumerator<string> IEnumerable<string>.GetEnumerator()
	{
		return new StringVector.StringVectorEnumerator(this);
	}

	// Token: 0x06003C69 RID: 15465 RVA: 0x0005E31D File Offset: 0x0005C51D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new StringVector.StringVectorEnumerator(this);
	}

	// Token: 0x06003C6A RID: 15466 RVA: 0x0005E325 File Offset: 0x0005C525
	public StringVector.StringVectorEnumerator GetEnumerator()
	{
		return new StringVector.StringVectorEnumerator(this);
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x0005E32D File Offset: 0x0005C52D
	public StringVector() : this(MothershipApiPINVOKE.new_StringVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x0005E348 File Offset: 0x0005C548
	public StringVector(StringVector other) : this(MothershipApiPINVOKE.new_StringVector__SWIG_1(StringVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C6D RID: 15469 RVA: 0x0005E369 File Offset: 0x0005C569
	public void Clear()
	{
		MothershipApiPINVOKE.StringVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C6E RID: 15470 RVA: 0x0005E383 File Offset: 0x0005C583
	public void Add(string x)
	{
		MothershipApiPINVOKE.StringVector_Add(this.swigCPtr, x);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C6F RID: 15471 RVA: 0x0005E39E File Offset: 0x0005C59E
	private uint size()
	{
		uint result = MothershipApiPINVOKE.StringVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C70 RID: 15472 RVA: 0x0005E3B8 File Offset: 0x0005C5B8
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.StringVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C71 RID: 15473 RVA: 0x0005E3D2 File Offset: 0x0005C5D2
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.StringVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C72 RID: 15474 RVA: 0x0005E3EC File Offset: 0x0005C5EC
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.StringVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C73 RID: 15475 RVA: 0x0005E407 File Offset: 0x0005C607
	public StringVector(int capacity) : this(MothershipApiPINVOKE.new_StringVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C74 RID: 15476 RVA: 0x0005E423 File Offset: 0x0005C623
	private string getitemcopy(int index)
	{
		string result = MothershipApiPINVOKE.StringVector_getitemcopy(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C75 RID: 15477 RVA: 0x0005E43E File Offset: 0x0005C63E
	private string getitem(int index)
	{
		string result = MothershipApiPINVOKE.StringVector_getitem(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C76 RID: 15478 RVA: 0x0005E459 File Offset: 0x0005C659
	private void setitem(int index, string val)
	{
		MothershipApiPINVOKE.StringVector_setitem(this.swigCPtr, index, val);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C77 RID: 15479 RVA: 0x0005E475 File Offset: 0x0005C675
	public void AddRange(StringVector values)
	{
		MothershipApiPINVOKE.StringVector_AddRange(this.swigCPtr, StringVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C78 RID: 15480 RVA: 0x0005E495 File Offset: 0x0005C695
	private void _insert(int index, string x)
	{
		MothershipApiPINVOKE.StringVector__insert(this.swigCPtr, index, x);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C79 RID: 15481 RVA: 0x0005E4B1 File Offset: 0x0005C6B1
	private void _insertRange(int index, StringVector values)
	{
		MothershipApiPINVOKE.StringVector__insertRange(this.swigCPtr, index, StringVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C7A RID: 15482 RVA: 0x0005E4D2 File Offset: 0x0005C6D2
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.StringVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C7B RID: 15483 RVA: 0x0005E4ED File Offset: 0x0005C6ED
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.StringVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C7C RID: 15484 RVA: 0x0005E509 File Offset: 0x0005C709
	public void Reverse()
	{
		MothershipApiPINVOKE.StringVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C7D RID: 15485 RVA: 0x0005E523 File Offset: 0x0005C723
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.StringVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C7E RID: 15486 RVA: 0x0005E53F File Offset: 0x0005C73F
	private void _setRange(int index, StringVector values)
	{
		MothershipApiPINVOKE.StringVector__setRange(this.swigCPtr, index, StringVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C7F RID: 15487 RVA: 0x0005E560 File Offset: 0x0005C760
	public bool Contains(string value)
	{
		bool result = MothershipApiPINVOKE.StringVector_Contains(this.swigCPtr, value);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C80 RID: 15488 RVA: 0x0005E57B File Offset: 0x0005C77B
	public int IndexOf(string value)
	{
		int result = MothershipApiPINVOKE.StringVector_IndexOf(this.swigCPtr, value);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C81 RID: 15489 RVA: 0x0005E596 File Offset: 0x0005C796
	public int LastIndexOf(string value)
	{
		int result = MothershipApiPINVOKE.StringVector_LastIndexOf(this.swigCPtr, value);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C82 RID: 15490 RVA: 0x0005E5B1 File Offset: 0x0005C7B1
	public bool Remove(string value)
	{
		bool result = MothershipApiPINVOKE.StringVector_Remove(this.swigCPtr, value);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0400053E RID: 1342
	private HandleRef swigCPtr;

	// Token: 0x0400053F RID: 1343
	protected bool swigCMemOwn;

	// Token: 0x020003CB RID: 971
	public sealed class StringVectorEnumerator : IEnumerator, IEnumerator<string>, IDisposable
	{
		// Token: 0x06004894 RID: 18580 RVA: 0x000793A2 File Offset: 0x000775A2
		public StringVectorEnumerator(StringVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06004895 RID: 18581 RVA: 0x000793D0 File Offset: 0x000775D0
		public string Current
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
				return (string)this.currentObject;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06004896 RID: 18582 RVA: 0x0007942A File Offset: 0x0007762A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004897 RID: 18583 RVA: 0x00079434 File Offset: 0x00077634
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

		// Token: 0x06004898 RID: 18584 RVA: 0x00079494 File Offset: 0x00077694
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x000794C2 File Offset: 0x000776C2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400074E RID: 1870
		private StringVector collectionRef;

		// Token: 0x0400074F RID: 1871
		private int currentIndex;

		// Token: 0x04000750 RID: 1872
		private object currentObject;

		// Token: 0x04000751 RID: 1873
		private int currentSize;
	}
}
