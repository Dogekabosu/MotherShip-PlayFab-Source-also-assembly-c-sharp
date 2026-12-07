using System;
using System.Runtime.InteropServices;

// Token: 0x020002B1 RID: 689
public class UpdateTrackTriggerRequest : MothershipRequest
{
	// Token: 0x060041C6 RID: 16838 RVA: 0x0006C8FC File Offset: 0x0006AAFC
	internal UpdateTrackTriggerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTrackTriggerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060041C7 RID: 16839 RVA: 0x0006C918 File Offset: 0x0006AB18
	internal static HandleRef getCPtr(UpdateTrackTriggerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060041C8 RID: 16840 RVA: 0x0006C92F File Offset: 0x0006AB2F
	internal static HandleRef swigRelease(UpdateTrackTriggerRequest obj)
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

	// Token: 0x060041C9 RID: 16841 RVA: 0x0006C968 File Offset: 0x0006AB68
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTrackTriggerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060041CA RID: 16842 RVA: 0x0006C9E8 File Offset: 0x0006ABE8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateTrackTriggerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000616 RID: 1558
	// (get) Token: 0x060041CC RID: 16844 RVA: 0x0006CA23 File Offset: 0x0006AC23
	// (set) Token: 0x060041CB RID: 16843 RVA: 0x0006CA08 File Offset: 0x0006AC08
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000617 RID: 1559
	// (get) Token: 0x060041CE RID: 16846 RVA: 0x0006CA58 File Offset: 0x0006AC58
	// (set) Token: 0x060041CD RID: 16845 RVA: 0x0006CA3D File Offset: 0x0006AC3D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000618 RID: 1560
	// (get) Token: 0x060041D0 RID: 16848 RVA: 0x0006CA8D File Offset: 0x0006AC8D
	// (set) Token: 0x060041CF RID: 16847 RVA: 0x0006CA72 File Offset: 0x0006AC72
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000619 RID: 1561
	// (get) Token: 0x060041D2 RID: 16850 RVA: 0x0006CAC2 File Offset: 0x0006ACC2
	// (set) Token: 0x060041D1 RID: 16849 RVA: 0x0006CAA7 File Offset: 0x0006ACA7
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700061A RID: 1562
	// (get) Token: 0x060041D4 RID: 16852 RVA: 0x0006CAF7 File Offset: 0x0006ACF7
	// (set) Token: 0x060041D3 RID: 16851 RVA: 0x0006CADC File Offset: 0x0006ACDC
	public string transactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_transactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_transactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700061B RID: 1563
	// (get) Token: 0x060041D6 RID: 16854 RVA: 0x0006CB2C File Offset: 0x0006AD2C
	// (set) Token: 0x060041D5 RID: 16853 RVA: 0x0006CB11 File Offset: 0x0006AD11
	public string triggerId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_triggerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_triggerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700061C RID: 1564
	// (get) Token: 0x060041D8 RID: 16856 RVA: 0x0006CB61 File Offset: 0x0006AD61
	// (set) Token: 0x060041D7 RID: 16855 RVA: 0x0006CB46 File Offset: 0x0006AD46
	public int progressionAmount
	{
		get
		{
			int result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_progressionAmount_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_progressionAmount_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700061D RID: 1565
	// (get) Token: 0x060041DA RID: 16858 RVA: 0x0006CB96 File Offset: 0x0006AD96
	// (set) Token: 0x060041D9 RID: 16857 RVA: 0x0006CB7B File Offset: 0x0006AD7B
	public string prerequisiteEntitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackTriggerRequest_prerequisiteEntitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackTriggerRequest_prerequisiteEntitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060041DB RID: 16859 RVA: 0x0006CBB0 File Offset: 0x0006ADB0
	public UpdateTrackTriggerRequest() : this(MothershipApiPINVOKE.new_UpdateTrackTriggerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005F4 RID: 1524
	private HandleRef swigCPtr;
}
