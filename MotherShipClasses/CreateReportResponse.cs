using System;
using System.Runtime.InteropServices;

// Token: 0x02000061 RID: 97
public class CreateReportResponse : MothershipResponse
{
	// Token: 0x0600050A RID: 1290 RVA: 0x00010990 File Offset: 0x0000EB90
	internal CreateReportResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateReportResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x000109AC File Offset: 0x0000EBAC
	internal static HandleRef getCPtr(CreateReportResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x000109C3 File Offset: 0x0000EBC3
	internal static HandleRef swigRelease(CreateReportResponse obj)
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

	// Token: 0x0600050D RID: 1293 RVA: 0x000109FC File Offset: 0x0000EBFC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateReportResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x00010A7C File Offset: 0x0000EC7C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateReportResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x00010A98 File Offset: 0x0000EC98
	public static CreateReportResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateReportResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateReportResponse result = (intPtr == IntPtr.Zero) ? null : new CreateReportResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x00010AD5 File Offset: 0x0000ECD5
	public CreateReportResponse() : this(MothershipApiPINVOKE.new_CreateReportResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000FA RID: 250
	private HandleRef swigCPtr;
}
