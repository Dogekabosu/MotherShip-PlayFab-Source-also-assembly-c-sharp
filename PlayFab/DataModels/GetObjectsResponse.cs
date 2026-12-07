using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000187 RID: 391
	[Serializable]
	public class GetObjectsResponse : PlayFabResultCommon
	{
		// Token: 0x040007EC RID: 2028
		public EntityKey Entity;

		// Token: 0x040007ED RID: 2029
		public Dictionary<string, ObjectResult> Objects;

		// Token: 0x040007EE RID: 2030
		public int ProfileVersion;
	}
}
