using System;
using System.Runtime.InteropServices;

// Token: 0x020000D2 RID: 210
public class GetPlayerAccountLinksRequest : MothershipRequest
{
	// Token: 0x0600099A RID: 2458 RVA: 0x0001EF68 File Offset: 0x0001D168
	internal GetPlayerAccountLinksRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetPlayerAccountLinksRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x0001EF84 File Offset: 0x0001D184
	internal static HandleRef getCPtr(GetPlayerAccountLinksRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x0001EF9B File Offset: 0x0001D19B
	internal static HandleRef swigRelease(GetPlayerAccountLinksRequest obj)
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

	// Token: 0x0600099D RID: 2461 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetPlayerAccountLinksRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x0001F054 File Offset: 0x0001D254
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.GetPlayerAccountLinksRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0001F08F File Offset: 0x0001D28F
	// (set) Token: 0x0600099F RID: 2463 RVA: 0x0001F074 File Offset: 0x0001D274
	public string titleId
	{
		get
		{
			string playerAccountLinksRequest_titleId_get = MothershipApiPINVOKE.GetPlayerAccountLinksRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return playerAccountLinksRequest_titleId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerAccountLinksRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0001F0C4 File Offset: 0x0001D2C4
	// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0001F0A9 File Offset: 0x0001D2A9
	public string envId
	{
		get
		{
			string playerAccountLinksRequest_envId_get = MothershipApiPINVOKE.GetPlayerAccountLinksRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return playerAccountLinksRequest_envId_get;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerAccountLinksRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0001F0F9 File Offset: 0x0001D2F9
	// (set) Token: 0x060009A3 RID: 2467 RVA: 0x0001F0DE File Offset: 0x0001D2DE
	public string player_id
	{
		get
		{
			string playerAccountLinksRequest_player_id_get = MothershipApiPINVOKE.GetPlayerAccountLinksRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return playerAccountLinksRequest_player_id_get;
		}
		set
		{
			MothershipApiPINVOKE.GetPlayerAccountLinksRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x0001F113 File Offset: 0x0001D313
	public GetPlayerAccountLinksRequest() : this(MothershipApiPINVOKE.new_GetPlayerAccountLinksRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001F4 RID: 500
	private HandleRef swigCPtr;
}
