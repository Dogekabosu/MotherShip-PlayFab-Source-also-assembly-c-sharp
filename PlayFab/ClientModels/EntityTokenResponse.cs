using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000201 RID: 513
	[Serializable]
	public class EntityTokenResponse : PlayFabBaseModel
	{
		// Token: 0x04000C33 RID: 3123
		public EntityKey Entity;

		// Token: 0x04000C34 RID: 3124
		public string EntityToken;

		// Token: 0x04000C35 RID: 3125
		public DateTime? TokenExpiration;
	}
}
