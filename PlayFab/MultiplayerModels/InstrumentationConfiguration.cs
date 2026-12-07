using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class InstrumentationConfiguration : PlayFabBaseModel
	{
		// Token: 0x040005D5 RID: 1493
		public List<string> ProcessesToMonitor;
	}
}
