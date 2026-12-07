using System;
using System.Runtime.InteropServices;

// Token: 0x0200001B RID: 27
public class AutomationListSubscriptionCatalogItemsRequest : MothershipRequest
{
	// Token: 0x060001CB RID: 459 RVA: 0x00006CE8 File Offset: 0x00004EE8
	internal AutomationListSubscriptionCatalogItemsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00006D04 File Offset: 0x00004F04
	internal static HandleRef getCPtr(AutomationListSubscriptionCatalogItemsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00006D1B File Offset: 0x00004F1B
	internal static HandleRef swigRelease(AutomationListSubscriptionCatalogItemsRequest obj)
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

	// Token: 0x060001CE RID: 462 RVA: 0x00006D54 File Offset: 0x00004F54
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationListSubscriptionCatalogItemsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00006DD4 File Offset: 0x00004FD4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060001D1 RID: 465 RVA: 0x00006E0F File Offset: 0x0000500F
	// (set) Token: 0x060001D0 RID: 464 RVA: 0x00006DF4 File Offset: 0x00004FF4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060001D3 RID: 467 RVA: 0x00006E44 File Offset: 0x00005044
	// (set) Token: 0x060001D2 RID: 466 RVA: 0x00006E29 File Offset: 0x00005029
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationListSubscriptionCatalogItemsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00006E5E File Offset: 0x0000505E
	public AutomationListSubscriptionCatalogItemsRequest() : this(MothershipApiPINVOKE.new_AutomationListSubscriptionCatalogItemsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000045 RID: 69
	private HandleRef swigCPtr;
}
