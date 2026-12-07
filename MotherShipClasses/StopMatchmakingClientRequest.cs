using System;
using System.Runtime.InteropServices;

// Token: 0x02000245 RID: 581
public class StopMatchmakingClientRequest : MothershipRequest
{
	// Token: 0x06003BB0 RID: 15280 RVA: 0x0005C3CF File Offset: 0x0005A5CF
	internal StopMatchmakingClientRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StopMatchmakingClientRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BB1 RID: 15281 RVA: 0x0005C3EB File Offset: 0x0005A5EB
	internal static HandleRef getCPtr(StopMatchmakingClientRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BB2 RID: 15282 RVA: 0x0005C402 File Offset: 0x0005A602
	internal static HandleRef swigRelease(StopMatchmakingClientRequest obj)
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

	// Token: 0x06003BB3 RID: 15283 RVA: 0x0005C43C File Offset: 0x0005A63C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StopMatchmakingClientRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000527 RID: 1319
	// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x0005C4D7 File Offset: 0x0005A6D7
	// (set) Token: 0x06003BB4 RID: 15284 RVA: 0x0005C4BC File Offset: 0x0005A6BC
	public string ticket_id
	{
		get
		{
			string result = MothershipApiPINVOKE.StopMatchmakingClientRequest_ticket_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.StopMatchmakingClientRequest_ticket_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003BB6 RID: 15286 RVA: 0x0005C4F1 File Offset: 0x0005A6F1
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.StopMatchmakingClientRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003BB7 RID: 15287 RVA: 0x0005C511 File Offset: 0x0005A711
	public StopMatchmakingClientRequest() : this(MothershipApiPINVOKE.new_StopMatchmakingClientRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400052B RID: 1323
	private HandleRef swigCPtr;
}
