using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000256 RID: 598
public class SubscriptionsByPlayerMap : IDisposable, IDictionary<string, SubscriptionsVector>, ICollection<KeyValuePair<string, SubscriptionsVector>>, IEnumerable<KeyValuePair<string, SubscriptionsVector>>, IEnumerable
{
	// Token: 0x06003D48 RID: 15688 RVA: 0x000600F7 File Offset: 0x0005E2F7
	internal SubscriptionsByPlayerMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003D49 RID: 15689 RVA: 0x00060113 File Offset: 0x0005E313
	internal static HandleRef getCPtr(SubscriptionsByPlayerMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003D4A RID: 15690 RVA: 0x0006012A File Offset: 0x0005E32A
	internal static HandleRef swigRelease(SubscriptionsByPlayerMap obj)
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

	// Token: 0x06003D4B RID: 15691 RVA: 0x00060164 File Offset: 0x0005E364
	~SubscriptionsByPlayerMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06003D4C RID: 15692 RVA: 0x00060194 File Offset: 0x0005E394
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003D4D RID: 15693 RVA: 0x000601A4 File Offset: 0x0005E3A4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SubscriptionsByPlayerMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700056C RID: 1388
	public SubscriptionsVector this[string key]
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

	// Token: 0x06003D50 RID: 15696 RVA: 0x00060253 File Offset: 0x0005E453
	public bool TryGetValue(string key, out SubscriptionsVector value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x1700056D RID: 1389
	// (get) Token: 0x06003D51 RID: 15697 RVA: 0x0006026D File Offset: 0x0005E46D
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700056E RID: 1390
	// (get) Token: 0x06003D52 RID: 15698 RVA: 0x00060275 File Offset: 0x0005E475
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700056F RID: 1391
	// (get) Token: 0x06003D53 RID: 15699 RVA: 0x00060278 File Offset: 0x0005E478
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

	// Token: 0x17000570 RID: 1392
	// (get) Token: 0x06003D54 RID: 15700 RVA: 0x000602C0 File Offset: 0x0005E4C0
	public ICollection<SubscriptionsVector> Values
	{
		get
		{
			ICollection<SubscriptionsVector> collection = new List<SubscriptionsVector>();
			foreach (KeyValuePair<string, SubscriptionsVector> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06003D55 RID: 15701 RVA: 0x00060318 File Offset: 0x0005E518
	public void Add(KeyValuePair<string, SubscriptionsVector> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06003D56 RID: 15702 RVA: 0x00060369 File Offset: 0x0005E569
	public bool Remove(KeyValuePair<string, SubscriptionsVector> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06003D57 RID: 15703 RVA: 0x00060383 File Offset: 0x0005E583
	public bool Contains(KeyValuePair<string, SubscriptionsVector> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06003D58 RID: 15704 RVA: 0x0006039E File Offset: 0x0005E59E
	public void CopyTo(KeyValuePair<string, SubscriptionsVector>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06003D59 RID: 15705 RVA: 0x000603A8 File Offset: 0x0005E5A8
	public void CopyTo(KeyValuePair<string, SubscriptionsVector>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, SubscriptionsVector>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06003D5A RID: 15706 RVA: 0x00060448 File Offset: 0x0005E648
	IEnumerator<KeyValuePair<string, SubscriptionsVector>> IEnumerable<KeyValuePair<string, SubscriptionsVector>>.GetEnumerator()
	{
		return new SubscriptionsByPlayerMap.SubscriptionsByPlayerMapEnumerator(this);
	}

	// Token: 0x06003D5B RID: 15707 RVA: 0x00060450 File Offset: 0x0005E650
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SubscriptionsByPlayerMap.SubscriptionsByPlayerMapEnumerator(this);
	}

	// Token: 0x06003D5C RID: 15708 RVA: 0x00060458 File Offset: 0x0005E658
	public SubscriptionsByPlayerMap.SubscriptionsByPlayerMapEnumerator GetEnumerator()
	{
		return new SubscriptionsByPlayerMap.SubscriptionsByPlayerMapEnumerator(this);
	}

	// Token: 0x06003D5D RID: 15709 RVA: 0x00060460 File Offset: 0x0005E660
	public SubscriptionsByPlayerMap() : this(MothershipApiPINVOKE.new_SubscriptionsByPlayerMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D5E RID: 15710 RVA: 0x0006047B File Offset: 0x0005E67B
	public SubscriptionsByPlayerMap(SubscriptionsByPlayerMap other) : this(MothershipApiPINVOKE.new_SubscriptionsByPlayerMap__SWIG_1(SubscriptionsByPlayerMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D5F RID: 15711 RVA: 0x0006049C File Offset: 0x0005E69C
	private uint size()
	{
		uint result = MothershipApiPINVOKE.SubscriptionsByPlayerMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D60 RID: 15712 RVA: 0x000604B6 File Offset: 0x0005E6B6
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.SubscriptionsByPlayerMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D61 RID: 15713 RVA: 0x000604D0 File Offset: 0x0005E6D0
	public void Clear()
	{
		MothershipApiPINVOKE.SubscriptionsByPlayerMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D62 RID: 15714 RVA: 0x000604EA File Offset: 0x0005E6EA
	private SubscriptionsVector getitem(string key)
	{
		SubscriptionsVector result = new SubscriptionsVector(MothershipApiPINVOKE.SubscriptionsByPlayerMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D63 RID: 15715 RVA: 0x0006050B File Offset: 0x0005E70B
	private void setitem(string key, SubscriptionsVector x)
	{
		MothershipApiPINVOKE.SubscriptionsByPlayerMap_setitem(this.swigCPtr, key, SubscriptionsVector.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D64 RID: 15716 RVA: 0x0006052C File Offset: 0x0005E72C
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.SubscriptionsByPlayerMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D65 RID: 15717 RVA: 0x00060547 File Offset: 0x0005E747
	public void Add(string key, SubscriptionsVector val)
	{
		MothershipApiPINVOKE.SubscriptionsByPlayerMap_Add(this.swigCPtr, key, SubscriptionsVector.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003D66 RID: 15718 RVA: 0x00060568 File Offset: 0x0005E768
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.SubscriptionsByPlayerMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D67 RID: 15719 RVA: 0x00060583 File Offset: 0x0005E783
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.SubscriptionsByPlayerMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D68 RID: 15720 RVA: 0x0006059D File Offset: 0x0005E79D
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.SubscriptionsByPlayerMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003D69 RID: 15721 RVA: 0x000605B8 File Offset: 0x0005E7B8
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.SubscriptionsByPlayerMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400054C RID: 1356
	private HandleRef swigCPtr;

	// Token: 0x0400054D RID: 1357
	protected bool swigCMemOwn;

	// Token: 0x020003CE RID: 974
	public sealed class SubscriptionsByPlayerMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, SubscriptionsVector>>, IDisposable
	{
		// Token: 0x060048A6 RID: 18598 RVA: 0x00079732 File Offset: 0x00077932
		public SubscriptionsByPlayerMapEnumerator(SubscriptionsByPlayerMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060048A7 RID: 18599 RVA: 0x00079774 File Offset: 0x00077974
		public KeyValuePair<string, SubscriptionsVector> Current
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
				return (KeyValuePair<string, SubscriptionsVector>)this.currentObject;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060048A8 RID: 18600 RVA: 0x000797CE File Offset: 0x000779CE
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060048A9 RID: 18601 RVA: 0x000797DC File Offset: 0x000779DC
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, SubscriptionsVector>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x00079854 File Offset: 0x00077A54
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x00079882 File Offset: 0x00077A82
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400075A RID: 1882
		private SubscriptionsByPlayerMap collectionRef;

		// Token: 0x0400075B RID: 1883
		private IList<string> keyCollection;

		// Token: 0x0400075C RID: 1884
		private int currentIndex;

		// Token: 0x0400075D RID: 1885
		private object currentObject;

		// Token: 0x0400075E RID: 1886
		private int currentSize;
	}
}
