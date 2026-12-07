using System;
using System.Runtime.InteropServices;

// Token: 0x0200024B RID: 587
public class StopMatchmakingServerResponse : MothershipResponse
{
	// Token: 0x06003BE0 RID: 15328 RVA: 0x0005CE38 File Offset: 0x0005B038
	internal StopMatchmakingServerResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StopMatchmakingServerResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BE1 RID: 15329 RVA: 0x0005CE54 File Offset: 0x0005B054
	internal static HandleRef getCPtr(StopMatchmakingServerResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x0005CE6B File Offset: 0x0005B06B
	internal static HandleRef swigRelease(StopMatchmakingServerResponse obj)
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

	// Token: 0x06003BE3 RID: 15331 RVA: 0x0005CEA4 File Offset: 0x0005B0A4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StopMatchmakingServerResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003BE4 RID: 15332 RVA: 0x0005CF24 File Offset: 0x0005B124
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.StopMatchmakingServerResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003BE5 RID: 15333 RVA: 0x0005CF40 File Offset: 0x0005B140
	public static StopMatchmakingServerResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.StopMatchmakingServerResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		StopMatchmakingServerResponse result = (intPtr == IntPtr.Zero) ? null : new StopMatchmakingServerResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003BE6 RID: 15334 RVA: 0x0005CF7D File Offset: 0x0005B17D
	public StopMatchmakingServerResponse() : this(MothershipApiPINVOKE.new_StopMatchmakingServerResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000537 RID: 1335
	private HandleRef swigCPtr;
}
