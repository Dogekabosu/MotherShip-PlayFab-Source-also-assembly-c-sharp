using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200020C RID: 524
	[Serializable]
	public class GenericPlayFabIdPair : PlayFabBaseModel
	{
		// Token: 0x04000C6D RID: 3181
		public GenericServiceId GenericId;

		// Token: 0x04000C6E RID: 3182
		public string PlayFabId;
	}
}
