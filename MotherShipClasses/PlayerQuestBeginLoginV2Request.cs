using System;
using System.Runtime.InteropServices;

// Token: 0x020001E4 RID: 484
public class PlayerQuestBeginLoginV2Request : LoginRequest
{
	// Token: 0x0600369F RID: 13983 RVA: 0x0004DDC7 File Offset: 0x0004BFC7
	internal PlayerQuestBeginLoginV2Request(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PlayerQuestBeginLoginV2Request_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036A0 RID: 13984 RVA: 0x0004DDE3 File Offset: 0x0004BFE3
	internal static HandleRef getCPtr(PlayerQuestBeginLoginV2Request obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036A1 RID: 13985 RVA: 0x0004DDFA File Offset: 0x0004BFFA
	internal static HandleRef swigRelease(PlayerQuestBeginLoginV2Request obj)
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

	// Token: 0x060036A2 RID: 13986 RVA: 0x0004DE34 File Offset: 0x0004C034
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerQuestBeginLoginV2Request(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000459 RID: 1113
	// (get) Token: 0x060036A4 RID: 13988 RVA: 0x0004DECF File Offset: 0x0004C0CF
	// (set) Token: 0x060036A3 RID: 13987 RVA: 0x0004DEB4 File Offset: 0x0004C0B4
	public string UserId
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerQuestBeginLoginV2Request_UserId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerQuestBeginLoginV2Request_UserId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060036A5 RID: 13989 RVA: 0x0004DEE9 File Offset: 0x0004C0E9
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.PlayerQuestBeginLoginV2Request_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036A6 RID: 13990 RVA: 0x0004DF09 File Offset: 0x0004C109
	public PlayerQuestBeginLoginV2Request() : this(MothershipApiPINVOKE.new_PlayerQuestBeginLoginV2Request(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000468 RID: 1128
	private HandleRef swigCPtr;
}
