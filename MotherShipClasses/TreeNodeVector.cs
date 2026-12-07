using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200026D RID: 621
public class TreeNodeVector : IDisposable, IEnumerable, IEnumerable<TreeNodeDefinition>
{
	// Token: 0x06003EC2 RID: 16066 RVA: 0x000635CD File Offset: 0x000617CD
	internal TreeNodeVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003EC3 RID: 16067 RVA: 0x000635E9 File Offset: 0x000617E9
	internal static HandleRef getCPtr(TreeNodeVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003EC4 RID: 16068 RVA: 0x00063600 File Offset: 0x00061800
	internal static HandleRef swigRelease(TreeNodeVector obj)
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

	// Token: 0x06003EC5 RID: 16069 RVA: 0x00063638 File Offset: 0x00061838
	~TreeNodeVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003EC6 RID: 16070 RVA: 0x00063668 File Offset: 0x00061868
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003EC7 RID: 16071 RVA: 0x00063678 File Offset: 0x00061878
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_TreeNodeVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003EC8 RID: 16072 RVA: 0x000636F0 File Offset: 0x000618F0
	public TreeNodeVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			TreeNodeDefinition x = (TreeNodeDefinition)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003EC9 RID: 16073 RVA: 0x00063758 File Offset: 0x00061958
	public TreeNodeVector(IEnumerable<TreeNodeDefinition> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (TreeNodeDefinition x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700059E RID: 1438
	// (get) Token: 0x06003ECA RID: 16074 RVA: 0x000637B4 File Offset: 0x000619B4
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700059F RID: 1439
	// (get) Token: 0x06003ECB RID: 16075 RVA: 0x000637B7 File Offset: 0x000619B7
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170005A0 RID: 1440
	public TreeNodeDefinition this[int index]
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

	// Token: 0x06003ECE RID: 16078 RVA: 0x000637FD File Offset: 0x000619FD
	public void Insert(int index, TreeNodeDefinition value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06003ECF RID: 16079 RVA: 0x00063824 File Offset: 0x00061A24
	public void InsertRange(int index, TreeNodeVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06003ED0 RID: 16080 RVA: 0x0006384B File Offset: 0x00061A4B
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06003ED1 RID: 16081 RVA: 0x00063874 File Offset: 0x00061A74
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

	// Token: 0x06003ED2 RID: 16082 RVA: 0x000638D4 File Offset: 0x00061AD4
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

	// Token: 0x06003ED3 RID: 16083 RVA: 0x00063934 File Offset: 0x00061B34
	public void SetRange(int index, TreeNodeVector values)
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

	// Token: 0x170005A1 RID: 1441
	// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x0006398A File Offset: 0x00061B8A
	// (set) Token: 0x06003ED5 RID: 16085 RVA: 0x00063992 File Offset: 0x00061B92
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

	// Token: 0x170005A2 RID: 1442
	// (get) Token: 0x06003ED6 RID: 16086 RVA: 0x000639B3 File Offset: 0x00061BB3
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x170005A3 RID: 1443
	// (get) Token: 0x06003ED7 RID: 16087 RVA: 0x000639BB File Offset: 0x00061BBB
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x170005A4 RID: 1444
	// (get) Token: 0x06003ED8 RID: 16088 RVA: 0x000639C3 File Offset: 0x00061BC3
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003ED9 RID: 16089 RVA: 0x000639C6 File Offset: 0x00061BC6
	public void CopyTo(TreeNodeDefinition[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003EDA RID: 16090 RVA: 0x000639D7 File Offset: 0x00061BD7
	public void CopyTo(TreeNodeDefinition[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003EDB RID: 16091 RVA: 0x000639E8 File Offset: 0x00061BE8
	public void CopyTo(int index, TreeNodeDefinition[] array, int arrayIndex, int count)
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

	// Token: 0x06003EDC RID: 16092 RVA: 0x00063AAC File Offset: 0x00061CAC
	public TreeNodeDefinition[] ToArray()
	{
		TreeNodeDefinition[] array = new TreeNodeDefinition[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003EDD RID: 16093 RVA: 0x00063ACD File Offset: 0x00061CCD
	IEnumerator<TreeNodeDefinition> IEnumerable<TreeNodeDefinition>.GetEnumerator()
	{
		return new TreeNodeVector.TreeNodeVectorEnumerator(this);
	}

	// Token: 0x06003EDE RID: 16094 RVA: 0x00063AD5 File Offset: 0x00061CD5
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new TreeNodeVector.TreeNodeVectorEnumerator(this);
	}

	// Token: 0x06003EDF RID: 16095 RVA: 0x00063ADD File Offset: 0x00061CDD
	public TreeNodeVector.TreeNodeVectorEnumerator GetEnumerator()
	{
		return new TreeNodeVector.TreeNodeVectorEnumerator(this);
	}

	// Token: 0x06003EE0 RID: 16096 RVA: 0x00063AE5 File Offset: 0x00061CE5
	public TreeNodeVector() : this(MothershipApiPINVOKE.new_TreeNodeVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EE1 RID: 16097 RVA: 0x00063B00 File Offset: 0x00061D00
	public TreeNodeVector(TreeNodeVector other) : this(MothershipApiPINVOKE.new_TreeNodeVector__SWIG_1(TreeNodeVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EE2 RID: 16098 RVA: 0x00063B21 File Offset: 0x00061D21
	public void Clear()
	{
		MothershipApiPINVOKE.TreeNodeVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EE3 RID: 16099 RVA: 0x00063B3B File Offset: 0x00061D3B
	public void Add(TreeNodeDefinition x)
	{
		MothershipApiPINVOKE.TreeNodeVector_Add(this.swigCPtr, TreeNodeDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EE4 RID: 16100 RVA: 0x00063B5B File Offset: 0x00061D5B
	private uint size()
	{
		uint result = MothershipApiPINVOKE.TreeNodeVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EE5 RID: 16101 RVA: 0x00063B75 File Offset: 0x00061D75
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.TreeNodeVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EE6 RID: 16102 RVA: 0x00063B8F File Offset: 0x00061D8F
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.TreeNodeVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EE7 RID: 16103 RVA: 0x00063BA9 File Offset: 0x00061DA9
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.TreeNodeVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EE8 RID: 16104 RVA: 0x00063BC4 File Offset: 0x00061DC4
	public TreeNodeVector(int capacity) : this(MothershipApiPINVOKE.new_TreeNodeVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EE9 RID: 16105 RVA: 0x00063BE0 File Offset: 0x00061DE0
	private TreeNodeDefinition getitemcopy(int index)
	{
		TreeNodeDefinition result = new TreeNodeDefinition(MothershipApiPINVOKE.TreeNodeVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EEA RID: 16106 RVA: 0x00063C01 File Offset: 0x00061E01
	private TreeNodeDefinition getitem(int index)
	{
		TreeNodeDefinition result = new TreeNodeDefinition(MothershipApiPINVOKE.TreeNodeVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003EEB RID: 16107 RVA: 0x00063C22 File Offset: 0x00061E22
	private void setitem(int index, TreeNodeDefinition val)
	{
		MothershipApiPINVOKE.TreeNodeVector_setitem(this.swigCPtr, index, TreeNodeDefinition.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EEC RID: 16108 RVA: 0x00063C43 File Offset: 0x00061E43
	public void AddRange(TreeNodeVector values)
	{
		MothershipApiPINVOKE.TreeNodeVector_AddRange(this.swigCPtr, TreeNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EED RID: 16109 RVA: 0x00063C63 File Offset: 0x00061E63
	private void _insert(int index, TreeNodeDefinition x)
	{
		MothershipApiPINVOKE.TreeNodeVector__insert(this.swigCPtr, index, TreeNodeDefinition.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EEE RID: 16110 RVA: 0x00063C84 File Offset: 0x00061E84
	private void _insertRange(int index, TreeNodeVector values)
	{
		MothershipApiPINVOKE.TreeNodeVector__insertRange(this.swigCPtr, index, TreeNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EEF RID: 16111 RVA: 0x00063CA5 File Offset: 0x00061EA5
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.TreeNodeVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EF0 RID: 16112 RVA: 0x00063CC0 File Offset: 0x00061EC0
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.TreeNodeVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EF1 RID: 16113 RVA: 0x00063CDC File Offset: 0x00061EDC
	public void Reverse()
	{
		MothershipApiPINVOKE.TreeNodeVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EF2 RID: 16114 RVA: 0x00063CF6 File Offset: 0x00061EF6
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.TreeNodeVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003EF3 RID: 16115 RVA: 0x00063D12 File Offset: 0x00061F12
	private void _setRange(int index, TreeNodeVector values)
	{
		MothershipApiPINVOKE.TreeNodeVector__setRange(this.swigCPtr, index, TreeNodeVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000569 RID: 1385
	private HandleRef swigCPtr;

	// Token: 0x0400056A RID: 1386
	protected bool swigCMemOwn;

	// Token: 0x020003D4 RID: 980
	public sealed class TreeNodeVectorEnumerator : IEnumerator, IEnumerator<TreeNodeDefinition>, IDisposable
	{
		// Token: 0x060048CA RID: 18634 RVA: 0x00079E82 File Offset: 0x00078082
		public TreeNodeVectorEnumerator(TreeNodeVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060048CB RID: 18635 RVA: 0x00079EB0 File Offset: 0x000780B0
		public TreeNodeDefinition Current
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
				return (TreeNodeDefinition)this.currentObject;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060048CC RID: 18636 RVA: 0x00079F0A File Offset: 0x0007810A
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048CD RID: 18637 RVA: 0x00079F14 File Offset: 0x00078114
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

		// Token: 0x060048CE RID: 18638 RVA: 0x00079F74 File Offset: 0x00078174
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x00079FA2 File Offset: 0x000781A2
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000773 RID: 1907
		private TreeNodeVector collectionRef;

		// Token: 0x04000774 RID: 1908
		private int currentIndex;

		// Token: 0x04000775 RID: 1909
		private object currentObject;

		// Token: 0x04000776 RID: 1910
		private int currentSize;
	}
}
