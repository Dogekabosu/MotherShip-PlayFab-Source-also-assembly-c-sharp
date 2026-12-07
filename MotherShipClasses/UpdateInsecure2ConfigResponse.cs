using System;
using System.Runtime.InteropServices;

// Token: 0x02000293 RID: 659
public class UpdateInsecure2ConfigResponse : MothershipResponse
{
	// Token: 0x0600407C RID: 16508 RVA: 0x0006881A File Offset: 0x00066A1A
	internal UpdateInsecure2ConfigResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure2ConfigResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600407D RID: 16509 RVA: 0x00068836 File Offset: 0x00066A36
	internal static HandleRef getCPtr(UpdateInsecure2ConfigResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600407E RID: 16510 RVA: 0x0006884D File Offset: 0x00066A4D
	internal static HandleRef swigRelease(UpdateInsecure2ConfigResponse obj)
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

	// Token: 0x0600407F RID: 16511 RVA: 0x00068884 File Offset: 0x00066A84
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure2ConfigResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004080 RID: 16512 RVA: 0x00068904 File Offset: 0x00066B04
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateInsecure2ConfigResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004081 RID: 16513 RVA: 0x00068920 File Offset: 0x00066B20
	public static UpdateInsecure2ConfigResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateInsecure2ConfigResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateInsecure2ConfigResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateInsecure2ConfigResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x06004083 RID: 16515 RVA: 0x00068980 File Offset: 0x00066B80
	// (set) Token: 0x06004082 RID: 16514 RVA: 0x0006895D File Offset: 0x00066B5D
	public MothershipTitleEnvironment env
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateInsecure2ConfigResponse_env_get(this.swigCPtr);
			MothershipTitleEnvironment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvironment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure2ConfigResponse_env_set(this.swigCPtr, MothershipTitleEnvironment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004084 RID: 16516 RVA: 0x000689BD File Offset: 0x00066BBD
	public UpdateInsecure2ConfigResponse() : this(MothershipApiPINVOKE.new_UpdateInsecure2ConfigResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005B2 RID: 1458
	private HandleRef swigCPtr;
}
