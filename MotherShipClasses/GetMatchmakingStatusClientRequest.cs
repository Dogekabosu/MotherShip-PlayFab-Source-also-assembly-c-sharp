using System;
using System.Runtime.InteropServices;

// Token: 0x020000C9 RID: 201
public class GetMatchmakingStatusClientRequest : MothershipRequest
{
	// Token: 0x06000951 RID: 2385 RVA: 0x0001DF4C File Offset: 0x0001C14C
	internal GetMatchmakingStatusClientRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetMatchmakingStatusClientRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x0001DF68 File Offset: 0x0001C168
	internal static HandleRef getCPtr(GetMatchmakingStatusClientRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x0001DF7F File Offset: 0x0001C17F
	internal static HandleRef swigRelease(GetMatchmakingStatusClientRequest obj)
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

	// Token: 0x06000954 RID: 2388 RVA: 0x0001DFB8 File Offset: 0x0001C1B8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetMatchmakingStatusClientRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000956 RID: 2390 RVA: 0x0001E053 File Offset: 0x0001C253
	// (set) Token: 0x06000955 RID: 2389 RVA: 0x0001E038 File Offset: 0x0001C238
	public string ticket_id
	{
		get
		{
			string matchmakingStatusClientRequest_ticket_id_get = MothershipApiPINVOKE.GetMatchmakingStatusClientRequest_ticket_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return matchmakingStatusClientRequest_ticket_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetMatchmakingStatusClientRequest_ticket_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x0001E06D File Offset: 0x0001C26D
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetMatchmakingStatusClientRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x0001E08D File Offset: 0x0001C28D
	public GetMatchmakingStatusClientRequest() : this(MothershipApiPINVOKE.new_GetMatchmakingStatusClientRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001E2 RID: 482
	private HandleRef swigCPtr;
}
