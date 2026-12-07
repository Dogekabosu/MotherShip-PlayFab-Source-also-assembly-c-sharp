using System;
using System.Runtime.InteropServices;

// Token: 0x020001D6 RID: 470
public class NotificationsMessageResponse : MothershipWebSocketMessage
{
	// Token: 0x060034BA RID: 13498 RVA: 0x00049722 File Offset: 0x00047922
	internal NotificationsMessageResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.NotificationsMessageResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060034BB RID: 13499 RVA: 0x0004973E File Offset: 0x0004793E
	internal static HandleRef getCPtr(NotificationsMessageResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060034BC RID: 13500 RVA: 0x00049755 File Offset: 0x00047955
	internal static HandleRef swigRelease(NotificationsMessageResponse obj)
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

	// Token: 0x060034BD RID: 13501 RVA: 0x0004978C File Offset: 0x0004798C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_NotificationsMessageResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x060034BF RID: 13503 RVA: 0x00049827 File Offset: 0x00047A27
	// (set) Token: 0x060034BE RID: 13502 RVA: 0x0004980C File Offset: 0x00047A0C
	public string Title
	{
		get
		{
			string result = MothershipApiPINVOKE.NotificationsMessageResponse_Title_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.NotificationsMessageResponse_Title_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x060034C1 RID: 13505 RVA: 0x0004985C File Offset: 0x00047A5C
	// (set) Token: 0x060034C0 RID: 13504 RVA: 0x00049841 File Offset: 0x00047A41
	public string Body
	{
		get
		{
			string result = MothershipApiPINVOKE.NotificationsMessageResponse_Body_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.NotificationsMessageResponse_Body_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000406 RID: 1030
	// (get) Token: 0x060034C3 RID: 13507 RVA: 0x00049891 File Offset: 0x00047A91
	// (set) Token: 0x060034C2 RID: 13506 RVA: 0x00049876 File Offset: 0x00047A76
	public string RecipientId
	{
		get
		{
			string result = MothershipApiPINVOKE.NotificationsMessageResponse_RecipientId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.NotificationsMessageResponse_RecipientId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060034C4 RID: 13508 RVA: 0x000498AB File Offset: 0x00047AAB
	public override bool ParseFromMessageString(string message)
	{
		bool result = MothershipApiPINVOKE.NotificationsMessageResponse_ParseFromMessageString(this.swigCPtr, message);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060034C5 RID: 13509 RVA: 0x000498C8 File Offset: 0x00047AC8
	public static NotificationsMessageResponse FromWebSocketMessage(MothershipWebSocketMessage response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.NotificationsMessageResponse_FromWebSocketMessage(MothershipWebSocketMessage.getCPtr(response));
		NotificationsMessageResponse result = (intPtr == IntPtr.Zero) ? null : new NotificationsMessageResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060034C6 RID: 13510 RVA: 0x00049905 File Offset: 0x00047B05
	public NotificationsMessageResponse() : this(MothershipApiPINVOKE.new_NotificationsMessageResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000434 RID: 1076
	private HandleRef swigCPtr;
}
