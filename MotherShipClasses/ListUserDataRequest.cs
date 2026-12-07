using System;
using System.Runtime.InteropServices;

// Token: 0x02000168 RID: 360
public class ListUserDataRequest : MothershipRequestShared
{
	// Token: 0x06001113 RID: 4371 RVA: 0x00035500 File Offset: 0x00033700
	internal ListUserDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x0003551C File Offset: 0x0003371C
	internal static HandleRef getCPtr(ListUserDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x00035533 File Offset: 0x00033733
	internal static HandleRef swigRelease(ListUserDataRequest obj)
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

	// Token: 0x06001116 RID: 4374 RVA: 0x0003556C File Offset: 0x0003376C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x000355EC File Offset: 0x000337EC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListUserDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06001119 RID: 4377 RVA: 0x00035627 File Offset: 0x00033827
	// (set) Token: 0x06001118 RID: 4376 RVA: 0x0003560C File Offset: 0x0003380C
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUserDataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUserDataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x0600111B RID: 4379 RVA: 0x0003565C File Offset: 0x0003385C
	// (set) Token: 0x0600111A RID: 4378 RVA: 0x00035641 File Offset: 0x00033841
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUserDataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUserDataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x0600111D RID: 4381 RVA: 0x00035691 File Offset: 0x00033891
	// (set) Token: 0x0600111C RID: 4380 RVA: 0x00035676 File Offset: 0x00033876
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUserDataRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUserDataRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x000356AB File Offset: 0x000338AB
	public ListUserDataRequest() : this(MothershipApiPINVOKE.new_ListUserDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000341 RID: 833
	private HandleRef swigCPtr;
}
