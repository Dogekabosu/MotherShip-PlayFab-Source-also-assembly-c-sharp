using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001E3 RID: 483
public class PlayerLookupVector : IDisposable, IEnumerable, IEnumerable<PlayerLookupEntry>
{
	// Token: 0x0600366D RID: 13933 RVA: 0x0004D662 File Offset: 0x0004B862
	internal PlayerLookupVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600366E RID: 13934 RVA: 0x0004D67E File Offset: 0x0004B87E
	internal static HandleRef getCPtr(PlayerLookupVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600366F RID: 13935 RVA: 0x0004D695 File Offset: 0x0004B895
	internal static HandleRef swigRelease(PlayerLookupVector obj)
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

	// Token: 0x06003670 RID: 13936 RVA: 0x0004D6CC File Offset: 0x0004B8CC
	~PlayerLookupVector()
	{
		this.Dispose(false);
	}

	// Token: 0x06003671 RID: 13937 RVA: 0x0004D6FC File Offset: 0x0004B8FC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003672 RID: 13938 RVA: 0x0004D70C File Offset: 0x0004B90C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerLookupVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06003673 RID: 13939 RVA: 0x0004D784 File Offset: 0x0004B984
	public PlayerLookupVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			PlayerLookupEntry x = (PlayerLookupEntry)obj;
			this.Add(x);
		}
	}

	// Token: 0x06003674 RID: 13940 RVA: 0x0004D7EC File Offset: 0x0004B9EC
	public PlayerLookupVector(IEnumerable<PlayerLookupEntry> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (PlayerLookupEntry x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000452 RID: 1106
	// (get) Token: 0x06003675 RID: 13941 RVA: 0x0004D848 File Offset: 0x0004BA48
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000453 RID: 1107
	// (get) Token: 0x06003676 RID: 13942 RVA: 0x0004D84B File Offset: 0x0004BA4B
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000454 RID: 1108
	public PlayerLookupEntry this[int index]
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

	// Token: 0x06003679 RID: 13945 RVA: 0x0004D891 File Offset: 0x0004BA91
	public void Insert(int index, PlayerLookupEntry value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x0600367A RID: 13946 RVA: 0x0004D8B8 File Offset: 0x0004BAB8
	public void InsertRange(int index, PlayerLookupVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x0600367B RID: 13947 RVA: 0x0004D8DF File Offset: 0x0004BADF
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x0600367C RID: 13948 RVA: 0x0004D908 File Offset: 0x0004BB08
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

	// Token: 0x0600367D RID: 13949 RVA: 0x0004D968 File Offset: 0x0004BB68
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

	// Token: 0x0600367E RID: 13950 RVA: 0x0004D9C8 File Offset: 0x0004BBC8
	public void SetRange(int index, PlayerLookupVector values)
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

	// Token: 0x17000455 RID: 1109
	// (get) Token: 0x0600367F RID: 13951 RVA: 0x0004DA1E File Offset: 0x0004BC1E
	// (set) Token: 0x06003680 RID: 13952 RVA: 0x0004DA26 File Offset: 0x0004BC26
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

	// Token: 0x17000456 RID: 1110
	// (get) Token: 0x06003681 RID: 13953 RVA: 0x0004DA47 File Offset: 0x0004BC47
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000457 RID: 1111
	// (get) Token: 0x06003682 RID: 13954 RVA: 0x0004DA4F File Offset: 0x0004BC4F
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000458 RID: 1112
	// (get) Token: 0x06003683 RID: 13955 RVA: 0x0004DA57 File Offset: 0x0004BC57
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003684 RID: 13956 RVA: 0x0004DA5A File Offset: 0x0004BC5A
	public void CopyTo(PlayerLookupEntry[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06003685 RID: 13957 RVA: 0x0004DA6B File Offset: 0x0004BC6B
	public void CopyTo(PlayerLookupEntry[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06003686 RID: 13958 RVA: 0x0004DA7C File Offset: 0x0004BC7C
	public void CopyTo(int index, PlayerLookupEntry[] array, int arrayIndex, int count)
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

	// Token: 0x06003687 RID: 13959 RVA: 0x0004DB40 File Offset: 0x0004BD40
	public PlayerLookupEntry[] ToArray()
	{
		PlayerLookupEntry[] array = new PlayerLookupEntry[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06003688 RID: 13960 RVA: 0x0004DB61 File Offset: 0x0004BD61
	IEnumerator<PlayerLookupEntry> IEnumerable<PlayerLookupEntry>.GetEnumerator()
	{
		return new PlayerLookupVector.PlayerLookupVectorEnumerator(this);
	}

	// Token: 0x06003689 RID: 13961 RVA: 0x0004DB69 File Offset: 0x0004BD69
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new PlayerLookupVector.PlayerLookupVectorEnumerator(this);
	}

	// Token: 0x0600368A RID: 13962 RVA: 0x0004DB71 File Offset: 0x0004BD71
	public PlayerLookupVector.PlayerLookupVectorEnumerator GetEnumerator()
	{
		return new PlayerLookupVector.PlayerLookupVectorEnumerator(this);
	}

	// Token: 0x0600368B RID: 13963 RVA: 0x0004DB79 File Offset: 0x0004BD79
	public PlayerLookupVector() : this(MothershipApiPINVOKE.new_PlayerLookupVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600368C RID: 13964 RVA: 0x0004DB94 File Offset: 0x0004BD94
	public PlayerLookupVector(PlayerLookupVector other) : this(MothershipApiPINVOKE.new_PlayerLookupVector__SWIG_1(PlayerLookupVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600368D RID: 13965 RVA: 0x0004DBB5 File Offset: 0x0004BDB5
	public void Clear()
	{
		MothershipApiPINVOKE.PlayerLookupVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600368E RID: 13966 RVA: 0x0004DBCF File Offset: 0x0004BDCF
	public void Add(PlayerLookupEntry x)
	{
		MothershipApiPINVOKE.PlayerLookupVector_Add(this.swigCPtr, PlayerLookupEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600368F RID: 13967 RVA: 0x0004DBEF File Offset: 0x0004BDEF
	private uint size()
	{
		uint result = MothershipApiPINVOKE.PlayerLookupVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003690 RID: 13968 RVA: 0x0004DC09 File Offset: 0x0004BE09
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.PlayerLookupVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003691 RID: 13969 RVA: 0x0004DC23 File Offset: 0x0004BE23
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.PlayerLookupVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003692 RID: 13970 RVA: 0x0004DC3D File Offset: 0x0004BE3D
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.PlayerLookupVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003693 RID: 13971 RVA: 0x0004DC58 File Offset: 0x0004BE58
	public PlayerLookupVector(int capacity) : this(MothershipApiPINVOKE.new_PlayerLookupVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x0004DC74 File Offset: 0x0004BE74
	private PlayerLookupEntry getitemcopy(int index)
	{
		PlayerLookupEntry result = new PlayerLookupEntry(MothershipApiPINVOKE.PlayerLookupVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003695 RID: 13973 RVA: 0x0004DC95 File Offset: 0x0004BE95
	private PlayerLookupEntry getitem(int index)
	{
		PlayerLookupEntry result = new PlayerLookupEntry(MothershipApiPINVOKE.PlayerLookupVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003696 RID: 13974 RVA: 0x0004DCB6 File Offset: 0x0004BEB6
	private void setitem(int index, PlayerLookupEntry val)
	{
		MothershipApiPINVOKE.PlayerLookupVector_setitem(this.swigCPtr, index, PlayerLookupEntry.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003697 RID: 13975 RVA: 0x0004DCD7 File Offset: 0x0004BED7
	public void AddRange(PlayerLookupVector values)
	{
		MothershipApiPINVOKE.PlayerLookupVector_AddRange(this.swigCPtr, PlayerLookupVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003698 RID: 13976 RVA: 0x0004DCF7 File Offset: 0x0004BEF7
	private void _insert(int index, PlayerLookupEntry x)
	{
		MothershipApiPINVOKE.PlayerLookupVector__insert(this.swigCPtr, index, PlayerLookupEntry.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003699 RID: 13977 RVA: 0x0004DD18 File Offset: 0x0004BF18
	private void _insertRange(int index, PlayerLookupVector values)
	{
		MothershipApiPINVOKE.PlayerLookupVector__insertRange(this.swigCPtr, index, PlayerLookupVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600369A RID: 13978 RVA: 0x0004DD39 File Offset: 0x0004BF39
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.PlayerLookupVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600369B RID: 13979 RVA: 0x0004DD54 File Offset: 0x0004BF54
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.PlayerLookupVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600369C RID: 13980 RVA: 0x0004DD70 File Offset: 0x0004BF70
	public void Reverse()
	{
		MothershipApiPINVOKE.PlayerLookupVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600369D RID: 13981 RVA: 0x0004DD8A File Offset: 0x0004BF8A
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.PlayerLookupVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600369E RID: 13982 RVA: 0x0004DDA6 File Offset: 0x0004BFA6
	private void _setRange(int index, PlayerLookupVector values)
	{
		MothershipApiPINVOKE.PlayerLookupVector__setRange(this.swigCPtr, index, PlayerLookupVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000466 RID: 1126
	private HandleRef swigCPtr;

	// Token: 0x04000467 RID: 1127
	protected bool swigCMemOwn;

	// Token: 0x020003A3 RID: 931
	public sealed class PlayerLookupVectorEnumerator : IEnumerator, IEnumerator<PlayerLookupEntry>, IDisposable
	{
		// Token: 0x060047DE RID: 18398 RVA: 0x00078572 File Offset: 0x00076772
		public PlayerLookupVectorEnumerator(PlayerLookupVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060047DF RID: 18399 RVA: 0x000785A0 File Offset: 0x000767A0
		public PlayerLookupEntry Current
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
				return (PlayerLookupEntry)this.currentObject;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060047E0 RID: 18400 RVA: 0x000785FA File Offset: 0x000767FA
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060047E1 RID: 18401 RVA: 0x00078604 File Offset: 0x00076804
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

		// Token: 0x060047E2 RID: 18402 RVA: 0x00078664 File Offset: 0x00076864
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060047E3 RID: 18403 RVA: 0x00078692 File Offset: 0x00076892
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400071C RID: 1820
		private PlayerLookupVector collectionRef;

		// Token: 0x0400071D RID: 1821
		private int currentIndex;

		// Token: 0x0400071E RID: 1822
		private object currentObject;

		// Token: 0x0400071F RID: 1823
		private int currentSize;
	}
}
