using System;
using System.Runtime.InteropServices;

// Token: 0x02000097 RID: 151
public class DeleteTrackTriggerRequest : MothershipRequest
{
	// Token: 0x06000735 RID: 1845 RVA: 0x00017714 File Offset: 0x00015914
	internal DeleteTrackTriggerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteTrackTriggerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x00017730 File Offset: 0x00015930
	internal static HandleRef getCPtr(DeleteTrackTriggerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x00017747 File Offset: 0x00015947
	internal static HandleRef swigRelease(DeleteTrackTriggerRequest obj)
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

	// Token: 0x06000738 RID: 1848 RVA: 0x00017780 File Offset: 0x00015980
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteTrackTriggerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x00017800 File Offset: 0x00015A00
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteTrackTriggerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001783B File Offset: 0x00015A3B
	// (set) Token: 0x0600073A RID: 1850 RVA: 0x00017820 File Offset: 0x00015A20
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackTriggerRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackTriggerRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x0600073D RID: 1853 RVA: 0x00017870 File Offset: 0x00015A70
	// (set) Token: 0x0600073C RID: 1852 RVA: 0x00017855 File Offset: 0x00015A55
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackTriggerRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackTriggerRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x0600073F RID: 1855 RVA: 0x000178A5 File Offset: 0x00015AA5
	// (set) Token: 0x0600073E RID: 1854 RVA: 0x0001788A File Offset: 0x00015A8A
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackTriggerRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackTriggerRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x06000741 RID: 1857 RVA: 0x000178DA File Offset: 0x00015ADA
	// (set) Token: 0x06000740 RID: 1856 RVA: 0x000178BF File Offset: 0x00015ABF
	public string triggerId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteTrackTriggerRequest_triggerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteTrackTriggerRequest_triggerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x000178F4 File Offset: 0x00015AF4
	public DeleteTrackTriggerRequest() : this(MothershipApiPINVOKE.new_DeleteTrackTriggerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400016D RID: 365
	private HandleRef swigCPtr;
}
