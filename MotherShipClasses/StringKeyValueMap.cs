using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200024E RID: 590
public class StringKeyValueMap : IDisposable, IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	// Token: 0x06003C2B RID: 15403 RVA: 0x0005D93F File Offset: 0x0005BB3F
	internal StringKeyValueMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003C2C RID: 15404 RVA: 0x0005D95B File Offset: 0x0005BB5B
	internal static HandleRef getCPtr(StringKeyValueMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003C2D RID: 15405 RVA: 0x0005D972 File Offset: 0x0005BB72
	internal static HandleRef swigRelease(StringKeyValueMap obj)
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

	// Token: 0x06003C2E RID: 15406 RVA: 0x0005D9AC File Offset: 0x0005BBAC
	~StringKeyValueMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06003C2F RID: 15407 RVA: 0x0005D9DC File Offset: 0x0005BBDC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003C30 RID: 15408 RVA: 0x0005D9EC File Offset: 0x0005BBEC
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StringKeyValueMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000533 RID: 1331
	public string this[string key]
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

	// Token: 0x06003C33 RID: 15411 RVA: 0x0005DA9B File Offset: 0x0005BC9B
	public bool TryGetValue(string key, out string value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x17000534 RID: 1332
	// (get) Token: 0x06003C34 RID: 15412 RVA: 0x0005DAB5 File Offset: 0x0005BCB5
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000535 RID: 1333
	// (get) Token: 0x06003C35 RID: 15413 RVA: 0x0005DABD File Offset: 0x0005BCBD
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000536 RID: 1334
	// (get) Token: 0x06003C36 RID: 15414 RVA: 0x0005DAC0 File Offset: 0x0005BCC0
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

	// Token: 0x17000537 RID: 1335
	// (get) Token: 0x06003C37 RID: 15415 RVA: 0x0005DB08 File Offset: 0x0005BD08
	public ICollection<string> Values
	{
		get
		{
			ICollection<string> collection = new List<string>();
			foreach (KeyValuePair<string, string> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06003C38 RID: 15416 RVA: 0x0005DB60 File Offset: 0x0005BD60
	public void Add(KeyValuePair<string, string> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06003C39 RID: 15417 RVA: 0x0005DBB1 File Offset: 0x0005BDB1
	public bool Remove(KeyValuePair<string, string> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06003C3A RID: 15418 RVA: 0x0005DBCB File Offset: 0x0005BDCB
	public bool Contains(KeyValuePair<string, string> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06003C3B RID: 15419 RVA: 0x0005DBEB File Offset: 0x0005BDEB
	public void CopyTo(KeyValuePair<string, string>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06003C3C RID: 15420 RVA: 0x0005DBF8 File Offset: 0x0005BDF8
	public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, string>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06003C3D RID: 15421 RVA: 0x0005DC98 File Offset: 0x0005BE98
	IEnumerator<KeyValuePair<string, string>> IEnumerable<KeyValuePair<string, string>>.GetEnumerator()
	{
		return new StringKeyValueMap.StringKeyValueMapEnumerator(this);
	}

	// Token: 0x06003C3E RID: 15422 RVA: 0x0005DCA0 File Offset: 0x0005BEA0
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new StringKeyValueMap.StringKeyValueMapEnumerator(this);
	}

	// Token: 0x06003C3F RID: 15423 RVA: 0x0005DCA8 File Offset: 0x0005BEA8
	public StringKeyValueMap.StringKeyValueMapEnumerator GetEnumerator()
	{
		return new StringKeyValueMap.StringKeyValueMapEnumerator(this);
	}

	// Token: 0x06003C40 RID: 15424 RVA: 0x0005DCB0 File Offset: 0x0005BEB0
	public StringKeyValueMap() : this(MothershipApiPINVOKE.new_StringKeyValueMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C41 RID: 15425 RVA: 0x0005DCCB File Offset: 0x0005BECB
	public StringKeyValueMap(StringKeyValueMap other) : this(MothershipApiPINVOKE.new_StringKeyValueMap__SWIG_1(StringKeyValueMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C42 RID: 15426 RVA: 0x0005DCEC File Offset: 0x0005BEEC
	private uint size()
	{
		uint result = MothershipApiPINVOKE.StringKeyValueMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C43 RID: 15427 RVA: 0x0005DD06 File Offset: 0x0005BF06
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.StringKeyValueMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C44 RID: 15428 RVA: 0x0005DD20 File Offset: 0x0005BF20
	public void Clear()
	{
		MothershipApiPINVOKE.StringKeyValueMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C45 RID: 15429 RVA: 0x0005DD3A File Offset: 0x0005BF3A
	private string getitem(string key)
	{
		string result = MothershipApiPINVOKE.StringKeyValueMap_getitem(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C46 RID: 15430 RVA: 0x0005DD55 File Offset: 0x0005BF55
	private void setitem(string key, string x)
	{
		MothershipApiPINVOKE.StringKeyValueMap_setitem(this.swigCPtr, key, x);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C47 RID: 15431 RVA: 0x0005DD71 File Offset: 0x0005BF71
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.StringKeyValueMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C48 RID: 15432 RVA: 0x0005DD8C File Offset: 0x0005BF8C
	public void Add(string key, string val)
	{
		MothershipApiPINVOKE.StringKeyValueMap_Add(this.swigCPtr, key, val);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C49 RID: 15433 RVA: 0x0005DDA8 File Offset: 0x0005BFA8
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.StringKeyValueMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C4A RID: 15434 RVA: 0x0005DDC3 File Offset: 0x0005BFC3
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.StringKeyValueMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C4B RID: 15435 RVA: 0x0005DDDD File Offset: 0x0005BFDD
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.StringKeyValueMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C4C RID: 15436 RVA: 0x0005DDF8 File Offset: 0x0005BFF8
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.StringKeyValueMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400053C RID: 1340
	private HandleRef swigCPtr;

	// Token: 0x0400053D RID: 1341
	protected bool swigCMemOwn;

	// Token: 0x020003CA RID: 970
	public sealed class StringKeyValueMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, string>>, IDisposable
	{
		// Token: 0x0600488E RID: 18574 RVA: 0x00079242 File Offset: 0x00077442
		public StringKeyValueMapEnumerator(StringKeyValueMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x0600488F RID: 18575 RVA: 0x00079284 File Offset: 0x00077484
		public KeyValuePair<string, string> Current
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
				return (KeyValuePair<string, string>)this.currentObject;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06004890 RID: 18576 RVA: 0x000792DE File Offset: 0x000774DE
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06004891 RID: 18577 RVA: 0x000792EC File Offset: 0x000774EC
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, string>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x06004892 RID: 18578 RVA: 0x00079364 File Offset: 0x00077564
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x00079392 File Offset: 0x00077592
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000749 RID: 1865
		private StringKeyValueMap collectionRef;

		// Token: 0x0400074A RID: 1866
		private IList<string> keyCollection;

		// Token: 0x0400074B RID: 1867
		private int currentIndex;

		// Token: 0x0400074C RID: 1868
		private object currentObject;

		// Token: 0x0400074D RID: 1869
		private int currentSize;
	}
}
