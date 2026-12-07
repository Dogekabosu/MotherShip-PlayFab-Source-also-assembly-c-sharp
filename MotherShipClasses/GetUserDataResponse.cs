using System;
using System.Runtime.InteropServices;

// Token: 0x02000100 RID: 256
public class GetUserDataResponse : MothershipUserData
{
	// Token: 0x06000B69 RID: 2921 RVA: 0x00024DD8 File Offset: 0x00022FD8
	internal GetUserDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x00024DF4 File Offset: 0x00022FF4
	internal static HandleRef getCPtr(GetUserDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x00024E0B File Offset: 0x0002300B
	internal static HandleRef swigRelease(GetUserDataResponse obj)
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

	// Token: 0x06000B6C RID: 2924 RVA: 0x00024E44 File Offset: 0x00023044
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x00024EC4 File Offset: 0x000230C4
	public override bool ParseFromResponseString(string response)
	{
		bool userDataResponse_ParseFromResponseString = MothershipApiPINVOKE.GetUserDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return userDataResponse_ParseFromResponseString;
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x00024EE0 File Offset: 0x000230E0
	public static GetUserDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr userDataResponse_FromMothershipResponse = MothershipApiPINVOKE.GetUserDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetUserDataResponse result = (userDataResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetUserDataResponse(userDataResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x00024F1D File Offset: 0x0002311D
	public GetUserDataResponse() : this(MothershipApiPINVOKE.new_GetUserDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400025E RID: 606
	private HandleRef swigCPtr;
}
