using System;
using System.Runtime.InteropServices;

// Token: 0x020000CF RID: 207
public class GetMySubscriptionsResponse : MothershipResponse
{
	// Token: 0x06000981 RID: 2433 RVA: 0x0001E9DF File Offset: 0x0001CBDF
	internal GetMySubscriptionsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetMySubscriptionsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x0001E9FB File Offset: 0x0001CBFB
	internal static HandleRef getCPtr(GetMySubscriptionsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x0001EA12 File Offset: 0x0001CC12
	internal static HandleRef swigRelease(GetMySubscriptionsResponse obj)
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

	// Token: 0x06000984 RID: 2436 RVA: 0x0001EA4C File Offset: 0x0001CC4C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetMySubscriptionsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06000986 RID: 2438 RVA: 0x0001EAEC File Offset: 0x0001CCEC
	// (set) Token: 0x06000985 RID: 2437 RVA: 0x0001EACC File Offset: 0x0001CCCC
	public SubscriptionsVector Results
	{
		get
		{
			IntPtr mySubscriptionsResponse_Results_get = MothershipApiPINVOKE.GetMySubscriptionsResponse_Results_get(this.swigCPtr);
			SubscriptionsVector result = (mySubscriptionsResponse_Results_get == IntPtr.Zero) ? null : new SubscriptionsVector(mySubscriptionsResponse_Results_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetMySubscriptionsResponse_Results_set(this.swigCPtr, SubscriptionsVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x0001EB29 File Offset: 0x0001CD29
	public override bool ParseFromResponseString(string response)
	{
		bool mySubscriptionsResponse_ParseFromResponseString = MothershipApiPINVOKE.GetMySubscriptionsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return mySubscriptionsResponse_ParseFromResponseString;
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x0001EB44 File Offset: 0x0001CD44
	public static GetMySubscriptionsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr mySubscriptionsResponse_FromMothershipResponse = MothershipApiPINVOKE.GetMySubscriptionsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetMySubscriptionsResponse result = (mySubscriptionsResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetMySubscriptionsResponse(mySubscriptionsResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x0001EB81 File Offset: 0x0001CD81
	public GetMySubscriptionsResponse() : this(MothershipApiPINVOKE.new_GetMySubscriptionsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001EE RID: 494
	private HandleRef swigCPtr;
}
