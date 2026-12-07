using System;
using System.Runtime.InteropServices;

// Token: 0x020001E8 RID: 488
public class PlayerSteamBeginLoginResponse : MothershipResponse
{
	// Token: 0x060036C2 RID: 14018 RVA: 0x0004E3A3 File Offset: 0x0004C5A3
	internal PlayerSteamBeginLoginResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PlayerSteamBeginLoginResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036C3 RID: 14019 RVA: 0x0004E3BF File Offset: 0x0004C5BF
	internal static HandleRef getCPtr(PlayerSteamBeginLoginResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036C4 RID: 14020 RVA: 0x0004E3D6 File Offset: 0x0004C5D6
	internal static HandleRef swigRelease(PlayerSteamBeginLoginResponse obj)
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

	// Token: 0x060036C5 RID: 14021 RVA: 0x0004E410 File Offset: 0x0004C610
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerSteamBeginLoginResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700045E RID: 1118
	// (get) Token: 0x060036C7 RID: 14023 RVA: 0x0004E4AB File Offset: 0x0004C6AB
	// (set) Token: 0x060036C6 RID: 14022 RVA: 0x0004E490 File Offset: 0x0004C690
	public string Nonce
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerSteamBeginLoginResponse_Nonce_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerSteamBeginLoginResponse_Nonce_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060036C8 RID: 14024 RVA: 0x0004E4C5 File Offset: 0x0004C6C5
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.PlayerSteamBeginLoginResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036C9 RID: 14025 RVA: 0x0004E4E0 File Offset: 0x0004C6E0
	public static PlayerSteamBeginLoginResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.PlayerSteamBeginLoginResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		PlayerSteamBeginLoginResponse result = (intPtr == IntPtr.Zero) ? null : new PlayerSteamBeginLoginResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036CA RID: 14026 RVA: 0x0004E51D File Offset: 0x0004C71D
	public PlayerSteamBeginLoginResponse() : this(MothershipApiPINVOKE.new_PlayerSteamBeginLoginResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400046C RID: 1132
	private HandleRef swigCPtr;
}
