using System;
using System.Runtime.InteropServices;

// Token: 0x020001E5 RID: 485
public class PlayerQuestBeginLoginV2Response : MothershipResponse
{
	// Token: 0x060036A7 RID: 13991 RVA: 0x0004DF24 File Offset: 0x0004C124
	internal PlayerQuestBeginLoginV2Response(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.PlayerQuestBeginLoginV2Response_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060036A8 RID: 13992 RVA: 0x0004DF40 File Offset: 0x0004C140
	internal static HandleRef getCPtr(PlayerQuestBeginLoginV2Response obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060036A9 RID: 13993 RVA: 0x0004DF57 File Offset: 0x0004C157
	internal static HandleRef swigRelease(PlayerQuestBeginLoginV2Response obj)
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

	// Token: 0x060036AA RID: 13994 RVA: 0x0004DF90 File Offset: 0x0004C190
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_PlayerQuestBeginLoginV2Response(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700045A RID: 1114
	// (get) Token: 0x060036AC RID: 13996 RVA: 0x0004E02B File Offset: 0x0004C22B
	// (set) Token: 0x060036AB RID: 13995 RVA: 0x0004E010 File Offset: 0x0004C210
	public string AttestationNonce
	{
		get
		{
			string result = MothershipApiPINVOKE.PlayerQuestBeginLoginV2Response_AttestationNonce_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.PlayerQuestBeginLoginV2Response_AttestationNonce_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060036AD RID: 13997 RVA: 0x0004E045 File Offset: 0x0004C245
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.PlayerQuestBeginLoginV2Response_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036AE RID: 13998 RVA: 0x0004E060 File Offset: 0x0004C260
	public static PlayerQuestBeginLoginV2Response FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.PlayerQuestBeginLoginV2Response_FromMothershipResponse(MothershipResponse.getCPtr(response));
		PlayerQuestBeginLoginV2Response result = (intPtr == IntPtr.Zero) ? null : new PlayerQuestBeginLoginV2Response(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060036AF RID: 13999 RVA: 0x0004E09D File Offset: 0x0004C29D
	public PlayerQuestBeginLoginV2Response() : this(MothershipApiPINVOKE.new_PlayerQuestBeginLoginV2Response(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000469 RID: 1129
	private HandleRef swigCPtr;
}
