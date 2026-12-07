using System;
using System.Runtime.InteropServices;

// Token: 0x02000169 RID: 361
public class ListUserDataResponse : MothershipResponse
{
	// Token: 0x0600111F RID: 4383 RVA: 0x000356C6 File Offset: 0x000338C6
	internal ListUserDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x000356E2 File Offset: 0x000338E2
	internal static HandleRef getCPtr(ListUserDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x000356F9 File Offset: 0x000338F9
	internal static HandleRef swigRelease(ListUserDataResponse obj)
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

	// Token: 0x06001122 RID: 4386 RVA: 0x00035730 File Offset: 0x00033930
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x000357B0 File Offset: 0x000339B0
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListUserDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x000357CC File Offset: 0x000339CC
	public static ListUserDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListUserDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListUserDataResponse result = (intPtr == IntPtr.Zero) ? null : new ListUserDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06001126 RID: 4390 RVA: 0x0003582C File Offset: 0x00033A2C
	// (set) Token: 0x06001125 RID: 4389 RVA: 0x00035809 File Offset: 0x00033A09
	public UserDataShortVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListUserDataResponse_Results_get(this.swigCPtr);
			UserDataShortVector result = (intPtr == IntPtr.Zero) ? null : new UserDataShortVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUserDataResponse_Results_set(this.swigCPtr, UserDataShortVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x00035869 File Offset: 0x00033A69
	public ListUserDataResponse() : this(MothershipApiPINVOKE.new_ListUserDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000342 RID: 834
	private HandleRef swigCPtr;
}
