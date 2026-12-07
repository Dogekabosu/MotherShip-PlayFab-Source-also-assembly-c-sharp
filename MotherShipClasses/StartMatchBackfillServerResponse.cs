using System;
using System.Runtime.InteropServices;

// Token: 0x02000240 RID: 576
public class StartMatchBackfillServerResponse : MothershipResponse
{
	// Token: 0x06003B84 RID: 15236 RVA: 0x0005BAC8 File Offset: 0x00059CC8
	internal StartMatchBackfillServerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchBackfillServerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B85 RID: 15237 RVA: 0x0005BAE4 File Offset: 0x00059CE4
	internal static HandleRef getCPtr(StartMatchBackfillServerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B86 RID: 15238 RVA: 0x0005BAFB File Offset: 0x00059CFB
	internal static HandleRef swigRelease(StartMatchBackfillServerResponse obj)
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

	// Token: 0x06003B87 RID: 15239 RVA: 0x0005BB34 File Offset: 0x00059D34
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchBackfillServerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003B88 RID: 15240 RVA: 0x0005BBB4 File Offset: 0x00059DB4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.StartMatchBackfillServerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003B89 RID: 15241 RVA: 0x0005BBD0 File Offset: 0x00059DD0
	public static StartMatchBackfillServerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.StartMatchBackfillServerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		StartMatchBackfillServerResponse result = (intPtr == IntPtr.Zero) ? null : new StartMatchBackfillServerResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000523 RID: 1315
	// (get) Token: 0x06003B8B RID: 15243 RVA: 0x0005BC30 File Offset: 0x00059E30
	// (set) Token: 0x06003B8A RID: 15242 RVA: 0x0005BC0D File Offset: 0x00059E0D
	public MatchmakingTicket Ticket
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.StartMatchBackfillServerResponse_Ticket_get(this.swigCPtr);
			MatchmakingTicket result = (intPtr == IntPtr.Zero) ? null : new MatchmakingTicket(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StartMatchBackfillServerResponse_Ticket_set(this.swigCPtr, MatchmakingTicket.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003B8C RID: 15244 RVA: 0x0005BC6D File Offset: 0x00059E6D
	public StartMatchBackfillServerResponse() : this(MothershipApiPINVOKE.new_StartMatchBackfillServerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000523 RID: 1315
	private HandleRef swigCPtr;
}
