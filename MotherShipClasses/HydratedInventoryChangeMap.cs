using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000105 RID: 261
public class HydratedInventoryChangeMap : IDisposable, IDictionary<string, MothershipHydratedInventoryChange>, ICollection<KeyValuePair<string, MothershipHydratedInventoryChange>>, IEnumerable<KeyValuePair<string, MothershipHydratedInventoryChange>>, IEnumerable
{
	// Token: 0x06000BBD RID: 3005 RVA: 0x00025E2B File Offset: 0x0002402B
	internal HydratedInventoryChangeMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x00025E47 File Offset: 0x00024047
	internal static HandleRef getCPtr(HydratedInventoryChangeMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x00025E5E File Offset: 0x0002405E
	internal static HandleRef swigRelease(HydratedInventoryChangeMap obj)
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

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00025E98 File Offset: 0x00024098
	~HydratedInventoryChangeMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x00025EC8 File Offset: 0x000240C8
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x00025ED8 File Offset: 0x000240D8
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_HydratedInventoryChangeMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700019C RID: 412
	public MothershipHydratedInventoryChange this[string key]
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

	// Token: 0x06000BC5 RID: 3013 RVA: 0x00025F87 File Offset: 0x00024187
	public bool TryGetValue(string key, out MothershipHydratedInventoryChange value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00025FA1 File Offset: 0x000241A1
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00025FA9 File Offset: 0x000241A9
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00025FAC File Offset: 0x000241AC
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

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00025FF4 File Offset: 0x000241F4
	public ICollection<MothershipHydratedInventoryChange> Values
	{
		get
		{
			ICollection<MothershipHydratedInventoryChange> collection = new List<MothershipHydratedInventoryChange>();
			foreach (KeyValuePair<string, MothershipHydratedInventoryChange> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x0002604C File Offset: 0x0002424C
	public void Add(KeyValuePair<string, MothershipHydratedInventoryChange> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x0002609D File Offset: 0x0002429D
	public bool Remove(KeyValuePair<string, MothershipHydratedInventoryChange> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x000260B7 File Offset: 0x000242B7
	public bool Contains(KeyValuePair<string, MothershipHydratedInventoryChange> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x000260D2 File Offset: 0x000242D2
	public void CopyTo(KeyValuePair<string, MothershipHydratedInventoryChange>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x000260DC File Offset: 0x000242DC
	public void CopyTo(KeyValuePair<string, MothershipHydratedInventoryChange>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, MothershipHydratedInventoryChange>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x0002617C File Offset: 0x0002437C
	IEnumerator<KeyValuePair<string, MothershipHydratedInventoryChange>> IEnumerable<KeyValuePair<string, MothershipHydratedInventoryChange>>.GetEnumerator()
	{
		return new HydratedInventoryChangeMap.HydratedInventoryChangeMapEnumerator(this);
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x00026184 File Offset: 0x00024384
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new HydratedInventoryChangeMap.HydratedInventoryChangeMapEnumerator(this);
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x0002618C File Offset: 0x0002438C
	public HydratedInventoryChangeMap.HydratedInventoryChangeMapEnumerator GetEnumerator()
	{
		return new HydratedInventoryChangeMap.HydratedInventoryChangeMapEnumerator(this);
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x00026194 File Offset: 0x00024394
	public HydratedInventoryChangeMap() : this(MothershipApiPINVOKE.new_HydratedInventoryChangeMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BD3 RID: 3027 RVA: 0x000261AF File Offset: 0x000243AF
	public HydratedInventoryChangeMap(HydratedInventoryChangeMap other) : this(MothershipApiPINVOKE.new_HydratedInventoryChangeMap__SWIG_1(HydratedInventoryChangeMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x000261D0 File Offset: 0x000243D0
	private uint size()
	{
		uint result = MothershipApiPINVOKE.HydratedInventoryChangeMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x000261EA File Offset: 0x000243EA
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.HydratedInventoryChangeMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x00026204 File Offset: 0x00024404
	public void Clear()
	{
		MothershipApiPINVOKE.HydratedInventoryChangeMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x0002621E File Offset: 0x0002441E
	private MothershipHydratedInventoryChange getitem(string key)
	{
		MothershipHydratedInventoryChange result = new MothershipHydratedInventoryChange(MothershipApiPINVOKE.HydratedInventoryChangeMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x0002623F File Offset: 0x0002443F
	private void setitem(string key, MothershipHydratedInventoryChange x)
	{
		MothershipApiPINVOKE.HydratedInventoryChangeMap_setitem(this.swigCPtr, key, MothershipHydratedInventoryChange.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x00026260 File Offset: 0x00024460
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.HydratedInventoryChangeMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x0002627B File Offset: 0x0002447B
	public void Add(string key, MothershipHydratedInventoryChange val)
	{
		MothershipApiPINVOKE.HydratedInventoryChangeMap_Add(this.swigCPtr, key, MothershipHydratedInventoryChange.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x0002629C File Offset: 0x0002449C
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.HydratedInventoryChangeMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x000262B7 File Offset: 0x000244B7
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.HydratedInventoryChangeMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x000262D1 File Offset: 0x000244D1
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.HydratedInventoryChangeMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x000262EC File Offset: 0x000244EC
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.HydratedInventoryChangeMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400026D RID: 621
	private HandleRef swigCPtr;

	// Token: 0x0400026E RID: 622
	protected bool swigCMemOwn;

	// Token: 0x0200035B RID: 859
	public sealed class HydratedInventoryChangeMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, MothershipHydratedInventoryChange>>, IDisposable
	{
		// Token: 0x0600466F RID: 18031 RVA: 0x00075FCA File Offset: 0x000741CA
		public HydratedInventoryChangeMapEnumerator(HydratedInventoryChangeMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06004670 RID: 18032 RVA: 0x0007600C File Offset: 0x0007420C
		public KeyValuePair<string, MothershipHydratedInventoryChange> Current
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
				return (KeyValuePair<string, MothershipHydratedInventoryChange>)this.currentObject;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06004671 RID: 18033 RVA: 0x00076066 File Offset: 0x00074266
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x00076074 File Offset: 0x00074274
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, MothershipHydratedInventoryChange>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x000760EC File Offset: 0x000742EC
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004674 RID: 18036 RVA: 0x0007611A File Offset: 0x0007431A
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400069D RID: 1693
		private HydratedInventoryChangeMap collectionRef;

		// Token: 0x0400069E RID: 1694
		private IList<string> keyCollection;

		// Token: 0x0400069F RID: 1695
		private int currentIndex;

		// Token: 0x040006A0 RID: 1696
		private object currentObject;

		// Token: 0x040006A1 RID: 1697
		private int currentSize;
	}
}
