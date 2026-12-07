using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D1 RID: 721
	[Serializable]
	public class RemoveGenericIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04000ED6 RID: 3798
		public GenericServiceId GenericId;
	}
}
