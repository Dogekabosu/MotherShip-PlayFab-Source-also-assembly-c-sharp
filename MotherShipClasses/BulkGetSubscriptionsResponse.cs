using System;
using System.Runtime.InteropServices;

// Token: 0x02000026 RID: 38
public class BulkGetSubscriptionsResponse : MothershipResponse
{
	// Token: 0x0600022C RID: 556 RVA: 0x00008098 File Offset: 0x00006298
	internal BulkGetSubscriptionsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetSubscriptionsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x000080B4 File Offset: 0x000062B4
	internal static HandleRef getCPtr(BulkGetSubscriptionsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x000080CB File Offset: 0x000062CB
	internal static HandleRef swigRelease(BulkGetSubscriptionsResponse obj)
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

	// Token: 0x0600022F RID: 559 RVA: 0x00008104 File Offset: 0x00006304
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetSubscriptionsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x06000231 RID: 561 RVA: 0x000081A4 File Offset: 0x000063A4
	// (set) Token: 0x06000230 RID: 560 RVA: 0x00008184 File Offset: 0x00006384
	public SubscriptionsByPlayerMap Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.BulkGetSubscriptionsResponse_Results_get(this.swigCPtr);
			SubscriptionsByPlayerMap result = (intPtr == IntPtr.Zero) ? null : new SubscriptionsByPlayerMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.BulkGetSubscriptionsResponse_Results_set(this.swigCPtr, SubscriptionsByPlayerMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000232 RID: 562 RVA: 0x000081E1 File Offset: 0x000063E1
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.BulkGetSubscriptionsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000233 RID: 563 RVA: 0x000081FC File Offset: 0x000063FC
	public static BulkGetSubscriptionsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.BulkGetSubscriptionsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		BulkGetSubscriptionsResponse result = (intPtr == IntPtr.Zero) ? null : new BulkGetSubscriptionsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00008239 File Offset: 0x00006439
	public BulkGetSubscriptionsResponse() : this(MothershipApiPINVOKE.new_BulkGetSubscriptionsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000056 RID: 86
	private HandleRef swigCPtr;
}
