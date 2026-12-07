using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200017C RID: 380
public class MatchedPlayerSessionMap : IDisposable, IDictionary<string, MatchedPlayerSession>, ICollection<KeyValuePair<string, MatchedPlayerSession>>, IEnumerable<KeyValuePair<string, MatchedPlayerSession>>, IEnumerable
{
	// Token: 0x060011F0 RID: 4592 RVA: 0x00037B8F File Offset: 0x00035D8F
	internal MatchedPlayerSessionMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x00037BAB File Offset: 0x00035DAB
	internal static HandleRef getCPtr(MatchedPlayerSessionMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x00037BC2 File Offset: 0x00035DC2
	internal static HandleRef swigRelease(MatchedPlayerSessionMap obj)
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

	// Token: 0x060011F3 RID: 4595 RVA: 0x00037BFC File Offset: 0x00035DFC
	~MatchedPlayerSessionMap()
	{
		this.Dispose(false);
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x00037C2C File Offset: 0x00035E2C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x00037C3C File Offset: 0x00035E3C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchedPlayerSessionMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000284 RID: 644
	public MatchedPlayerSession this[string key]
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

	// Token: 0x060011F8 RID: 4600 RVA: 0x00037CEB File Offset: 0x00035EEB
	public bool TryGetValue(string key, out MatchedPlayerSession value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00037D05 File Offset: 0x00035F05
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x060011FA RID: 4602 RVA: 0x00037D0D File Offset: 0x00035F0D
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x060011FB RID: 4603 RVA: 0x00037D10 File Offset: 0x00035F10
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

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x060011FC RID: 4604 RVA: 0x00037D58 File Offset: 0x00035F58
	public ICollection<MatchedPlayerSession> Values
	{
		get
		{
			ICollection<MatchedPlayerSession> collection = new List<MatchedPlayerSession>();
			foreach (KeyValuePair<string, MatchedPlayerSession> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00037DB0 File Offset: 0x00035FB0
	public void Add(KeyValuePair<string, MatchedPlayerSession> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x00037E01 File Offset: 0x00036001
	public bool Remove(KeyValuePair<string, MatchedPlayerSession> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00037E1B File Offset: 0x0003601B
	public bool Contains(KeyValuePair<string, MatchedPlayerSession> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00037E36 File Offset: 0x00036036
	public void CopyTo(KeyValuePair<string, MatchedPlayerSession>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x00037E40 File Offset: 0x00036040
	public void CopyTo(KeyValuePair<string, MatchedPlayerSession>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, MatchedPlayerSession>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x00037EE0 File Offset: 0x000360E0
	IEnumerator<KeyValuePair<string, MatchedPlayerSession>> IEnumerable<KeyValuePair<string, MatchedPlayerSession>>.GetEnumerator()
	{
		return new MatchedPlayerSessionMap.MatchedPlayerSessionMapEnumerator(this);
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x00037EE8 File Offset: 0x000360E8
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new MatchedPlayerSessionMap.MatchedPlayerSessionMapEnumerator(this);
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00037EF0 File Offset: 0x000360F0
	public MatchedPlayerSessionMap.MatchedPlayerSessionMapEnumerator GetEnumerator()
	{
		return new MatchedPlayerSessionMap.MatchedPlayerSessionMapEnumerator(this);
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00037EF8 File Offset: 0x000360F8
	public MatchedPlayerSessionMap() : this(MothershipApiPINVOKE.new_MatchedPlayerSessionMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x00037F13 File Offset: 0x00036113
	public MatchedPlayerSessionMap(MatchedPlayerSessionMap other) : this(MothershipApiPINVOKE.new_MatchedPlayerSessionMap__SWIG_1(MatchedPlayerSessionMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00037F34 File Offset: 0x00036134
	private uint size()
	{
		uint result = MothershipApiPINVOKE.MatchedPlayerSessionMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00037F4E File Offset: 0x0003614E
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.MatchedPlayerSessionMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x00037F68 File Offset: 0x00036168
	public void Clear()
	{
		MothershipApiPINVOKE.MatchedPlayerSessionMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x00037F82 File Offset: 0x00036182
	private MatchedPlayerSession getitem(string key)
	{
		MatchedPlayerSession result = new MatchedPlayerSession(MothershipApiPINVOKE.MatchedPlayerSessionMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00037FA3 File Offset: 0x000361A3
	private void setitem(string key, MatchedPlayerSession x)
	{
		MothershipApiPINVOKE.MatchedPlayerSessionMap_setitem(this.swigCPtr, key, MatchedPlayerSession.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x00037FC4 File Offset: 0x000361C4
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.MatchedPlayerSessionMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x00037FDF File Offset: 0x000361DF
	public void Add(string key, MatchedPlayerSession val)
	{
		MothershipApiPINVOKE.MatchedPlayerSessionMap_Add(this.swigCPtr, key, MatchedPlayerSession.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x00038000 File Offset: 0x00036200
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.MatchedPlayerSessionMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x0003801B File Offset: 0x0003621B
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.MatchedPlayerSessionMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00038035 File Offset: 0x00036235
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.MatchedPlayerSessionMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001211 RID: 4625 RVA: 0x00038050 File Offset: 0x00036250
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.MatchedPlayerSessionMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000364 RID: 868
	private HandleRef swigCPtr;

	// Token: 0x04000365 RID: 869
	protected bool swigCMemOwn;

	// Token: 0x02000385 RID: 901
	public sealed class MatchedPlayerSessionMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, MatchedPlayerSession>>, IDisposable
	{
		// Token: 0x06004729 RID: 18217 RVA: 0x00076AAA File Offset: 0x00074CAA
		public MatchedPlayerSessionMapEnumerator(MatchedPlayerSessionMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x0600472A RID: 18218 RVA: 0x00076AEC File Offset: 0x00074CEC
		public KeyValuePair<string, MatchedPlayerSession> Current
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
				return (KeyValuePair<string, MatchedPlayerSession>)this.currentObject;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x0600472B RID: 18219 RVA: 0x00076B46 File Offset: 0x00074D46
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x00076B54 File Offset: 0x00074D54
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, MatchedPlayerSession>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x0600472D RID: 18221 RVA: 0x00076BCC File Offset: 0x00074DCC
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600472E RID: 18222 RVA: 0x00076BFA File Offset: 0x00074DFA
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x040006C2 RID: 1730
		private MatchedPlayerSessionMap collectionRef;

		// Token: 0x040006C3 RID: 1731
		private IList<string> keyCollection;

		// Token: 0x040006C4 RID: 1732
		private int currentIndex;

		// Token: 0x040006C5 RID: 1733
		private object currentObject;

		// Token: 0x040006C6 RID: 1734
		private int currentSize;
	}
}
