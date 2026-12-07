using System;
using System.Runtime.InteropServices;

// Token: 0x02000273 RID: 627
public class UnregisterGameSessionAutomationResponse : MothershipResponse
{
	// Token: 0x06003F3C RID: 16188 RVA: 0x00064966 File Offset: 0x00062B66
	internal UnregisterGameSessionAutomationResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnregisterGameSessionAutomationResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F3D RID: 16189 RVA: 0x00064982 File Offset: 0x00062B82
	internal static HandleRef getCPtr(UnregisterGameSessionAutomationResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F3E RID: 16190 RVA: 0x00064999 File Offset: 0x00062B99
	internal static HandleRef swigRelease(UnregisterGameSessionAutomationResponse obj)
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

	// Token: 0x06003F3F RID: 16191 RVA: 0x000649D0 File Offset: 0x00062BD0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnregisterGameSessionAutomationResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F40 RID: 16192 RVA: 0x00064A50 File Offset: 0x00062C50
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UnregisterGameSessionAutomationResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003F41 RID: 16193 RVA: 0x00064A6C File Offset: 0x00062C6C
	public static UnregisterGameSessionAutomationResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UnregisterGameSessionAutomationResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UnregisterGameSessionAutomationResponse result = (intPtr == IntPtr.Zero) ? null : new UnregisterGameSessionAutomationResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005B6 RID: 1462
	// (get) Token: 0x06003F43 RID: 16195 RVA: 0x00064ACC File Offset: 0x00062CCC
	// (set) Token: 0x06003F42 RID: 16194 RVA: 0x00064AA9 File Offset: 0x00062CA9
	public GameSession Result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UnregisterGameSessionAutomationResponse_Result_get(this.swigCPtr);
			GameSession result = (intPtr == IntPtr.Zero) ? null : new GameSession(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnregisterGameSessionAutomationResponse_Result_set(this.swigCPtr, GameSession.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F44 RID: 16196 RVA: 0x00064B09 File Offset: 0x00062D09
	public UnregisterGameSessionAutomationResponse() : this(MothershipApiPINVOKE.new_UnregisterGameSessionAutomationResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000577 RID: 1399
	private HandleRef swigCPtr;
}
