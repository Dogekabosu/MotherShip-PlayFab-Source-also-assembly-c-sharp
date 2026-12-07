using System;
using System.Runtime.InteropServices;

// Token: 0x0200006D RID: 109
public class CreateTitleRequest : MothershipRequest
{
	// Token: 0x06000570 RID: 1392 RVA: 0x00011F4B File Offset: 0x0001014B
	internal CreateTitleRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTitleRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000571 RID: 1393 RVA: 0x00011F67 File Offset: 0x00010167
	internal static HandleRef getCPtr(CreateTitleRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x00011F7E File Offset: 0x0001017E
	internal static HandleRef swigRelease(CreateTitleRequest obj)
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

	// Token: 0x06000573 RID: 1395 RVA: 0x00011FB8 File Offset: 0x000101B8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTitleRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00012038 File Offset: 0x00010238
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateTitleRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000576 RID: 1398 RVA: 0x00012073 File Offset: 0x00010273
	// (set) Token: 0x06000575 RID: 1397 RVA: 0x00012058 File Offset: 0x00010258
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTitleRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTitleRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000578 RID: 1400 RVA: 0x000120A8 File Offset: 0x000102A8
	// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001208D File Offset: 0x0001028D
	public string title_name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTitleRequest_title_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTitleRequest_title_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x000120C2 File Offset: 0x000102C2
	public CreateTitleRequest() : this(MothershipApiPINVOKE.new_CreateTitleRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000112 RID: 274
	private HandleRef swigCPtr;
}
