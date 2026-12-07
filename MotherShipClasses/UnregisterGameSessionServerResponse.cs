using System;
using System.Runtime.InteropServices;

// Token: 0x02000278 RID: 632
public class UnregisterGameSessionServerResponse : MothershipResponse
{
	// Token: 0x06003F66 RID: 16230 RVA: 0x000652D0 File Offset: 0x000634D0
	internal UnregisterGameSessionServerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnregisterGameSessionServerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F67 RID: 16231 RVA: 0x000652EC File Offset: 0x000634EC
	internal static HandleRef getCPtr(UnregisterGameSessionServerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F68 RID: 16232 RVA: 0x00065303 File Offset: 0x00063503
	internal static HandleRef swigRelease(UnregisterGameSessionServerResponse obj)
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

	// Token: 0x06003F69 RID: 16233 RVA: 0x0006533C File Offset: 0x0006353C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnregisterGameSessionServerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F6A RID: 16234 RVA: 0x000653BC File Offset: 0x000635BC
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UnregisterGameSessionServerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003F6B RID: 16235 RVA: 0x000653D8 File Offset: 0x000635D8
	public static UnregisterGameSessionServerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UnregisterGameSessionServerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UnregisterGameSessionServerResponse result = (intPtr == IntPtr.Zero) ? null : new UnregisterGameSessionServerResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005B8 RID: 1464
	// (get) Token: 0x06003F6D RID: 16237 RVA: 0x00065438 File Offset: 0x00063638
	// (set) Token: 0x06003F6C RID: 16236 RVA: 0x00065415 File Offset: 0x00063615
	public GameSession Result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UnregisterGameSessionServerResponse_Result_get(this.swigCPtr);
			GameSession result = (intPtr == IntPtr.Zero) ? null : new GameSession(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnregisterGameSessionServerResponse_Result_set(this.swigCPtr, GameSession.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F6E RID: 16238 RVA: 0x00065475 File Offset: 0x00063675
	public UnregisterGameSessionServerResponse() : this(MothershipApiPINVOKE.new_UnregisterGameSessionServerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000582 RID: 1410
	private HandleRef swigCPtr;
}
