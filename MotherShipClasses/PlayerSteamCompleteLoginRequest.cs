using System;
using System.Runtime.InteropServices;

// Token: 0x020001EA RID: 490
public class PlayerSteamCompleteLoginRequest : LoginRequest
{
	// Token: 0x060036D4 RID: 14036 RVA: 0x0004E7BC File Offset: 0x0004C9BC
	internal PlayerSteamCompleteLoginRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PlayerSteamCompleteLoginRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036D5 RID: 14037 RVA: 0x0004E7D8 File Offset: 0x0004C9D8
	internal static HandleRef getCPtr(PlayerSteamCompleteLoginRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036D6 RID: 14038 RVA: 0x0004E7EF File Offset: 0x0004C9EF
	internal static HandleRef swigRelease(PlayerSteamCompleteLoginRequest obj)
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

	// Token: 0x060036D7 RID: 14039 RVA: 0x0004E828 File Offset: 0x0004CA28
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerSteamCompleteLoginRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700045F RID: 1119
	// (get) Token: 0x060036D9 RID: 14041 RVA: 0x0004E8C3 File Offset: 0x0004CAC3
	// (set) Token: 0x060036D8 RID: 14040 RVA: 0x0004E8A8 File Offset: 0x0004CAA8
	public string Nonce
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerSteamCompleteLoginRequest_Nonce_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerSteamCompleteLoginRequest_Nonce_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000460 RID: 1120
	// (get) Token: 0x060036DB RID: 14043 RVA: 0x0004E8F8 File Offset: 0x0004CAF8
	// (set) Token: 0x060036DA RID: 14042 RVA: 0x0004E8DD File Offset: 0x0004CADD
	public string Ticket
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerSteamCompleteLoginRequest_Ticket_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerSteamCompleteLoginRequest_Ticket_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060036DC RID: 14044 RVA: 0x0004E912 File Offset: 0x0004CB12
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.PlayerSteamCompleteLoginRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036DD RID: 14045 RVA: 0x0004E932 File Offset: 0x0004CB32
	public PlayerSteamCompleteLoginRequest() : this(MothershipApiPINVOKE.new_PlayerSteamCompleteLoginRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000471 RID: 1137
	private HandleRef swigCPtr;
}
