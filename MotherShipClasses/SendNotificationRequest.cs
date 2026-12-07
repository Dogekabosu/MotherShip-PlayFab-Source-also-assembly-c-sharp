using System;
using System.Runtime.InteropServices;

// Token: 0x02000215 RID: 533
public class SendNotificationRequest : MothershipRequest
{
	// Token: 0x0600398E RID: 14734 RVA: 0x00055DAB File Offset: 0x00053FAB
	internal SendNotificationRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SendNotificationRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600398F RID: 14735 RVA: 0x00055DC7 File Offset: 0x00053FC7
	internal static HandleRef getCPtr(SendNotificationRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003990 RID: 14736 RVA: 0x00055DDE File Offset: 0x00053FDE
	internal static HandleRef swigRelease(SendNotificationRequest obj)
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

	// Token: 0x06003991 RID: 14737 RVA: 0x00055E18 File Offset: 0x00054018
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SendNotificationRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004D0 RID: 1232
	// (get) Token: 0x06003993 RID: 14739 RVA: 0x00055EB8 File Offset: 0x000540B8
	// (set) Token: 0x06003992 RID: 14738 RVA: 0x00055E98 File Offset: 0x00054098
	public StringVector recipients
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.SendNotificationRequest_recipients_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SendNotificationRequest_recipients_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004D1 RID: 1233
	// (get) Token: 0x06003995 RID: 14741 RVA: 0x00055F10 File Offset: 0x00054110
	// (set) Token: 0x06003994 RID: 14740 RVA: 0x00055EF5 File Offset: 0x000540F5
	public string title
	{
		get
		{
			string result = MothershipApiPINVOKE.SendNotificationRequest_title_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SendNotificationRequest_title_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004D2 RID: 1234
	// (get) Token: 0x06003997 RID: 14743 RVA: 0x00055F45 File Offset: 0x00054145
	// (set) Token: 0x06003996 RID: 14742 RVA: 0x00055F2A File Offset: 0x0005412A
	public string body
	{
		get
		{
			string result = MothershipApiPINVOKE.SendNotificationRequest_body_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.SendNotificationRequest_body_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003998 RID: 14744 RVA: 0x00055F5F File Offset: 0x0005415F
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.SendNotificationRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003999 RID: 14745 RVA: 0x00055F7F File Offset: 0x0005417F
	public SendNotificationRequest() : this(MothershipApiPINVOKE.new_SendNotificationRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004CC RID: 1228
	private HandleRef swigCPtr;
}
