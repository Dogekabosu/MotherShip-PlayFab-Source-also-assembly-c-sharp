using System;
using System.Runtime.InteropServices;

// Token: 0x020000FE RID: 254
public class GetUserDataMetadataResponse : MothershipUserDataMetadata
{
	// Token: 0x06000B52 RID: 2898 RVA: 0x00024A47 File Offset: 0x00022C47
	internal GetUserDataMetadataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataMetadataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B53 RID: 2899 RVA: 0x00024A63 File Offset: 0x00022C63
	internal static HandleRef getCPtr(GetUserDataMetadataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B54 RID: 2900 RVA: 0x00024A7A File Offset: 0x00022C7A
	internal static HandleRef swigRelease(GetUserDataMetadataResponse obj)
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

	// Token: 0x06000B55 RID: 2901 RVA: 0x00024AB4 File Offset: 0x00022CB4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataMetadataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x00024B34 File Offset: 0x00022D34
	public override bool ParseFromResponseString(string response)
	{
		bool userDataMetadataResponse_ParseFromResponseString = MothershipApiPINVOKE.GetUserDataMetadataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return userDataMetadataResponse_ParseFromResponseString;
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x00024B50 File Offset: 0x00022D50
	public static GetUserDataMetadataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr userDataMetadataResponse_FromMothershipResponse = MothershipApiPINVOKE.GetUserDataMetadataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		GetUserDataMetadataResponse result = (userDataMetadataResponse_FromMothershipResponse == IntPtr.Zero) ? null : new GetUserDataMetadataResponse(userDataMetadataResponse_FromMothershipResponse, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x00024B8D File Offset: 0x00022D8D
	public GetUserDataMetadataResponse() : this(MothershipApiPINVOKE.new_GetUserDataMetadataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400025C RID: 604
	private HandleRef swigCPtr;
}
