using System;
using System.Runtime.InteropServices;

// Token: 0x020002A7 RID: 679
public class UpdateRiftConfigResponse : MothershipResponse
{
	// Token: 0x06004162 RID: 16738 RVA: 0x0006B428 File Offset: 0x00069628
	internal UpdateRiftConfigResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateRiftConfigResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004163 RID: 16739 RVA: 0x0006B444 File Offset: 0x00069644
	internal static HandleRef getCPtr(UpdateRiftConfigResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004164 RID: 16740 RVA: 0x0006B45B File Offset: 0x0006965B
	internal static HandleRef swigRelease(UpdateRiftConfigResponse obj)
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

	// Token: 0x06004165 RID: 16741 RVA: 0x0006B494 File Offset: 0x00069694
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateRiftConfigResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004166 RID: 16742 RVA: 0x0006B514 File Offset: 0x00069714
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateRiftConfigResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004167 RID: 16743 RVA: 0x0006B530 File Offset: 0x00069730
	public static UpdateRiftConfigResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateRiftConfigResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateRiftConfigResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateRiftConfigResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700060A RID: 1546
	// (get) Token: 0x06004169 RID: 16745 RVA: 0x0006B590 File Offset: 0x00069790
	// (set) Token: 0x06004168 RID: 16744 RVA: 0x0006B56D File Offset: 0x0006976D
	public MothershipTitleEnvironment env
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateRiftConfigResponse_env_get(this.swigCPtr);
			MothershipTitleEnvironment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvironment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateRiftConfigResponse_env_set(this.swigCPtr, MothershipTitleEnvironment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600416A RID: 16746 RVA: 0x0006B5CD File Offset: 0x000697CD
	public UpdateRiftConfigResponse() : this(MothershipApiPINVOKE.new_UpdateRiftConfigResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005DE RID: 1502
	private HandleRef swigCPtr;
}
