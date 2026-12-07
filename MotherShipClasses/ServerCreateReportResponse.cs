using System;
using System.Runtime.InteropServices;

// Token: 0x02000220 RID: 544
public class ServerCreateReportResponse : MothershipResponse
{
	// Token: 0x06003A09 RID: 14857 RVA: 0x00057465 File Offset: 0x00055665
	internal ServerCreateReportResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerCreateReportResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A0A RID: 14858 RVA: 0x00057481 File Offset: 0x00055681
	internal static HandleRef getCPtr(ServerCreateReportResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A0B RID: 14859 RVA: 0x00057498 File Offset: 0x00055698
	internal static HandleRef swigRelease(ServerCreateReportResponse obj)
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

	// Token: 0x06003A0C RID: 14860 RVA: 0x000574D0 File Offset: 0x000556D0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerCreateReportResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A0D RID: 14861 RVA: 0x00057550 File Offset: 0x00055750
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ServerCreateReportResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003A0E RID: 14862 RVA: 0x0005756C File Offset: 0x0005576C
	public static ServerCreateReportResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ServerCreateReportResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ServerCreateReportResponse result = (intPtr == IntPtr.Zero) ? null : new ServerCreateReportResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003A0F RID: 14863 RVA: 0x000575A9 File Offset: 0x000557A9
	public ServerCreateReportResponse() : this(MothershipApiPINVOKE.new_ServerCreateReportResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004E0 RID: 1248
	private HandleRef swigCPtr;
}
