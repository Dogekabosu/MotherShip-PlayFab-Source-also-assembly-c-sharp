using System;
using System.Runtime.InteropServices;

// Token: 0x02000140 RID: 320
public class ListMothershipTitleDataRequest : MothershipRequestShared
{
	// Token: 0x06000F40 RID: 3904 RVA: 0x0002FA38 File Offset: 0x0002DC38
	internal ListMothershipTitleDataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListMothershipTitleDataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x0002FA54 File Offset: 0x0002DC54
	internal static HandleRef getCPtr(ListMothershipTitleDataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x0002FA6B File Offset: 0x0002DC6B
	internal static HandleRef swigRelease(ListMothershipTitleDataRequest obj)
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

	// Token: 0x06000F43 RID: 3907 RVA: 0x0002FAA4 File Offset: 0x0002DCA4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListMothershipTitleDataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x0002FB24 File Offset: 0x0002DD24
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListMothershipTitleDataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0002FB5F File Offset: 0x0002DD5F
	// (set) Token: 0x06000F45 RID: 3909 RVA: 0x0002FB44 File Offset: 0x0002DD44
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListMothershipTitleDataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListMothershipTitleDataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06000F48 RID: 3912 RVA: 0x0002FB94 File Offset: 0x0002DD94
	// (set) Token: 0x06000F47 RID: 3911 RVA: 0x0002FB79 File Offset: 0x0002DD79
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListMothershipTitleDataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListMothershipTitleDataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0002FBC9 File Offset: 0x0002DDC9
	// (set) Token: 0x06000F49 RID: 3913 RVA: 0x0002FBAE File Offset: 0x0002DDAE
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListMothershipTitleDataRequest_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListMothershipTitleDataRequest_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000F4C RID: 3916 RVA: 0x0002FC04 File Offset: 0x0002DE04
	// (set) Token: 0x06000F4B RID: 3915 RVA: 0x0002FBE3 File Offset: 0x0002DDE3
	public StringVector keys
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListMothershipTitleDataRequest_keys_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListMothershipTitleDataRequest_keys_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x0002FC41 File Offset: 0x0002DE41
	public ListMothershipTitleDataRequest() : this(MothershipApiPINVOKE.new_ListMothershipTitleDataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002E8 RID: 744
	private HandleRef swigCPtr;
}
