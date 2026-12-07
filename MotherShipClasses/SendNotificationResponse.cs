using System;
using System.Runtime.InteropServices;

// Token: 0x02000216 RID: 534
public class SendNotificationResponse : MothershipResponse
{
	// Token: 0x0600399A RID: 14746 RVA: 0x00055F9A File Offset: 0x0005419A
	internal SendNotificationResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SendNotificationResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600399B RID: 14747 RVA: 0x00055FB6 File Offset: 0x000541B6
	internal static HandleRef getCPtr(SendNotificationResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600399C RID: 14748 RVA: 0x00055FCD File Offset: 0x000541CD
	internal static HandleRef swigRelease(SendNotificationResponse obj)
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

	// Token: 0x0600399D RID: 14749 RVA: 0x00056004 File Offset: 0x00054204
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SendNotificationResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600399E RID: 14750 RVA: 0x00056084 File Offset: 0x00054284
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.SendNotificationResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600399F RID: 14751 RVA: 0x000560A0 File Offset: 0x000542A0
	public static SendNotificationResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.SendNotificationResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		SendNotificationResponse result = (intPtr == IntPtr.Zero) ? null : new SendNotificationResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060039A0 RID: 14752 RVA: 0x000560DD File Offset: 0x000542DD
	public SendNotificationResponse() : this(MothershipApiPINVOKE.new_SendNotificationResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004CD RID: 1229
	private HandleRef swigCPtr;
}
