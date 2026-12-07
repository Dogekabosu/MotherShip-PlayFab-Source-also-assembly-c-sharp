using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031C RID: 796
	[Serializable]
	public class UnlockContainerItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F83 RID: 3971
		public string CatalogVersion;

		// Token: 0x04000F84 RID: 3972
		public string CharacterId;

		// Token: 0x04000F85 RID: 3973
		public string ContainerItemId;
	}
}
