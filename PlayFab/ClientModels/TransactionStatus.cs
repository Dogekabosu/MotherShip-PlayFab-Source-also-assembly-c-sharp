using System;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F9 RID: 761
	public enum TransactionStatus
	{
		// Token: 0x04000F5E RID: 3934
		CreateCart,
		// Token: 0x04000F5F RID: 3935
		Init,
		// Token: 0x04000F60 RID: 3936
		Approved,
		// Token: 0x04000F61 RID: 3937
		Succeeded,
		// Token: 0x04000F62 RID: 3938
		FailedByProvider,
		// Token: 0x04000F63 RID: 3939
		DisputePending,
		// Token: 0x04000F64 RID: 3940
		RefundPending,
		// Token: 0x04000F65 RID: 3941
		Refunded,
		// Token: 0x04000F66 RID: 3942
		RefundFailed,
		// Token: 0x04000F67 RID: 3943
		ChargedBack,
		// Token: 0x04000F68 RID: 3944
		FailedByUber,
		// Token: 0x04000F69 RID: 3945
		FailedByPlayFab,
		// Token: 0x04000F6A RID: 3946
		Revoked,
		// Token: 0x04000F6B RID: 3947
		TradePending,
		// Token: 0x04000F6C RID: 3948
		Traded,
		// Token: 0x04000F6D RID: 3949
		Upgraded,
		// Token: 0x04000F6E RID: 3950
		StackPending,
		// Token: 0x04000F6F RID: 3951
		Stacked,
		// Token: 0x04000F70 RID: 3952
		Other,
		// Token: 0x04000F71 RID: 3953
		Failed
	}
}
