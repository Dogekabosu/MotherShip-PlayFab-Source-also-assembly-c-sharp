using System;
using System.Runtime.InteropServices;

// Token: 0x020001CD RID: 461
public class MothershipWebSocketResponse : IDisposable
{
	// Token: 0x06003409 RID: 13321 RVA: 0x000479E2 File Offset: 0x00045BE2
	internal MothershipWebSocketResponse(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600340A RID: 13322 RVA: 0x000479FE File Offset: 0x00045BFE
	internal static HandleRef getCPtr(MothershipWebSocketResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600340B RID: 13323 RVA: 0x00047A15 File Offset: 0x00045C15
	internal static HandleRef swigRelease(MothershipWebSocketResponse obj)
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

	// Token: 0x0600340C RID: 13324 RVA: 0x00047A4C File Offset: 0x00045C4C
	~MothershipWebSocketResponse()
	{
		this.Dispose(false);
	}

	// Token: 0x0600340D RID: 13325 RVA: 0x00047A7C File Offset: 0x00045C7C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600340E RID: 13326 RVA: 0x00047A8C File Offset: 0x00045C8C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipWebSocketResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x06003410 RID: 13328 RVA: 0x00047B1F File Offset: 0x00045D1F
	// (set) Token: 0x0600340F RID: 13327 RVA: 0x00047B04 File Offset: 0x00045D04
	public MothershipWebSocketEvents Event
	{
		get
		{
			MothershipWebSocketEvents result = (MothershipWebSocketEvents)MothershipApiPINVOKE.MothershipWebSocketResponse_Event_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWebSocketResponse_Event_set(this.swigCPtr, (int)value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x06003412 RID: 13330 RVA: 0x00047B54 File Offset: 0x00045D54
	// (set) Token: 0x06003411 RID: 13329 RVA: 0x00047B39 File Offset: 0x00045D39
	public string Message
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipWebSocketResponse_Message_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWebSocketResponse_Message_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x06003414 RID: 13332 RVA: 0x00047B90 File Offset: 0x00045D90
	// (set) Token: 0x06003413 RID: 13331 RVA: 0x00047B6E File Offset: 0x00045D6E
	public SWIGTYPE_p_void cbData
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipWebSocketResponse_cbData_get(this.swigCPtr);
			SWIGTYPE_p_void result = (intPtr == IntPtr.Zero) ? null : new SWIGTYPE_p_void(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWebSocketResponse_cbData_set(this.swigCPtr, SWIGTYPE_p_void.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003415 RID: 13333 RVA: 0x00047BCD File Offset: 0x00045DCD
	public MothershipWebSocketResponse() : this(MothershipApiPINVOKE.new_MothershipWebSocketResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400041E RID: 1054
	private HandleRef swigCPtr;

	// Token: 0x0400041F RID: 1055
	protected bool swigCMemOwn;
}
