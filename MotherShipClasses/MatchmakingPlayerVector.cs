using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200017F RID: 383
public class MatchmakingPlayerVector : IDisposable, IEnumerable, IEnumerable<MatchmakingPlayer>
{
	// Token: 0x0600122A RID: 4650 RVA: 0x00038465 File Offset: 0x00036665
	internal MatchmakingPlayerVector(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x00038481 File Offset: 0x00036681
	internal static HandleRef getCPtr(MatchmakingPlayerVector obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x00038498 File Offset: 0x00036698
	internal static HandleRef swigRelease(MatchmakingPlayerVector obj)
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

	// Token: 0x0600122D RID: 4653 RVA: 0x000384D0 File Offset: 0x000366D0
	~MatchmakingPlayerVector()
	{
		this.Dispose(false);
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x00038500 File Offset: 0x00036700
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x00038510 File Offset: 0x00036710
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchmakingPlayerVector(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x00038588 File Offset: 0x00036788
	public MatchmakingPlayerVector(IEnumerable c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (object obj in c)
		{
			MatchmakingPlayer x = (MatchmakingPlayer)obj;
			this.Add(x);
		}
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x000385F0 File Offset: 0x000367F0
	public MatchmakingPlayerVector(IEnumerable<MatchmakingPlayer> c) : this()
	{
		if (c == null)
		{
			throw new ArgumentNullException("c");
		}
		foreach (MatchmakingPlayer x in c)
		{
			this.Add(x);
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06001232 RID: 4658 RVA: 0x0003864C File Offset: 0x0003684C
	public bool IsFixedSize
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06001233 RID: 4659 RVA: 0x0003864F File Offset: 0x0003684F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000290 RID: 656
	public MatchmakingPlayer this[int index]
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

	// Token: 0x06001236 RID: 4662 RVA: 0x00038695 File Offset: 0x00036895
	public void Insert(int index, MatchmakingPlayer value)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insert(index, value);
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x000386BC File Offset: 0x000368BC
	public void InsertRange(int index, MatchmakingPlayerVector values)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to insert at an out of bounds index in this vector");
		}
		this._insertRange(index, values);
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x000386E3 File Offset: 0x000368E3
	public void RemoveAt(int index)
	{
		if (index < 0 || index > this.Count)
		{
			throw new ArgumentOutOfRangeException("index", "Tried to remove an out of bounds index in this vector");
		}
		this._removeAt(index);
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x0003870C File Offset: 0x0003690C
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

	// Token: 0x0600123A RID: 4666 RVA: 0x0003876C File Offset: 0x0003696C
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

	// Token: 0x0600123B RID: 4667 RVA: 0x000387CC File Offset: 0x000369CC
	public void SetRange(int index, MatchmakingPlayerVector values)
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

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x0600123C RID: 4668 RVA: 0x00038822 File Offset: 0x00036A22
	// (set) Token: 0x0600123D RID: 4669 RVA: 0x0003882A File Offset: 0x00036A2A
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

	// Token: 0x17000292 RID: 658
	// (get) Token: 0x0600123E RID: 4670 RVA: 0x0003884B File Offset: 0x00036A4B
	public bool IsEmpty
	{
		get
		{
			return this.empty();
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x0600123F RID: 4671 RVA: 0x00038853 File Offset: 0x00036A53
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x06001240 RID: 4672 RVA: 0x0003885B File Offset: 0x00036A5B
	public bool IsSynchronized
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x0003885E File Offset: 0x00036A5E
	public void CopyTo(MatchmakingPlayer[] array)
	{
		this.CopyTo(0, array, 0, this.Count);
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x0003886F File Offset: 0x00036A6F
	public void CopyTo(MatchmakingPlayer[] array, int arrayIndex)
	{
		this.CopyTo(0, array, arrayIndex, this.Count);
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00038880 File Offset: 0x00036A80
	public void CopyTo(int index, MatchmakingPlayer[] array, int arrayIndex, int count)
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

	// Token: 0x06001244 RID: 4676 RVA: 0x00038944 File Offset: 0x00036B44
	public MatchmakingPlayer[] ToArray()
	{
		MatchmakingPlayer[] array = new MatchmakingPlayer[this.Count];
		this.CopyTo(array);
		return array;
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x00038965 File Offset: 0x00036B65
	IEnumerator<MatchmakingPlayer> IEnumerable<MatchmakingPlayer>.GetEnumerator()
	{
		return new MatchmakingPlayerVector.MatchmakingPlayerVectorEnumerator(this);
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x0003896D File Offset: 0x00036B6D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new MatchmakingPlayerVector.MatchmakingPlayerVectorEnumerator(this);
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x00038975 File Offset: 0x00036B75
	public MatchmakingPlayerVector.MatchmakingPlayerVectorEnumerator GetEnumerator()
	{
		return new MatchmakingPlayerVector.MatchmakingPlayerVectorEnumerator(this);
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x0003897D File Offset: 0x00036B7D
	public MatchmakingPlayerVector() : this(MothershipApiPINVOKE.new_MatchmakingPlayerVector__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x00038998 File Offset: 0x00036B98
	public MatchmakingPlayerVector(MatchmakingPlayerVector other) : this(MothershipApiPINVOKE.new_MatchmakingPlayerVector__SWIG_1(MatchmakingPlayerVector.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x000389B9 File Offset: 0x00036BB9
	public void Clear()
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x000389D3 File Offset: 0x00036BD3
	public void Add(MatchmakingPlayer x)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector_Add(this.swigCPtr, MatchmakingPlayer.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x000389F3 File Offset: 0x00036BF3
	private uint size()
	{
		uint result = MothershipApiPINVOKE.MatchmakingPlayerVector_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00038A0D File Offset: 0x00036C0D
	private bool empty()
	{
		bool result = MothershipApiPINVOKE.MatchmakingPlayerVector_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00038A27 File Offset: 0x00036C27
	private uint capacity()
	{
		uint result = MothershipApiPINVOKE.MatchmakingPlayerVector_capacity(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00038A41 File Offset: 0x00036C41
	private void reserve(uint n)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector_reserve(this.swigCPtr, n);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x00038A5C File Offset: 0x00036C5C
	public MatchmakingPlayerVector(int capacity) : this(MothershipApiPINVOKE.new_MatchmakingPlayerVector__SWIG_2(capacity), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00038A78 File Offset: 0x00036C78
	private MatchmakingPlayer getitemcopy(int index)
	{
		MatchmakingPlayer result = new MatchmakingPlayer(MothershipApiPINVOKE.MatchmakingPlayerVector_getitemcopy(this.swigCPtr, index), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00038A99 File Offset: 0x00036C99
	private MatchmakingPlayer getitem(int index)
	{
		MatchmakingPlayer result = new MatchmakingPlayer(MothershipApiPINVOKE.MatchmakingPlayerVector_getitem(this.swigCPtr, index), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x00038ABA File Offset: 0x00036CBA
	private void setitem(int index, MatchmakingPlayer val)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector_setitem(this.swigCPtr, index, MatchmakingPlayer.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x00038ADB File Offset: 0x00036CDB
	public void AddRange(MatchmakingPlayerVector values)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector_AddRange(this.swigCPtr, MatchmakingPlayerVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x00038AFB File Offset: 0x00036CFB
	private void _insert(int index, MatchmakingPlayer x)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector__insert(this.swigCPtr, index, MatchmakingPlayer.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x00038B1C File Offset: 0x00036D1C
	private void _insertRange(int index, MatchmakingPlayerVector values)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector__insertRange(this.swigCPtr, index, MatchmakingPlayerVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x00038B3D File Offset: 0x00036D3D
	private void _removeAt(int index)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector__removeAt(this.swigCPtr, index);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x00038B58 File Offset: 0x00036D58
	private void _removeRange(int index, int count)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector__removeRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x00038B74 File Offset: 0x00036D74
	public void Reverse()
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector_Reverse(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x00038B8E File Offset: 0x00036D8E
	private void _reverseRange(int index, int count)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector__reverseRange(this.swigCPtr, index, count);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x00038BAA File Offset: 0x00036DAA
	private void _setRange(int index, MatchmakingPlayerVector values)
	{
		MothershipApiPINVOKE.MatchmakingPlayerVector__setRange(this.swigCPtr, index, MatchmakingPlayerVector.getCPtr(values));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400036A RID: 874
	private HandleRef swigCPtr;

	// Token: 0x0400036B RID: 875
	protected bool swigCMemOwn;

	// Token: 0x02000386 RID: 902
	public sealed class MatchmakingPlayerVectorEnumerator : IEnumerator, IEnumerator<MatchmakingPlayer>, IDisposable
	{
		// Token: 0x0600472F RID: 18223 RVA: 0x00076C0A File Offset: 0x00074E0A
		public MatchmakingPlayerVectorEnumerator(MatchmakingPlayerVector collection)
		{
			this.collectionRef = collection;
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06004730 RID: 18224 RVA: 0x00076C38 File Offset: 0x00074E38
		public MatchmakingPlayer Current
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
				return (MatchmakingPlayer)this.currentObject;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06004731 RID: 18225 RVA: 0x00076C92 File Offset: 0x00074E92
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004732 RID: 18226 RVA: 0x00076C9C File Offset: 0x00074E9C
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

		// Token: 0x06004733 RID: 18227 RVA: 0x00076CFC File Offset: 0x00074EFC
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004734 RID: 18228 RVA: 0x00076D2A File Offset: 0x00074F2A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006C7 RID: 1735
		private MatchmakingPlayerVector collectionRef;

		// Token: 0x040006C8 RID: 1736
		private int currentIndex;

		// Token: 0x040006C9 RID: 1737
		private object currentObject;

		// Token: 0x040006CA RID: 1738
		private int currentSize;
	}
}
