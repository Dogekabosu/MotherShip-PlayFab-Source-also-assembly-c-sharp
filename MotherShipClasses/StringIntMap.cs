using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200024D RID: 589
public class StringIntMap : IDisposable, IDictionary<string, int>, ICollection<KeyValuePair<string, int>>, IEnumerable<KeyValuePair<string, int>>, IEnumerable
{
	// Token: 0x06003C09 RID: 15369 RVA: 0x0005D473 File Offset: 0x0005B673
	internal StringIntMap(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003C0A RID: 15370 RVA: 0x0005D48F File Offset: 0x0005B68F
	internal static HandleRef getCPtr(StringIntMap obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003C0B RID: 15371 RVA: 0x0005D4A6 File Offset: 0x0005B6A6
	internal static HandleRef swigRelease(StringIntMap obj)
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

	// Token: 0x06003C0C RID: 15372 RVA: 0x0005D4E0 File Offset: 0x0005B6E0
	~StringIntMap()
	{
		this.Dispose(false);
	}

	// Token: 0x06003C0D RID: 15373 RVA: 0x0005D510 File Offset: 0x0005B710
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003C0E RID: 15374 RVA: 0x0005D520 File Offset: 0x0005B720
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StringIntMap(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700052E RID: 1326
	public int this[string key]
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

	// Token: 0x06003C11 RID: 15377 RVA: 0x0005D5CF File Offset: 0x0005B7CF
	public bool TryGetValue(string key, out int value)
	{
		if (this.ContainsKey(key))
		{
			value = this[key];
			return true;
		}
		value = 0;
		return false;
	}

	// Token: 0x1700052F RID: 1327
	// (get) Token: 0x06003C12 RID: 15378 RVA: 0x0005D5E9 File Offset: 0x0005B7E9
	public int Count
	{
		get
		{
			return (int)this.size();
		}
	}

	// Token: 0x17000530 RID: 1328
	// (get) Token: 0x06003C13 RID: 15379 RVA: 0x0005D5F1 File Offset: 0x0005B7F1
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000531 RID: 1329
	// (get) Token: 0x06003C14 RID: 15380 RVA: 0x0005D5F4 File Offset: 0x0005B7F4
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

	// Token: 0x17000532 RID: 1330
	// (get) Token: 0x06003C15 RID: 15381 RVA: 0x0005D63C File Offset: 0x0005B83C
	public ICollection<int> Values
	{
		get
		{
			ICollection<int> collection = new List<int>();
			foreach (KeyValuePair<string, int> keyValuePair in this)
			{
				collection.Add(keyValuePair.Value);
			}
			return collection;
		}
	}

	// Token: 0x06003C16 RID: 15382 RVA: 0x0005D694 File Offset: 0x0005B894
	public void Add(KeyValuePair<string, int> item)
	{
		if (this.ContainsKey(item.Key))
		{
			throw new ArgumentOutOfRangeException("Key", "An item with the same key '" + item.Key + "' has already been added to the dictionary.");
		}
		this.Add(item.Key, item.Value);
	}

	// Token: 0x06003C17 RID: 15383 RVA: 0x0005D6E5 File Offset: 0x0005B8E5
	public bool Remove(KeyValuePair<string, int> item)
	{
		return this.Contains(item) && this.Remove(item.Key);
	}

	// Token: 0x06003C18 RID: 15384 RVA: 0x0005D6FF File Offset: 0x0005B8FF
	public bool Contains(KeyValuePair<string, int> item)
	{
		return this[item.Key] == item.Value;
	}

	// Token: 0x06003C19 RID: 15385 RVA: 0x0005D71A File Offset: 0x0005B91A
	public void CopyTo(KeyValuePair<string, int>[] array)
	{
		this.CopyTo(array, 0);
	}

	// Token: 0x06003C1A RID: 15386 RVA: 0x0005D724 File Offset: 0x0005B924
	public void CopyTo(KeyValuePair<string, int>[] array, int arrayIndex)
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
			array.SetValue(new KeyValuePair<string, int>(key, this[key]), arrayIndex + i);
		}
	}

	// Token: 0x06003C1B RID: 15387 RVA: 0x0005D7C4 File Offset: 0x0005B9C4
	IEnumerator<KeyValuePair<string, int>> IEnumerable<KeyValuePair<string, int>>.GetEnumerator()
	{
		return new StringIntMap.StringIntMapEnumerator(this);
	}

	// Token: 0x06003C1C RID: 15388 RVA: 0x0005D7CC File Offset: 0x0005B9CC
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new StringIntMap.StringIntMapEnumerator(this);
	}

	// Token: 0x06003C1D RID: 15389 RVA: 0x0005D7D4 File Offset: 0x0005B9D4
	public StringIntMap.StringIntMapEnumerator GetEnumerator()
	{
		return new StringIntMap.StringIntMapEnumerator(this);
	}

	// Token: 0x06003C1E RID: 15390 RVA: 0x0005D7DC File Offset: 0x0005B9DC
	public StringIntMap() : this(MothershipApiPINVOKE.new_StringIntMap__SWIG_0(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C1F RID: 15391 RVA: 0x0005D7F7 File Offset: 0x0005B9F7
	public StringIntMap(StringIntMap other) : this(MothershipApiPINVOKE.new_StringIntMap__SWIG_1(StringIntMap.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C20 RID: 15392 RVA: 0x0005D818 File Offset: 0x0005BA18
	private uint size()
	{
		uint result = MothershipApiPINVOKE.StringIntMap_size(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C21 RID: 15393 RVA: 0x0005D832 File Offset: 0x0005BA32
	public bool empty()
	{
		bool result = MothershipApiPINVOKE.StringIntMap_empty(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C22 RID: 15394 RVA: 0x0005D84C File Offset: 0x0005BA4C
	public void Clear()
	{
		MothershipApiPINVOKE.StringIntMap_Clear(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C23 RID: 15395 RVA: 0x0005D866 File Offset: 0x0005BA66
	private int getitem(string key)
	{
		int result = MothershipApiPINVOKE.StringIntMap_getitem(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C24 RID: 15396 RVA: 0x0005D881 File Offset: 0x0005BA81
	private void setitem(string key, int x)
	{
		MothershipApiPINVOKE.StringIntMap_setitem(this.swigCPtr, key, x);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C25 RID: 15397 RVA: 0x0005D89D File Offset: 0x0005BA9D
	public bool ContainsKey(string key)
	{
		bool result = MothershipApiPINVOKE.StringIntMap_ContainsKey(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C26 RID: 15398 RVA: 0x0005D8B8 File Offset: 0x0005BAB8
	public void Add(string key, int val)
	{
		MothershipApiPINVOKE.StringIntMap_Add(this.swigCPtr, key, val);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003C27 RID: 15399 RVA: 0x0005D8D4 File Offset: 0x0005BAD4
	public bool Remove(string key)
	{
		bool result = MothershipApiPINVOKE.StringIntMap_Remove(this.swigCPtr, key);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C28 RID: 15400 RVA: 0x0005D8EF File Offset: 0x0005BAEF
	private IntPtr create_iterator_begin()
	{
		IntPtr result = MothershipApiPINVOKE.StringIntMap_create_iterator_begin(this.swigCPtr);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C29 RID: 15401 RVA: 0x0005D909 File Offset: 0x0005BB09
	private string get_next_key(IntPtr swigiterator)
	{
		string result = MothershipApiPINVOKE.StringIntMap_get_next_key(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003C2A RID: 15402 RVA: 0x0005D924 File Offset: 0x0005BB24
	private void destroy_iterator(IntPtr swigiterator)
	{
		MothershipApiPINVOKE.StringIntMap_destroy_iterator(this.swigCPtr, swigiterator);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400053A RID: 1338
	private HandleRef swigCPtr;

	// Token: 0x0400053B RID: 1339
	protected bool swigCMemOwn;

	// Token: 0x020003C9 RID: 969
	public sealed class StringIntMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, int>>, IDisposable
	{
		// Token: 0x06004888 RID: 18568 RVA: 0x000790E2 File Offset: 0x000772E2
		public StringIntMapEnumerator(StringIntMap collection)
		{
			this.collectionRef = collection;
			this.keyCollection = new List<string>(collection.Keys);
			this.currentIndex = -1;
			this.currentObject = null;
			this.currentSize = this.collectionRef.Count;
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06004889 RID: 18569 RVA: 0x00079124 File Offset: 0x00077324
		public KeyValuePair<string, int> Current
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
				return (KeyValuePair<string, int>)this.currentObject;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x0600488A RID: 18570 RVA: 0x0007917E File Offset: 0x0007737E
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x0007918C File Offset: 0x0007738C
		public bool MoveNext()
		{
			int count = this.collectionRef.Count;
			bool flag = this.currentIndex + 1 < count && count == this.currentSize;
			if (flag)
			{
				this.currentIndex++;
				string key = this.keyCollection[this.currentIndex];
				this.currentObject = new KeyValuePair<string, int>(key, this.collectionRef[key]);
				return flag;
			}
			this.currentObject = null;
			return flag;
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x00079204 File Offset: 0x00077404
		public void Reset()
		{
			this.currentIndex = -1;
			this.currentObject = null;
			if (this.collectionRef.Count != this.currentSize)
			{
				throw new InvalidOperationException("Collection modified.");
			}
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x00079232 File Offset: 0x00077432
		public void Dispose()
		{
			this.currentIndex = -1;
			this.currentObject = null;
		}

		// Token: 0x04000744 RID: 1860
		private StringIntMap collectionRef;

		// Token: 0x04000745 RID: 1861
		private IList<string> keyCollection;

		// Token: 0x04000746 RID: 1862
		private int currentIndex;

		// Token: 0x04000747 RID: 1863
		private object currentObject;

		// Token: 0x04000748 RID: 1864
		private int currentSize;
	}
}
