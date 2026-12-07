using System;
using System.Runtime.InteropServices;

// Token: 0x020001CF RID: 463
public class MothershipWriteEventsResponse : MothershipResponse
{
	// Token: 0x06003424 RID: 13348 RVA: 0x00047E0C File Offset: 0x0004600C
	internal MothershipWriteEventsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipWriteEventsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003425 RID: 13349 RVA: 0x00047E28 File Offset: 0x00046028
	internal static HandleRef getCPtr(MothershipWriteEventsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003426 RID: 13350 RVA: 0x00047E3F File Offset: 0x0004603F
	internal static HandleRef swigRelease(MothershipWriteEventsResponse obj)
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

	// Token: 0x06003427 RID: 13351 RVA: 0x00047E78 File Offset: 0x00046078
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipWriteEventsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003428 RID: 13352 RVA: 0x00047EF8 File Offset: 0x000460F8
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipWriteEventsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003429 RID: 13353 RVA: 0x00047F14 File Offset: 0x00046114
	public static MothershipWriteEventsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.MothershipWriteEventsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		MothershipWriteEventsResponse result = (intPtr == IntPtr.Zero) ? null : new MothershipWriteEventsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x0600342B RID: 13355 RVA: 0x00047F74 File Offset: 0x00046174
	// (set) Token: 0x0600342A RID: 13354 RVA: 0x00047F51 File Offset: 0x00046151
	public MothershipAnalyticsResult Result
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipWriteEventsResponse_Result_get(this.swigCPtr);
			MothershipAnalyticsResult result = (intPtr == IntPtr.Zero) ? null : new MothershipAnalyticsResult(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWriteEventsResponse_Result_set(this.swigCPtr, MothershipAnalyticsResult.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600342C RID: 13356 RVA: 0x00047FB1 File Offset: 0x000461B1
	public MothershipWriteEventsResponse() : this(MothershipApiPINVOKE.new_MothershipWriteEventsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000421 RID: 1057
	private HandleRef swigCPtr;
}
