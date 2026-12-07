using System;
using System.Runtime.InteropServices;

// Token: 0x020001E6 RID: 486
public class PlayerQuestCompleteLoginV2Request : LoginRequest
{
	// Token: 0x060036B0 RID: 14000 RVA: 0x0004E0B8 File Offset: 0x0004C2B8
	internal PlayerQuestCompleteLoginV2Request(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036B1 RID: 14001 RVA: 0x0004E0D4 File Offset: 0x0004C2D4
	internal static HandleRef getCPtr(PlayerQuestCompleteLoginV2Request obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036B2 RID: 14002 RVA: 0x0004E0EB File Offset: 0x0004C2EB
	internal static HandleRef swigRelease(PlayerQuestCompleteLoginV2Request obj)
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

	// Token: 0x060036B3 RID: 14003 RVA: 0x0004E124 File Offset: 0x0004C324
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerQuestCompleteLoginV2Request(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700045B RID: 1115
	// (get) Token: 0x060036B5 RID: 14005 RVA: 0x0004E1BF File Offset: 0x0004C3BF
	// (set) Token: 0x060036B4 RID: 14004 RVA: 0x0004E1A4 File Offset: 0x0004C3A4
	public string MetaNonce
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_MetaNonce_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_MetaNonce_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700045C RID: 1116
	// (get) Token: 0x060036B7 RID: 14007 RVA: 0x0004E1F4 File Offset: 0x0004C3F4
	// (set) Token: 0x060036B6 RID: 14006 RVA: 0x0004E1D9 File Offset: 0x0004C3D9
	public string UserId
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_UserId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_UserId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700045D RID: 1117
	// (get) Token: 0x060036B9 RID: 14009 RVA: 0x0004E229 File Offset: 0x0004C429
	// (set) Token: 0x060036B8 RID: 14008 RVA: 0x0004E20E File Offset: 0x0004C40E
	public string AttestationToken
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_AttestationToken_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_AttestationToken_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060036BA RID: 14010 RVA: 0x0004E243 File Offset: 0x0004C443
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.PlayerQuestCompleteLoginV2Request_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036BB RID: 14011 RVA: 0x0004E263 File Offset: 0x0004C463
	public PlayerQuestCompleteLoginV2Request() : this(MothershipApiPINVOKE.new_PlayerQuestCompleteLoginV2Request(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400046A RID: 1130
	private HandleRef swigCPtr;
}
