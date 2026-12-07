using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F0 RID: 240
	[Serializable]
	public class ListVirtualMachineSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x0400061A RID: 1562
		public int PageSize;

		// Token: 0x0400061B RID: 1563
		public string SkipToken;

		// Token: 0x0400061C RID: 1564
		public List<VirtualMachineSummary> VirtualMachines;
	}
}
