using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000182 RID: 386
public class MatchmakingTicketPlayerMap : IDisposable, IDictionary<string, MatchmakingTicketPlayer>, ICollection<KeyValuePair<string, MatchmakingTicketPlayer>>, IEnumerable<KeyValuePair<string, MatchmakingTicketPlayer>>, IEnumerable
{
	// Token: 0x0600127D RID: 4733 RVA: 0x000390DF File Offset: 0x000372DF
	internal MatchmakingTicketPlayerMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x000390FB File Offset: 0x000372FB
	internal static HandleRef getCPtr(MatchmakingTicketPlayerMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x00039112 File Offset: 0x00037312
	internal static HandleRef swigRelease(MatchmakingTicketPlayerMap obj)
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

	// Token: 0x06001280 RID: 4736 RVA: 0x0003914C File Offset: 0x0003734C
	~MatchmakingTicketPlayerMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x0003917C File Offset: 0x0003737C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x0003918C File Offset: 0x0003738C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchmakingTicketPlayerMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700029D RID: 669
	public MatchmakingTicketPlayer this[string key]
	{
		get
		{
			if (!this.ContainsKey(key))
			{
				throw new ArgumentOutOfRangeException("key", "The given key '" + key + "' was not present in the dictionary.");
			}
			return this.getitem(key);
		}
		set
		{
			this.setitem(key, value);
		}
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x0003923B File Offset: 0x0003743B
	public bool TryGetValue(string key, out MatchmakingTicketPlayer value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06001286 RID: 4742 RVA: 0x00039255 File Offset: 0x00037455
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06001287 RID: 4743 RVA: 0x0003925D File Offset: 0x0003745D
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06001288 RID: 4744 RVA: 0x00039260 File Offset: 0x00037460
	public ICollection<string> Keys
	{
		get
		{
			ICollection<string> collection = new List<string>();
			int count = this.Count;
			if (count > 0)
			{
				IntPtr swigiterator = this.create_iterator_begin();
				for (int i = 0; i < count; i++)
				{
					collection.Add(this.get_next_key(swigiterator));
				}
				this.destroy_iterator(swigiterator);
			}
			return collection;
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06001289 RID: 4745 RVA: 0x000392A8 File Offset: 0x000374A8
	public ICollection<MatchmakingTicketPlayer> Values
	{
		get
		{
			ICollection<MatchmakingTicketPlayer> collection = new List<MatchmakingTicketPlayer>();
			foreach (KeyValuePair<string, MatchmakingTicketPlayer> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x00039300 File Offset: 0x00037500
	public void Add(KeyValuePair<string, MatchmakingTicketPlayer> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x00039351 File Offset: 0x00037551
	public bool Remove(KeyValuePair<string, MatchmakingTicketPlayer> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x0003936B File Offset: 0x0003756B
	public bool Contains(KeyValuePair<string, MatchmakingTicketPlayer> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x00039386 File Offset: 0x00037586
	public void CopyTo(KeyValuePair<string, MatchmakingTicketPlayer>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x00039390 File Offset: 0x00037590
	public void CopyTo(KeyValuePair<string, MatchmakingTicketPlayer>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex", "Value is less than zero");
		}
		if (array.Rank > 1)
		{
			throw new ArgumentException("Multi dimensional array.", "array");
		}
		if (arrayIndex + this.Count > array.Length)
		{
			throw new ArgumentException("Number of elements to copy is too large.");
		}
		IList<string> list = new List<string>(this.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			string key = list[i];
			array.SetValue(new KeyValuePair<string, MatchmakingTicketPlayer>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x00039430 File Offset: 0x00037630
	IEnumerator<KeyValuePair<string, MatchmakingTicketPlayer>> IEnumerable<KeyValuePair<string, MatchmakingTicketPlayer>>.GetEnumerator()
	{
		return new MatchmakingTicketPlayerMap.MatchmakingTicketPlayerMapEnumerator(this);
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x00039438 File Offset: 0x00037638
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new MatchmakingTicketPlayerMap.MatchmakingTicketPlayerMapEnumerator(this);
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x00039440 File Offset: 0x00037640
	public MatchmakingTicketPlayerMap.MatchmakingTicketPlayerMapEnumerator GetEnumerator()
	{
		return new MatchmakingTicketPlayerMap.MatchmakingTicketPlayerMapEnumerator(this);
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x00039448 File Offset: 0x00037648
	public MatchmakingTicketPlayerMap() : this(MothershipApiPINVOKE.new_MatchmakingTicketPlayerMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x00039463 File Offset: 0x00037663
	public MatchmakingTicketPlayerMap(MatchmakingTicketPlayerMap other) : this(MothershipApiPINVOKE.new_MatchmakingTicketPlayerMap__SWIG_1(MatchmakingTicketPlayerMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x00039484 File Offset: 0x00037684
	private uint size()
	{
		uint result = MothershipApiPINVOKE.MatchmakingTicketPlayerMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x0003949E File Offset: 0x0003769E
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.MatchmakingTicketPlayerMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x000394B8 File Offset: 0x000376B8
	public void Clear()
	{
		MothershipApiPINVOKE.MatchmakingTicketPlayerMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x000394D2 File Offset: 0x000376D2
	private MatchmakingTicketPlayer getitem(string key)
	{
		MatchmakingTicketPlayer result = new MatchmakingTicketPlayer(MothershipApiPINVOKE.MatchmakingTicketPlayerMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x000394F3 File Offset: 0x000376F3
	private void setitem(string key, MatchmakingTicketPlayer x)
	{
		MothershipApiPINVOKE.MatchmakingTicketPlayerMap_setitem(this.swigCPtr, key, MatchmakingTicketPlayer.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x00039514 File Offset: 0x00037714
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.MatchmakingTicketPlayerMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x0003952F File Offset: 0x0003772F
	public void Add(string key, MatchmakingTicketPlayer val)
	{
		MothershipApiPINVOKE.MatchmakingTicketPlayerMap_Add(this.swigCPtr, key, MatchmakingTicketPlayer.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x00039550 File Offset: 0x00037750
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.MatchmakingTicketPlayerMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x0003956B File Offset: 0x0003776B
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.MatchmakingTicketPlayerMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x00039585 File Offset: 0x00037785
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.MatchmakingTicketPlayerMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x000395A0 File Offset: 0x000377A0
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.MatchmakingTicketPlayerMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000378 RID: 888
	private HandleRef swigCPtr;

	// Token: 0x04000379 RID: 889
	protected bool swigCMemOwn;

	// Token: 0x02000387 RID: 903
	public sealed class MatchmakingTicketPlayerMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, MatchmakingTicketPlayer>>, IDisposable
	{
		// Token: 0x06004735 RID: 18229 RVA: 0x00076D3A File Offset: 0x00074F3A
		public MatchmakingTicketPlayerMapEnumerator(MatchmakingTicketPlayerMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06004736 RID: 18230 RVA: 0x00076D7C File Offset: 0x00074F7C
		public KeyValuePair<string, MatchmakingTicketPlayer> Current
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
				return (KeyValuePair<string, MatchmakingTicketPlayer>)this.currentObject;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06004737 RID: 18231 RVA: 0x00076DD6 File Offset: 0x00074FD6
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004738 RID: 18232 RVA: 0x00076DE4 File Offset: 0x00074FE4
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, MatchmakingTicketPlayer>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x06004739 RID: 18233 RVA: 0x00076E5C File Offset: 0x0007505C
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600473A RID: 18234 RVA: 0x00076E8A File Offset: 0x0007508A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006CB RID: 1739
		private MatchmakingTicketPlayerMap collectionRef;

		// Token: 0x040006CC RID: 1740
		private IList<string> keyCollection;

		// Token: 0x040006CD RID: 1741
		private int currentIndex;

		// Token: 0x040006CE RID: 1742
		private object currentObject;

		// Token: 0x040006CF RID: 1743
		private int currentSize;
	}
}
