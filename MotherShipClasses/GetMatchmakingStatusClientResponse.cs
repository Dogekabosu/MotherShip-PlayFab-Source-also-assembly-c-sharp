using System;
using System.Runtime.InteropServices;

// Token: 0x020000CA RID: 202
public class GetMatchmakingStatusClientResponse : MothershipResponse
{
	// Token: 0x06000959 RID: 2393 RVA: 0x0001E0A8 File Offset: 0x0001C2A8
	internal GetMatchmakingStatusClientResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetMatchmakingStatusClientResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x0001E0C4 File Offset: 0x0001C2C4
	internal static HandleRef getCPtr(GetMatchmakingStatusClientResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0001E0DB File Offset: 0x0001C2DB
	internal static HandleRef swigRelease(GetMatchmakingStatusClientResponse obj)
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

	// Token: 0x0600095C RID: 2396 RVA: 0x0001E114 File Offset: 0x0001C314
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetMatchmakingStatusClientResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x0001E194 File Offset: 0x0001C394
	public override bool ParseFromResponseString(string response)
	{
		bool matchmakingStatusClientResponse_ParseFromResponseString = MothershipApiPINVOKE.GetMatchmakingStatusClientResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return matchmakingStatusClientResponse_ParseFromResponseString;
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
	public static GetMatchmakingStatusClientResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr matchmakingStatusClientResponse_FromMothershipResponse = MothershipApiPINVOKE.GetMatchmakingStatusClientResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetMatchmakingStatusClientResponse result = (matchmakingStatusClientResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetMatchmakingStatusClientResponse(matchmakingStatusClientResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06000960 RID: 2400 RVA: 0x0001E210 File Offset: 0x0001C410
	// (set) Token: 0x0600095F RID: 2399 RVA: 0x0001E1ED File Offset: 0x0001C3ED
	public MatchmakingTicket ticket
	{
		get
		{
			IntPtr matchmakingStatusClientResponse_ticket_get = MothershipApiPINVOKE.GetMatchmakingStatusClientResponse_ticket_get(this.swigCPtr);
			MatchmakingTicket result = (matchmakingStatusClientResponse_ticket_get == IntPtr.Zero) ? null : new MatchmakingTicket(matchmakingStatusClientResponse_ticket_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetMatchmakingStatusClientResponse_ticket_set(this.swigCPtr, MatchmakingTicket.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x0001E24D File Offset: 0x0001C44D
	public GetMatchmakingStatusClientResponse() : this(MothershipApiPINVOKE.new_GetMatchmakingStatusClientResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001E3 RID: 483
	private HandleRef swigCPtr;
}
