using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace PlayFab.Json
{
	// Token: 0x02000055 RID: 85
	[GeneratedCode("simple-json", "1.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class JsonObject : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x0001971E File Offset: 0x0001791E
		public JsonObject()
		{
			this._members = new Dictionary<string, object>(16);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00019733 File Offset: 0x00017933
		public JsonObject(IEqualityComparer<string> comparer)
		{
			this._members = new Dictionary<string, object>(comparer);
		}

		// Token: 0x17000063 RID: 99
		public object this[int index]
		{
			get
			{
				return JsonObject.GetAtIndex(this._members, index);
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00019758 File Offset: 0x00017958
		internal static object GetAtIndex(IDictionary<string, object> obj, int index)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (index >= obj.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int num = 0;
			foreach (KeyValuePair<string, object> keyValuePair in obj)
			{
				if (num++ == index)
				{
					return keyValuePair.Value;
				}
			}
			return null;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x000197D4 File Offset: 0x000179D4
		public void Add(string key, object value)
		{
			this._members.Add(key, value);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000197E3 File Offset: 0x000179E3
		public bool ContainsKey(string key)
		{
			return this._members.ContainsKey(key);
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000197F1 File Offset: 0x000179F1
		public ICollection<string> Keys
		{
			get
			{
				return this._members.Keys;
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000197FE File Offset: 0x000179FE
		public bool Remove(string key)
		{
			return this._members.Remove(key);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001980C File Offset: 0x00017A0C
		public bool TryGetValue(string key, out object value)
		{
			return this._members.TryGetValue(key, out value);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0001981B File Offset: 0x00017A1B
		public ICollection<object> Values
		{
			get
			{
				return this._members.Values;
			}
		}

		// Token: 0x17000066 RID: 102
		public object this[string key]
		{
			get
			{
				return this._members[key];
			}
			set
			{
				this._members[key] = value;
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00019845 File Offset: 0x00017A45
		public void Add(KeyValuePair<string, object> item)
		{
			this._members.Add(item.Key, item.Value);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00019860 File Offset: 0x00017A60
		public void Clear()
		{
			this._members.Clear();
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00019870 File Offset: 0x00017A70
		public bool Contains(KeyValuePair<string, object> item)
		{
			object obj;
			return this._members.TryGetValue(item.Key, out obj) && obj == item.Value;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000198A0 File Offset: 0x00017AA0
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = this.Count;
			foreach (KeyValuePair<string, object> keyValuePair in this._members)
			{
				array[arrayIndex++] = keyValuePair;
				if (--num <= 0)
				{
					break;
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00019918 File Offset: 0x00017B18
		public int Count
		{
			get
			{
				return this._members.Count;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00019925 File Offset: 0x00017B25
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00019928 File Offset: 0x00017B28
		public bool Remove(KeyValuePair<string, object> item)
		{
			return this._members.Remove(item.Key);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001993C File Offset: 0x00017B3C
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001994E File Offset: 0x00017B4E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00019960 File Offset: 0x00017B60
		public override string ToString()
		{
			return PlayFabSimpleJson.SerializeObject(this._members, null);
		}

		// Token: 0x0400042C RID: 1068
		private const int DICTIONARY_DEFAULT_SIZE = 16;

		// Token: 0x0400042D RID: 1069
		private readonly Dictionary<string, object> _members;
	}
}
