using System;
using System.Runtime.InteropServices;

// Token: 0x02000286 RID: 646
public class UpdateGameSessionAutomationResponse : MothershipResponse
{
	// Token: 0x06004004 RID: 16388 RVA: 0x00066F78 File Offset: 0x00065178
	internal UpdateGameSessionAutomationResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateGameSessionAutomationResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004005 RID: 16389 RVA: 0x00066F94 File Offset: 0x00065194
	internal static HandleRef getCPtr(UpdateGameSessionAutomationResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004006 RID: 16390 RVA: 0x00066FAB File Offset: 0x000651AB
	internal static HandleRef swigRelease(UpdateGameSessionAutomationResponse obj)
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

	// Token: 0x06004007 RID: 16391 RVA: 0x00066FE4 File Offset: 0x000651E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateGameSessionAutomationResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004008 RID: 16392 RVA: 0x00067064 File Offset: 0x00065264
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateGameSessionAutomationResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004009 RID: 16393 RVA: 0x00067080 File Offset: 0x00065280
	public static UpdateGameSessionAutomationResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateGameSessionAutomationResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateGameSessionAutomationResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateGameSessionAutomationResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005D5 RID: 1493
	// (get) Token: 0x0600400B RID: 16395 RVA: 0x000670E0 File Offset: 0x000652E0
	// (set) Token: 0x0600400A RID: 16394 RVA: 0x000670BD File Offset: 0x000652BD
	public GameSession Result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateGameSessionAutomationResponse_Result_get(this.swigCPtr);
			GameSession result = (intPtr == IntPtr.Zero) ? null : new GameSession(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationResponse_Result_set(this.swigCPtr, GameSession.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600400C RID: 16396 RVA: 0x0006711D File Offset: 0x0006531D
	public UpdateGameSessionAutomationResponse() : this(MothershipApiPINVOKE.new_UpdateGameSessionAutomationResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000599 RID: 1433
	private HandleRef swigCPtr;
}
