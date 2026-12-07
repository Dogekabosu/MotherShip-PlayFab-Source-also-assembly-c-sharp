using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000116 RID: 278
	[Serializable]
	public class TitleMultiplayerServersQuotas : PlayFabBaseModel
	{
		// Token: 0x040006A6 RID: 1702
		public List<CoreCapacity> CoreCapacities;
	}
}
