using System;
using System.Runtime.InteropServices;

// Token: 0x02000181 RID: 385
public class MatchmakingTicketPlayer : IDisposable
{
	// Token: 0x06001271 RID: 4721 RVA: 0x00038EFA File Offset: 0x000370FA
	internal MatchmakingTicketPlayer(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x00038F16 File Offset: 0x00037116
	internal static HandleRef getCPtr(MatchmakingTicketPlayer obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x00038F2D File Offset: 0x0003712D
	internal static HandleRef swigRelease(MatchmakingTicketPlayer obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x00038F64 File Offset: 0x00037164
	~MatchmakingTicketPlayer()
	{
		this.Dispose(false);
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x00038F94 File Offset: 0x00037194
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x00038FA4 File Offset: 0x000371A4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MatchmakingTicketPlayer(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x06001278 RID: 4728 RVA: 0x0003903C File Offset: 0x0003723C
	// (set) Token: 0x06001277 RID: 4727 RVA: 0x0003901C File Offset: 0x0003721C
	public StringIntMap latency_in_ms
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MatchmakingTicketPlayer_latency_in_ms_get(this.swigCPtr);
			StringIntMap result = (intPtr == IntPtr.Zero) ? null : new StringIntMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicketPlayer_latency_in_ms_set(this.swigCPtr, StringIntMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x0600127A RID: 4730 RVA: 0x00039094 File Offset: 0x00037294
	// (set) Token: 0x06001279 RID: 4729 RVA: 0x00039079 File Offset: 0x00037279
	public string team
	{
		get
		{
			string result = MothershipApiPINVOKE.MatchmakingTicketPlayer_team_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MatchmakingTicketPlayer_team_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x000390AE File Offset: 0x000372AE
	public MatchmakingTicketPlayer() : this(MothershipApiPINVOKE.new_MatchmakingTicketPlayer(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000374 RID: 884
	private HandleRef swigCPtr;

	// Token: 0x04000375 RID: 885
	protected bool swigCMemOwn;

	// Token: 0x04000376 RID: 886
	public static readonly string latency_in_ms_name = MothershipApiPINVOKE.MatchmakingTicketPlayer_latency_in_ms_name_get();

	// Token: 0x04000377 RID: 887
	public static readonly string team_name = MothershipApiPINVOKE.MatchmakingTicketPlayer_team_name_get();
}
