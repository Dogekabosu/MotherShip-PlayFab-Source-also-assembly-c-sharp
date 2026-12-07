using System;

// Token: 0x020002D2 RID: 722
public class MothershipAuthRefreshRequiredCallback : AuthRefreshRequiredDelegateWrapper
{
	// Token: 0x0600443D RID: 17469 RVA: 0x00073143 File Offset: 0x00071343
	public MothershipAuthRefreshRequiredCallback(Action<string> authRefreshFunction)
	{
		this.swigCMemOwn = false;
		this._authRefreshFunction = authRefreshFunction;
	}

	// Token: 0x0600443E RID: 17470 RVA: 0x00073159 File Offset: 0x00071359
	public override void AuthRefreshRequired(string arg0)
	{
		if (this._authRefreshFunction != null)
		{
			this._authRefreshFunction(arg0);
		}
	}

	// Token: 0x04000630 RID: 1584
	private Action<string> _authRefreshFunction;
}
