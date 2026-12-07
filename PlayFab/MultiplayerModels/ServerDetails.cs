using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000108 RID: 264
	[Serializable]
	public class ServerDetails : PlayFabBaseModel
	{
		// Token: 0x04000672 RID: 1650
		public string IPV4Address;

		// Token: 0x04000673 RID: 1651
		public List<Port> Ports;

		// Token: 0x04000674 RID: 1652
		public string Region;
	}
}
