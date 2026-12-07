using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002AC RID: 684
	[Serializable]
	public class LogStatement : PlayFabBaseModel
	{
		// Token: 0x04000E2B RID: 3627
		public object Data;

		// Token: 0x04000E2C RID: 3628
		public string Level;

		// Token: 0x04000E2D RID: 3629
		public string Message;
	}
}
