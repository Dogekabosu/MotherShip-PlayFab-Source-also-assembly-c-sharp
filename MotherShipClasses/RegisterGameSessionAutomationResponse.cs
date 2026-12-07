using System;
using System.Runtime.InteropServices;

// Token: 0x020001FC RID: 508
public class RegisterGameSessionAutomationResponse : MothershipResponse
{
	// Token: 0x06003896 RID: 14486 RVA: 0x00052AEC File Offset: 0x00050CEC
	internal RegisterGameSessionAutomationResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RegisterGameSessionAutomationResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003897 RID: 14487 RVA: 0x00052B08 File Offset: 0x00050D08
	internal static HandleRef getCPtr(RegisterGameSessionAutomationResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003898 RID: 14488 RVA: 0x00052B1F File Offset: 0x00050D1F
	internal static HandleRef swigRelease(RegisterGameSessionAutomationResponse obj)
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

	// Token: 0x06003899 RID: 14489 RVA: 0x00052B58 File Offset: 0x00050D58
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RegisterGameSessionAutomationResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600389A RID: 14490 RVA: 0x00052BD8 File Offset: 0x00050DD8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.RegisterGameSessionAutomationResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600389B RID: 14491 RVA: 0x00052BF4 File Offset: 0x00050DF4
	public static RegisterGameSessionAutomationResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.RegisterGameSessionAutomationResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		RegisterGameSessionAutomationResponse result = (intPtr == IntPtr.Zero) ? null : new RegisterGameSessionAutomationResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004B3 RID: 1203
	// (get) Token: 0x0600389D RID: 14493 RVA: 0x00052C54 File Offset: 0x00050E54
	// (set) Token: 0x0600389C RID: 14492 RVA: 0x00052C31 File Offset: 0x00050E31
	public GameSession Result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.RegisterGameSessionAutomationResponse_Result_get(this.swigCPtr);
			GameSession result = (intPtr == IntPtr.Zero) ? null : new GameSession(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationResponse_Result_set(this.swigCPtr, GameSession.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600389E RID: 14494 RVA: 0x00052C91 File Offset: 0x00050E91
	public RegisterGameSessionAutomationResponse() : this(MothershipApiPINVOKE.new_RegisterGameSessionAutomationResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000494 RID: 1172
	private HandleRef swigCPtr;
}
