using System;

// Token: 0x020002E7 RID: 743
public class MothershipLogCallback : MothershipLogDelegateWrapper
{
	// Token: 0x0600449F RID: 17567 RVA: 0x00074C5F File Offset: 0x00072E5F
	public MothershipLogCallback(Action<MothershipLogLevel, string> logFunction)
	{
		this.swigCMemOwn = false;
		this._logFunction = logFunction;
	}

	// Token: 0x060044A0 RID: 17568 RVA: 0x00074C75 File Offset: 0x00072E75
	public override void OnLogCallback(MothershipLogLevel level, string message)
	{
		Action<MothershipLogLevel, string> logFunction = this._logFunction;
		if (logFunction == null)
		{
			return;
		}
		logFunction(level, message);
	}

	// Token: 0x04000662 RID: 1634
	private readonly Action<MothershipLogLevel, string> _logFunction;
}
