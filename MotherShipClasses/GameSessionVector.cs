using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020000B6 RID: 182
public class GameSessionVector : IDisposable, IEnumerable, IEnumerable<GameSession>
{
	// Token: 0x06000879 RID: 2169 RVA: 0x0001B3CF File Offset: 0x000195CF
	internal GameSessionVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x0001B3EB File Offset: 0x000195EB
	internal static HandleRef getCPtr(GameSessionVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x0001B402 File Offset: 0x00019602
	internal static HandleRef swigRelease(GameSessionVector obj)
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

	// Token: 0x0600087C RID: 2172 RVA: 0x0001B43C File Offset: 0x0001963C
	~GameSessionVector()
	{
		this.Dispose(false);
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x0001B46C File Offset: 0x0001966C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x0001B47C File Offset: 0x0001967C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GameSessionVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x0001B4F4 File Offset: 0x000196F4
	public GameSessionVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			GameSession x = (GameSession)obj;
			this.Add(x);
		}
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x0001B55C File Offset: 0x0001975C
	public GameSessionVector(IEnumerable<GameSession> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (GameSession x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06000881 RID: 2177 RVA: 0x0001B5B8 File Offset: 0x000197B8
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000882 RID: 2178 RVA: 0x0001B5BB File Offset: 0x000197BB
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000149 RID: 329
	public GameSession this[int index]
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

	// Token: 0x06000885 RID: 2181 RVA: 0x0001B601 File Offset: 0x00019801
	public void Insert(int index, GameSession value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0001B628 File Offset: 0x00019828
	public void InsertRange(int index, GameSessionVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0001B64F File Offset: 0x0001984F
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0001B678 File Offset: 0x00019878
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

	// Token: 0x06000889 RID: 2185 RVA: 0x0001B6D8 File Offset: 0x000198D8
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

	// Token: 0x0600088A RID: 2186 RVA: 0x0001B738 File Offset: 0x00019938
	public void SetRange(int index, GameSessionVector values)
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

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x0600088B RID: 2187 RVA: 0x0001B78E File Offset: 0x0001998E
	// (set) Token: 0x0600088C RID: 2188 RVA: 0x0001B796 File Offset: 0x00019996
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

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x0600088D RID: 2189 RVA: 0x0001B7B7 File Offset: 0x000199B7
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x0600088E RID: 2190 RVA: 0x0001B7BF File Offset: 0x000199BF
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x0600088F RID: 2191 RVA: 0x0001B7C7 File Offset: 0x000199C7
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0001B7CA File Offset: 0x000199CA
	public void CopyTo(GameSession[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x0001B7DB File Offset: 0x000199DB
	public void CopyTo(GameSession[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x0001B7EC File Offset: 0x000199EC
	public void CopyTo(int index, GameSession[] array, int arrayIndex, int count)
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

	// Token: 0x06000893 RID: 2195 RVA: 0x0001B8B0 File Offset: 0x00019AB0
	public GameSession[] ToArray()
	{
		GameSession[] array = new GameSession[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x0001B8D1 File Offset: 0x00019AD1
	IEnumerator<GameSession> IEnumerable<GameSession>.GetEnumerator()
	{
		return new GameSessionVector.GameSessionVectorEnumerator(this);
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0001B8D9 File Offset: 0x00019AD9
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new GameSessionVector.GameSessionVectorEnumerator(this);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x0001B8E1 File Offset: 0x00019AE1
	public GameSessionVector.GameSessionVectorEnumerator GetEnumerator()
	{
		return new GameSessionVector.GameSessionVectorEnumerator(this);
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0001B8E9 File Offset: 0x00019AE9
	public GameSessionVector() : this(MothershipApiPINVOKE.new_GameSessionVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0001B904 File Offset: 0x00019B04
	public GameSessionVector(GameSessionVector other) : this(MothershipApiPINVOKE.new_GameSessionVector__SWIG_1(GameSessionVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0001B925 File Offset: 0x00019B25
	public void Clear()
	{
		MothershipApiPINVOKE.GameSessionVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0001B93F File Offset: 0x00019B3F
	public void Add(GameSession x)
	{
		MothershipApiPINVOKE.GameSessionVector_Add(this.swigCPtr, GameSession.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0001B95F File Offset: 0x00019B5F
	private uint size()
	{
		uint result = MothershipApiPINVOKE.GameSessionVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0001B979 File Offset: 0x00019B79
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.GameSessionVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0001B993 File Offset: 0x00019B93
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.GameSessionVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x0001B9AD File Offset: 0x00019BAD
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.GameSessionVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x0001B9C8 File Offset: 0x00019BC8
	public GameSessionVector(int capacity) : this(MothershipApiPINVOKE.new_GameSessionVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0001B9E4 File Offset: 0x00019BE4
	private GameSession getitemcopy(int index)
	{
		GameSession result = new GameSession(MothershipApiPINVOKE.GameSessionVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x0001BA05 File Offset: 0x00019C05
	private GameSession getitem(int index)
	{
		GameSession result = new GameSession(MothershipApiPINVOKE.GameSessionVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x0001BA26 File Offset: 0x00019C26
	private void setitem(int index, GameSession val)
	{
		MothershipApiPINVOKE.GameSessionVector_setitem(this.swigCPtr, index, GameSession.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x0001BA47 File Offset: 0x00019C47
	public void AddRange(GameSessionVector values)
	{
		MothershipApiPINVOKE.GameSessionVector_AddRange(this.swigCPtr, GameSessionVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0001BA67 File Offset: 0x00019C67
	private void _insert(int index, GameSession x)
	{
		MothershipApiPINVOKE.GameSessionVector__insert(this.swigCPtr, index, GameSession.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x0001BA88 File Offset: 0x00019C88
	private void _insertRange(int index, GameSessionVector values)
	{
		MothershipApiPINVOKE.GameSessionVector__insertRange(this.swigCPtr, index, GameSessionVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x0001BAA9 File Offset: 0x00019CA9
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.GameSessionVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x0001BAC4 File Offset: 0x00019CC4
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.GameSessionVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x0001BAE0 File Offset: 0x00019CE0
	public void Reverse()
	{
		MothershipApiPINVOKE.GameSessionVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x0001BAFA File Offset: 0x00019CFA
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.GameSessionVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x0001BB16 File Offset: 0x00019D16
	private void _setRange(int index, GameSessionVector values)
	{
		MothershipApiPINVOKE.GameSessionVector__setRange(this.swigCPtr, index, GameSessionVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001B6 RID: 438
	private HandleRef swigCPtr;

	// Token: 0x040001B7 RID: 439
	protected bool swigCMemOwn;

	// Token: 0x02000339 RID: 825
	public sealed class GameSessionVectorEnumerator : IEnumerator, IEnumerator<GameSession>, IDisposable
	{
		// Token: 0x060045E3 RID: 17891 RVA: 0x00075D6A File Offset: 0x00073F6A
		public GameSessionVectorEnumerator(GameSessionVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060045E4 RID: 17892 RVA: 0x00075D98 File Offset: 0x00073F98
		public GameSession Current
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
				return (GameSession)this.currentObject;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060045E5 RID: 17893 RVA: 0x00075DF2 File Offset: 0x00073FF2
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060045E6 RID: 17894 RVA: 0x00075DFC File Offset: 0x00073FFC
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

		// Token: 0x060045E7 RID: 17895 RVA: 0x00075E5C File Offset: 0x0007405C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060045E8 RID: 17896 RVA: 0x00075E8A File Offset: 0x0007408A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000695 RID: 1685
		private GameSessionVector collectionRef;

		// Token: 0x04000696 RID: 1686
		private int currentIndex;

		// Token: 0x04000697 RID: 1687
		private object currentObject;

		// Token: 0x04000698 RID: 1688
		private int currentSize;
	}
}
