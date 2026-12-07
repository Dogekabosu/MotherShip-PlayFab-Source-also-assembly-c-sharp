using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;

namespace PlayFab.Json
{
	// Token: 0x02000054 RID: 84
	[GeneratedCode("simple-json", "1.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class JsonArray : List<object>
	{
		// Token: 0x06000458 RID: 1112 RVA: 0x000196FB File Offset: 0x000178FB
		public JsonArray()
		{
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00019703 File Offset: 0x00017903
		public JsonArray(int capacity) : base(capacity)
		{
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001970C File Offset: 0x0001790C
		public override string ToString()
		{
			return PlayFabSimpleJson.SerializeObject(this, null) ?? string.Empty;
		}
	}
}
