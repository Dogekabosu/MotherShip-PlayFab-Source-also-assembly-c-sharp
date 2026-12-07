using System;
using System.Runtime.InteropServices;

// Token: 0x020000C4 RID: 196
public class GetEnvironmentResponse : MothershipResponse
{
	// Token: 0x06000924 RID: 2340 RVA: 0x0001D37D File Offset: 0x0001B57D
	internal GetEnvironmentResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEnvironmentResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0001D399 File Offset: 0x0001B599
	internal static HandleRef getCPtr(GetEnvironmentResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000926 RID: 2342 RVA: 0x0001D3B0 File Offset: 0x0001B5B0
	internal static HandleRef swigRelease(GetEnvironmentResponse obj)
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

	// Token: 0x06000927 RID: 2343 RVA: 0x0001D3E8 File Offset: 0x0001B5E8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEnvironmentResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x0001D468 File Offset: 0x0001B668
	public override bool ParseFromResponseString(string response)
	{
		bool environmentResponse_ParseFromResponseString = MothershipApiPINVOKE.GetEnvironmentResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return environmentResponse_ParseFromResponseString;
	}

	// Token: 0x06000929 RID: 2345 RVA: 0x0001D484 File Offset: 0x0001B684
	public static GetEnvironmentResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr environmentResponse_FromMothershipResponse = MothershipApiPINVOKE.GetEnvironmentResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetEnvironmentResponse result = (environmentResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetEnvironmentResponse(environmentResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001D4E4 File Offset: 0x0001B6E4
	// (set) Token: 0x0600092A RID: 2346 RVA: 0x0001D4C1 File Offset: 0x0001B6C1
	public MothershipTitleEnvironment env
	{
		get
		{
			IntPtr environmentResponse_env_get = MothershipApiPINVOKE.GetEnvironmentResponse_env_get(this.swigCPtr);
			MothershipTitleEnvironment result = (environmentResponse_env_get == IntPtr.Zero) ? null : new MothershipTitleEnvironment(environmentResponse_env_get, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GetEnvironmentResponse_env_set(this.swigCPtr, MothershipTitleEnvironment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x0001D521 File Offset: 0x0001B721
	public GetEnvironmentResponse() : this(MothershipApiPINVOKE.new_GetEnvironmentResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001D1 RID: 465
	private HandleRef swigCPtr;
}
