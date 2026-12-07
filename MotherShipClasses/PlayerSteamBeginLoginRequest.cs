using System;
using System.Runtime.InteropServices;

// Token: 0x020001E7 RID: 487
public class PlayerSteamBeginLoginRequest : LoginRequest
{
	// Token: 0x060036BC RID: 14012 RVA: 0x0004E27E File Offset: 0x0004C47E
	internal PlayerSteamBeginLoginRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PlayerSteamBeginLoginRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036BD RID: 14013 RVA: 0x0004E29A File Offset: 0x0004C49A
	internal static HandleRef getCPtr(PlayerSteamBeginLoginRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036BE RID: 14014 RVA: 0x0004E2B1 File Offset: 0x0004C4B1
	internal static HandleRef swigRelease(PlayerSteamBeginLoginRequest obj)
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

	// Token: 0x060036BF RID: 14015 RVA: 0x0004E2E8 File Offset: 0x0004C4E8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerSteamBeginLoginRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060036C0 RID: 14016 RVA: 0x0004E368 File Offset: 0x0004C568
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.PlayerSteamBeginLoginRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036C1 RID: 14017 RVA: 0x0004E388 File Offset: 0x0004C588
	public PlayerSteamBeginLoginRequest() : this(MothershipApiPINVOKE.new_PlayerSteamBeginLoginRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400046B RID: 1131
	private HandleRef swigCPtr;
}
