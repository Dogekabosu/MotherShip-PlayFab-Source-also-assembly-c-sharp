using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200023A RID: 570
public class SharedGroupDataRecordMap : IDisposable, IDictionary<string, SharedGroupDataRecord>, ICollection<KeyValuePair<string, SharedGroupDataRecord>>, IEnumerable<KeyValuePair<string, SharedGroupDataRecord>>, IEnumerable
{
	// Token: 0x06003B34 RID: 15156 RVA: 0x0005ACB7 File Offset: 0x00058EB7
	internal SharedGroupDataRecordMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B35 RID: 15157 RVA: 0x0005ACD3 File Offset: 0x00058ED3
	internal static HandleRef getCPtr(SharedGroupDataRecordMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B36 RID: 15158 RVA: 0x0005ACEA File Offset: 0x00058EEA
	internal static HandleRef swigRelease(SharedGroupDataRecordMap obj)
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

	// Token: 0x06003B37 RID: 15159 RVA: 0x0005AD24 File Offset: 0x00058F24
	~SharedGroupDataRecordMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06003B38 RID: 15160 RVA: 0x0005AD54 File Offset: 0x00058F54
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003B39 RID: 15161 RVA: 0x0005AD64 File Offset: 0x00058F64
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SharedGroupDataRecordMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000519 RID: 1305
	public SharedGroupDataRecord this[string key]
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

	// Token: 0x06003B3C RID: 15164 RVA: 0x0005AE13 File Offset: 0x00059013
	public bool TryGetValue(string key, out SharedGroupDataRecord value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x06003B3D RID: 15165 RVA: 0x0005AE2D File Offset: 0x0005902D
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x06003B3E RID: 15166 RVA: 0x0005AE35 File Offset: 0x00059035
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x06003B3F RID: 15167 RVA: 0x0005AE38 File Offset: 0x00059038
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

	// Token: 0x1700051D RID: 1309
	// (get) Token: 0x06003B40 RID: 15168 RVA: 0x0005AE80 File Offset: 0x00059080
	public ICollection<SharedGroupDataRecord> Values
	{
		get
		{
			ICollection<SharedGroupDataRecord> collection = new List<SharedGroupDataRecord>();
			foreach (KeyValuePair<string, SharedGroupDataRecord> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06003B41 RID: 15169 RVA: 0x0005AED8 File Offset: 0x000590D8
	public void Add(KeyValuePair<string, SharedGroupDataRecord> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06003B42 RID: 15170 RVA: 0x0005AF29 File Offset: 0x00059129
	public bool Remove(KeyValuePair<string, SharedGroupDataRecord> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06003B43 RID: 15171 RVA: 0x0005AF43 File Offset: 0x00059143
	public bool Contains(KeyValuePair<string, SharedGroupDataRecord> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06003B44 RID: 15172 RVA: 0x0005AF5E File Offset: 0x0005915E
	public void CopyTo(KeyValuePair<string, SharedGroupDataRecord>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06003B45 RID: 15173 RVA: 0x0005AF68 File Offset: 0x00059168
	public void CopyTo(KeyValuePair<string, SharedGroupDataRecord>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, SharedGroupDataRecord>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06003B46 RID: 15174 RVA: 0x0005B008 File Offset: 0x00059208
	IEnumerator<KeyValuePair<string, SharedGroupDataRecord>> IEnumerable<KeyValuePair<string, SharedGroupDataRecord>>.GetEnumerator()
	{
		return new SharedGroupDataRecordMap.SharedGroupDataRecordMapEnumerator(this);
	}

	// Token: 0x06003B47 RID: 15175 RVA: 0x0005B010 File Offset: 0x00059210
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SharedGroupDataRecordMap.SharedGroupDataRecordMapEnumerator(this);
	}

	// Token: 0x06003B48 RID: 15176 RVA: 0x0005B018 File Offset: 0x00059218
	public SharedGroupDataRecordMap.SharedGroupDataRecordMapEnumerator GetEnumerator()
	{
		return new SharedGroupDataRecordMap.SharedGroupDataRecordMapEnumerator(this);
	}

	// Token: 0x06003B49 RID: 15177 RVA: 0x0005B020 File Offset: 0x00059220
	public SharedGroupDataRecordMap() : this(MothershipApiPINVOKE.new_SharedGroupDataRecordMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003B4A RID: 15178 RVA: 0x0005B03B File Offset: 0x0005923B
	public SharedGroupDataRecordMap(SharedGroupDataRecordMap other) : this(MothershipApiPINVOKE.new_SharedGroupDataRecordMap__SWIG_1(SharedGroupDataRecordMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003B4B RID: 15179 RVA: 0x0005B05C File Offset: 0x0005925C
	private uint size()
	{
		uint result = MothershipApiPINVOKE.SharedGroupDataRecordMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B4C RID: 15180 RVA: 0x0005B076 File Offset: 0x00059276
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.SharedGroupDataRecordMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B4D RID: 15181 RVA: 0x0005B090 File Offset: 0x00059290
	public void Clear()
	{
		MothershipApiPINVOKE.SharedGroupDataRecordMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003B4E RID: 15182 RVA: 0x0005B0AA File Offset: 0x000592AA
	private SharedGroupDataRecord getitem(string key)
	{
		SharedGroupDataRecord result = new SharedGroupDataRecord(MothershipApiPINVOKE.SharedGroupDataRecordMap_getitem(this.swigCPtr, key), false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B4F RID: 15183 RVA: 0x0005B0CB File Offset: 0x000592CB
	private void setitem(string key, SharedGroupDataRecord x)
	{
		MothershipApiPINVOKE.SharedGroupDataRecordMap_setitem(this.swigCPtr, key, SharedGroupDataRecord.getCPtr(x));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003B50 RID: 15184 RVA: 0x0005B0EC File Offset: 0x000592EC
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.SharedGroupDataRecordMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B51 RID: 15185 RVA: 0x0005B107 File Offset: 0x00059307
	public void Add(string key, SharedGroupDataRecord val)
	{
		MothershipApiPINVOKE.SharedGroupDataRecordMap_Add(this.swigCPtr, key, SharedGroupDataRecord.getCPtr(val));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003B52 RID: 15186 RVA: 0x0005B128 File Offset: 0x00059328
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.SharedGroupDataRecordMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B53 RID: 15187 RVA: 0x0005B143 File Offset: 0x00059343
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.SharedGroupDataRecordMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B54 RID: 15188 RVA: 0x0005B15D File Offset: 0x0005935D
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.SharedGroupDataRecordMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B55 RID: 15189 RVA: 0x0005B178 File Offset: 0x00059378
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.SharedGroupDataRecordMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000519 RID: 1305
	private HandleRef swigCPtr;

	// Token: 0x0400051A RID: 1306
	protected bool swigCMemOwn;

	// Token: 0x020003C3 RID: 963
	public sealed class SharedGroupDataRecordMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, SharedGroupDataRecord>>, IDisposable
	{
		// Token: 0x0600486C RID: 18540 RVA: 0x00078E22 File Offset: 0x00077022
		public SharedGroupDataRecordMapEnumerator(SharedGroupDataRecordMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x0600486D RID: 18541 RVA: 0x00078E64 File Offset: 0x00077064
		public KeyValuePair<string, SharedGroupDataRecord> Current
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
				return (KeyValuePair<string, SharedGroupDataRecord>)this.currentObject;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x0600486E RID: 18542 RVA: 0x00078EBE File Offset: 0x000770BE
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600486F RID: 18543 RVA: 0x00078ECC File Offset: 0x000770CC
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, SharedGroupDataRecord>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x00078F44 File Offset: 0x00077144
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x00078F72 File Offset: 0x00077172
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x0400073A RID: 1850
		private SharedGroupDataRecordMap collectionRef;

		// Token: 0x0400073B RID: 1851
		private IList<string> keyCollection;

		// Token: 0x0400073C RID: 1852
		private int currentIndex;

		// Token: 0x0400073D RID: 1853
		private object currentObject;

		// Token: 0x0400073E RID: 1854
		private int currentSize;
	}
}
