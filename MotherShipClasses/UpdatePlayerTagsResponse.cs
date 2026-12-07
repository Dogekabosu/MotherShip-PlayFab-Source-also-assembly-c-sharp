using System;
using System.Runtime.InteropServices;

// Token: 0x02000296 RID: 662
public class UpdatePlayerTagsResponse : MothershipResponse
{
	// Token: 0x0600409A RID: 16538 RVA: 0x00068E4C File Offset: 0x0006704C
	internal UpdatePlayerTagsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdatePlayerTagsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600409B RID: 16539 RVA: 0x00068E68 File Offset: 0x00067068
	internal static HandleRef getCPtr(UpdatePlayerTagsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600409C RID: 16540 RVA: 0x00068E7F File Offset: 0x0006707F
	internal static HandleRef swigRelease(UpdatePlayerTagsResponse obj)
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

	// Token: 0x0600409D RID: 16541 RVA: 0x00068EB8 File Offset: 0x000670B8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdatePlayerTagsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600409E RID: 16542 RVA: 0x00068F38 File Offset: 0x00067138
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.UpdatePlayerTagsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600409F RID: 16543 RVA: 0x00068F54 File Offset: 0x00067154
	public static UpdatePlayerTagsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.UpdatePlayerTagsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		UpdatePlayerTagsResponse result = (intPtr == IntPtr.Zero) ? null : new UpdatePlayerTagsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005E5 RID: 1509
	// (get) Token: 0x060040A1 RID: 16545 RVA: 0x00068FB4 File Offset: 0x000671B4
	// (set) Token: 0x060040A0 RID: 16544 RVA: 0x00068F91 File Offset: 0x00067191
	public PlayerTagsUpdateMap playersToTags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdatePlayerTagsResponse_playersToTags_get(this.swigCPtr);
			PlayerTagsUpdateMap result = (intPtr == IntPtr.Zero) ? null : new PlayerTagsUpdateMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdatePlayerTagsResponse_playersToTags_set(this.swigCPtr, PlayerTagsUpdateMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060040A2 RID: 16546 RVA: 0x00068FF1 File Offset: 0x000671F1
	public UpdatePlayerTagsResponse() : this(MothershipApiPINVOKE.new_UpdatePlayerTagsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005B8 RID: 1464
	private HandleRef swigCPtr;
}
