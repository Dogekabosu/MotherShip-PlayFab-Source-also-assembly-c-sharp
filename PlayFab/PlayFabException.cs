using System;

namespace PlayFab
{
	// Token: 0x02000039 RID: 57
	public class PlayFabException : Exception
	{
		// Token: 0x060003DC RID: 988 RVA: 0x00018ACC File Offset: 0x00016CCC
		public PlayFabException(PlayFabExceptionCode code, string message) : base(message)
		{
			this.Code = code;
		}

		// Token: 0x040003CE RID: 974
		public readonly PlayFabExceptionCode Code;
	}
}
