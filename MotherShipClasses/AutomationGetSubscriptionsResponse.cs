using System;
using System.Runtime.InteropServices;

// Token: 0x02000019 RID: 25
public class AutomationGetSubscriptionsResponse : MothershipResponse
{
	// Token: 0x060001B9 RID: 441 RVA: 0x000068AA File Offset: 0x00004AAA
	internal AutomationGetSubscriptionsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AutomationGetSubscriptionsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001BA RID: 442 RVA: 0x000068C6 File Offset: 0x00004AC6
	internal static HandleRef getCPtr(AutomationGetSubscriptionsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x000068DD File Offset: 0x00004ADD
	internal static HandleRef swigRelease(AutomationGetSubscriptionsResponse obj)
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

	// Token: 0x060001BC RID: 444 RVA: 0x00006914 File Offset: 0x00004B14
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AutomationGetSubscriptionsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060001BE RID: 446 RVA: 0x000069B4 File Offset: 0x00004BB4
	// (set) Token: 0x060001BD RID: 445 RVA: 0x00006994 File Offset: 0x00004B94
	public SubscriptionsVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.AutomationGetSubscriptionsResponse_Results_get(this.swigCPtr);
			SubscriptionsVector result = (intPtr == IntPtr.Zero) ? null : new SubscriptionsVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AutomationGetSubscriptionsResponse_Results_set(this.swigCPtr, SubscriptionsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060001BF RID: 447 RVA: 0x000069F1 File Offset: 0x00004BF1
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.AutomationGetSubscriptionsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00006A0C File Offset: 0x00004C0C
	public static AutomationGetSubscriptionsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.AutomationGetSubscriptionsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		AutomationGetSubscriptionsResponse result = (intPtr == IntPtr.Zero) ? null : new AutomationGetSubscriptionsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00006A49 File Offset: 0x00004C49
	public AutomationGetSubscriptionsResponse() : this(MothershipApiPINVOKE.new_AutomationGetSubscriptionsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000040 RID: 64
	private HandleRef swigCPtr;
}
