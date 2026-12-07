using System;
using System.Runtime.InteropServices;

// Token: 0x02000295 RID: 661
public class UpdatePlayerTagsRequest : MothershipRequest
{
	// Token: 0x0600408E RID: 16526 RVA: 0x00068C5C File Offset: 0x00066E5C
	internal UpdatePlayerTagsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdatePlayerTagsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600408F RID: 16527 RVA: 0x00068C78 File Offset: 0x00066E78
	internal static HandleRef getCPtr(UpdatePlayerTagsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004090 RID: 16528 RVA: 0x00068C8F File Offset: 0x00066E8F
	internal static HandleRef swigRelease(UpdatePlayerTagsRequest obj)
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

	// Token: 0x06004091 RID: 16529 RVA: 0x00068CC8 File Offset: 0x00066EC8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdatePlayerTagsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004092 RID: 16530 RVA: 0x00068D48 File Offset: 0x00066F48
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdatePlayerTagsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x06004094 RID: 16532 RVA: 0x00068D83 File Offset: 0x00066F83
	// (set) Token: 0x06004093 RID: 16531 RVA: 0x00068D68 File Offset: 0x00066F68
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdatePlayerTagsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdatePlayerTagsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005E3 RID: 1507
	// (get) Token: 0x06004096 RID: 16534 RVA: 0x00068DB8 File Offset: 0x00066FB8
	// (set) Token: 0x06004095 RID: 16533 RVA: 0x00068D9D File Offset: 0x00066F9D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdatePlayerTagsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdatePlayerTagsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005E4 RID: 1508
	// (get) Token: 0x06004098 RID: 16536 RVA: 0x00068DF4 File Offset: 0x00066FF4
	// (set) Token: 0x06004097 RID: 16535 RVA: 0x00068DD2 File Offset: 0x00066FD2
	public PlayerTagsUpdateMap playersToTags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdatePlayerTagsRequest_playersToTags_get(this.swigCPtr);
			PlayerTagsUpdateMap result = (intPtr == IntPtr.Zero) ? null : new PlayerTagsUpdateMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdatePlayerTagsRequest_playersToTags_set(this.swigCPtr, PlayerTagsUpdateMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004099 RID: 16537 RVA: 0x00068E31 File Offset: 0x00067031
	public UpdatePlayerTagsRequest() : this(MothershipApiPINVOKE.new_UpdatePlayerTagsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005B7 RID: 1463
	private HandleRef swigCPtr;
}
