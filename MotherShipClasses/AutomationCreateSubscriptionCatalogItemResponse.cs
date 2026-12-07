using System;
using System.Runtime.InteropServices;

// Token: 0x02000016 RID: 22
public class AutomationCreateSubscriptionCatalogItemResponse : MothershipResponse
{
	// Token: 0x0600019D RID: 413 RVA: 0x00006301 File Offset: 0x00004501
	internal AutomationCreateSubscriptionCatalogItemResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000631D File Offset: 0x0000451D
	internal static HandleRef getCPtr(AutomationCreateSubscriptionCatalogItemResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00006334 File Offset: 0x00004534
	internal static HandleRef swigRelease(AutomationCreateSubscriptionCatalogItemResponse obj)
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

	// Token: 0x060001A0 RID: 416 RVA: 0x0000636C File Offset: 0x0000456C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationCreateSubscriptionCatalogItemResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x000063EC File Offset: 0x000045EC
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00006408 File Offset: 0x00004608
	public static AutomationCreateSubscriptionCatalogItemResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.AutomationCreateSubscriptionCatalogItemResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		AutomationCreateSubscriptionCatalogItemResponse result = (intPtr == IntPtr.Zero) ? null : new AutomationCreateSubscriptionCatalogItemResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x00006445 File Offset: 0x00004645
	public AutomationCreateSubscriptionCatalogItemResponse() : this(MothershipApiPINVOKE.new_AutomationCreateSubscriptionCatalogItemResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400003A RID: 58
	private HandleRef swigCPtr;
}
