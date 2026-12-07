using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000186 RID: 390
	[Serializable]
	public class GetObjectsRequest : PlayFabRequestCommon
	{
		// Token: 0x040007EA RID: 2026
		public EntityKey Entity;

		// Token: 0x040007EB RID: 2027
		public bool? EscapeObject;
	}
}
