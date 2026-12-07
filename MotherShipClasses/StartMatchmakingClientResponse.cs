using System;
using System.Runtime.InteropServices;

// Token: 0x02000242 RID: 578
public class StartMatchmakingClientResponse : MothershipResponse
{
	// Token: 0x06003B97 RID: 15255 RVA: 0x0005BE44 File Offset: 0x0005A044
	internal StartMatchmakingClientResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchmakingClientResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B98 RID: 15256 RVA: 0x0005BE60 File Offset: 0x0005A060
	internal static HandleRef getCPtr(StartMatchmakingClientResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B99 RID: 15257 RVA: 0x0005BE77 File Offset: 0x0005A077
	internal static HandleRef swigRelease(StartMatchmakingClientResponse obj)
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

	// Token: 0x06003B9A RID: 15258 RVA: 0x0005BEB0 File Offset: 0x0005A0B0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchmakingClientResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003B9B RID: 15259 RVA: 0x0005BF30 File Offset: 0x0005A130
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.StartMatchmakingClientResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B9C RID: 15260 RVA: 0x0005BF4C File Offset: 0x0005A14C
	public static StartMatchmakingClientResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.StartMatchmakingClientResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		StartMatchmakingClientResponse result = (intPtr == IntPtr.Zero) ? null : new StartMatchmakingClientResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000526 RID: 1318
	// (get) Token: 0x06003B9E RID: 15262 RVA: 0x0005BFAC File Offset: 0x0005A1AC
	// (set) Token: 0x06003B9D RID: 15261 RVA: 0x0005BF89 File Offset: 0x0005A189
	public MatchmakingTicket ticket
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.StartMatchmakingClientResponse_ticket_get(this.swigCPtr);
			MatchmakingTicket result = (intPtr == IntPtr.Zero) ? null : new MatchmakingTicket(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StartMatchmakingClientResponse_ticket_set(this.swigCPtr, MatchmakingTicket.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B9F RID: 15263 RVA: 0x0005BFE9 File Offset: 0x0005A1E9
	public StartMatchmakingClientResponse() : this(MothershipApiPINVOKE.new_StartMatchmakingClientResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000525 RID: 1317
	private HandleRef swigCPtr;
}
