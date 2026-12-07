using System;
using System.Runtime.InteropServices;

// Token: 0x020002A3 RID: 675
public class UpdateQuestConfigResponse : MothershipResponse
{
	// Token: 0x06004139 RID: 16697 RVA: 0x0006AC6C File Offset: 0x00068E6C
	internal UpdateQuestConfigResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateQuestConfigResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600413A RID: 16698 RVA: 0x0006AC88 File Offset: 0x00068E88
	internal static HandleRef getCPtr(UpdateQuestConfigResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600413B RID: 16699 RVA: 0x0006AC9F File Offset: 0x00068E9F
	internal static HandleRef swigRelease(UpdateQuestConfigResponse obj)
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

	// Token: 0x0600413C RID: 16700 RVA: 0x0006ACD8 File Offset: 0x00068ED8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateQuestConfigResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600413D RID: 16701 RVA: 0x0006AD58 File Offset: 0x00068F58
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdateQuestConfigResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600413E RID: 16702 RVA: 0x0006AD74 File Offset: 0x00068F74
	public static UpdateQuestConfigResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdateQuestConfigResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdateQuestConfigResponse result = (intPtr == IntPtr.Zero) ? null : new UpdateQuestConfigResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000604 RID: 1540
	// (get) Token: 0x06004140 RID: 16704 RVA: 0x0006ADD4 File Offset: 0x00068FD4
	// (set) Token: 0x0600413F RID: 16703 RVA: 0x0006ADB1 File Offset: 0x00068FB1
	public MothershipTitleEnvironment env
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateQuestConfigResponse_env_get(this.swigCPtr);
			MothershipTitleEnvironment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvironment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateQuestConfigResponse_env_set(this.swigCPtr, MothershipTitleEnvironment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004141 RID: 16705 RVA: 0x0006AE11 File Offset: 0x00069011
	public UpdateQuestConfigResponse() : this(MothershipApiPINVOKE.new_UpdateQuestConfigResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005D7 RID: 1495
	private HandleRef swigCPtr;
}
