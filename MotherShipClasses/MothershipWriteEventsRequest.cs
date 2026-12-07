using System;
using System.Runtime.InteropServices;

// Token: 0x020001CE RID: 462
public class MothershipWriteEventsRequest : MothershipRequestShared
{
	// Token: 0x06003416 RID: 13334 RVA: 0x00047BE8 File Offset: 0x00045DE8
	internal MothershipWriteEventsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipWriteEventsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003417 RID: 13335 RVA: 0x00047C04 File Offset: 0x00045E04
	internal static HandleRef getCPtr(MothershipWriteEventsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003418 RID: 13336 RVA: 0x00047C1B File Offset: 0x00045E1B
	internal static HandleRef swigRelease(MothershipWriteEventsRequest obj)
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

	// Token: 0x06003419 RID: 13337 RVA: 0x00047C54 File Offset: 0x00045E54
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipWriteEventsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600341A RID: 13338 RVA: 0x00047CD4 File Offset: 0x00045ED4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipWriteEventsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x0600341C RID: 13340 RVA: 0x00047D0F File Offset: 0x00045F0F
	// (set) Token: 0x0600341B RID: 13339 RVA: 0x00047CF4 File Offset: 0x00045EF4
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipWriteEventsRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWriteEventsRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x0600341E RID: 13342 RVA: 0x00047D44 File Offset: 0x00045F44
	// (set) Token: 0x0600341D RID: 13341 RVA: 0x00047D29 File Offset: 0x00045F29
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipWriteEventsRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWriteEventsRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06003420 RID: 13344 RVA: 0x00047D79 File Offset: 0x00045F79
	// (set) Token: 0x0600341F RID: 13343 RVA: 0x00047D5E File Offset: 0x00045F5E
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipWriteEventsRequest_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWriteEventsRequest_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06003422 RID: 13346 RVA: 0x00047DB4 File Offset: 0x00045FB4
	// (set) Token: 0x06003421 RID: 13345 RVA: 0x00047D93 File Offset: 0x00045F93
	public AnalyticsRequestVector events
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipWriteEventsRequest_events_get(this.swigCPtr);
			AnalyticsRequestVector result = (intPtr == IntPtr.Zero) ? null : new AnalyticsRequestVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipWriteEventsRequest_events_set(this.swigCPtr, AnalyticsRequestVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003423 RID: 13347 RVA: 0x00047DF1 File Offset: 0x00045FF1
	public MothershipWriteEventsRequest() : this(MothershipApiPINVOKE.new_MothershipWriteEventsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000420 RID: 1056
	private HandleRef swigCPtr;
}
