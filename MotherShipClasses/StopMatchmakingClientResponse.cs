using System;
using System.Runtime.InteropServices;

// Token: 0x02000246 RID: 582
public class StopMatchmakingClientResponse : MothershipResponse
{
	// Token: 0x06003BB8 RID: 15288 RVA: 0x0005C52C File Offset: 0x0005A72C
	internal StopMatchmakingClientResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StopMatchmakingClientResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BB9 RID: 15289 RVA: 0x0005C548 File Offset: 0x0005A748
	internal static HandleRef getCPtr(StopMatchmakingClientResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BBA RID: 15290 RVA: 0x0005C55F File Offset: 0x0005A75F
	internal static HandleRef swigRelease(StopMatchmakingClientResponse obj)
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

	// Token: 0x06003BBB RID: 15291 RVA: 0x0005C598 File Offset: 0x0005A798
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StopMatchmakingClientResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003BBC RID: 15292 RVA: 0x0005C618 File Offset: 0x0005A818
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.StopMatchmakingClientResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003BBD RID: 15293 RVA: 0x0005C634 File Offset: 0x0005A834
	public static StopMatchmakingClientResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.StopMatchmakingClientResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		StopMatchmakingClientResponse result = (intPtr == IntPtr.Zero) ? null : new StopMatchmakingClientResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003BBE RID: 15294 RVA: 0x0005C671 File Offset: 0x0005A871
	public StopMatchmakingClientResponse() : this(MothershipApiPINVOKE.new_StopMatchmakingClientResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400052C RID: 1324
	private HandleRef swigCPtr;
}
