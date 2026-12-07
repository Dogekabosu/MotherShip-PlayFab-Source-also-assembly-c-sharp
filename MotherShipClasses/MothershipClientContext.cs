using System;

// Token: 0x020002D5 RID: 725
public static class MothershipClientContext
{
	// Token: 0x06004443 RID: 17475 RVA: 0x00073251 File Offset: 0x00071451
	public static bool IsClientLoggedIn()
	{
		return !string.IsNullOrEmpty(MothershipClientContext.MothershipId) && !string.IsNullOrEmpty(MothershipClientContext.Token);
	}

	// Token: 0x06004444 RID: 17476 RVA: 0x0007326E File Offset: 0x0007146E
	public static void ForgetAllCredentials()
	{
		MothershipClientContext.MothershipId = (MothershipClientContext.Token = "");
	}

	// Token: 0x04000631 RID: 1585
	public static string MothershipId;

	// Token: 0x04000632 RID: 1586
	public static string Token;
}
