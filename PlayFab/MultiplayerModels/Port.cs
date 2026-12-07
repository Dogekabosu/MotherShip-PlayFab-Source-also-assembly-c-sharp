using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000FD RID: 253
	[Serializable]
	public class Port : PlayFabBaseModel
	{
		// Token: 0x0400064D RID: 1613
		public string Name;

		// Token: 0x0400064E RID: 1614
		public int Num;

		// Token: 0x0400064F RID: 1615
		public ProtocolType Protocol;
	}
}
