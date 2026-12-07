using System;
using System.Runtime.InteropServices;

// Token: 0x0200029A RID: 666
public class UpdateProgressionTrackRequest : MothershipRequest
{
	// Token: 0x060040C7 RID: 16583 RVA: 0x00069778 File Offset: 0x00067978
	internal UpdateProgressionTrackRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTrackRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040C8 RID: 16584 RVA: 0x00069794 File Offset: 0x00067994
	internal static HandleRef getCPtr(UpdateProgressionTrackRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040C9 RID: 16585 RVA: 0x000697AB File Offset: 0x000679AB
	internal static HandleRef swigRelease(UpdateProgressionTrackRequest obj)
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

	// Token: 0x060040CA RID: 16586 RVA: 0x000697E4 File Offset: 0x000679E4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTrackRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040CB RID: 16587 RVA: 0x00069864 File Offset: 0x00067A64
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateProgressionTrackRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005EC RID: 1516
	// (get) Token: 0x060040CD RID: 16589 RVA: 0x0006989F File Offset: 0x00067A9F
	// (set) Token: 0x060040CC RID: 16588 RVA: 0x00069884 File Offset: 0x00067A84
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005ED RID: 1517
	// (get) Token: 0x060040CF RID: 16591 RVA: 0x000698D4 File Offset: 0x00067AD4
	// (set) Token: 0x060040CE RID: 16590 RVA: 0x000698B9 File Offset: 0x00067AB9
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005EE RID: 1518
	// (get) Token: 0x060040D1 RID: 16593 RVA: 0x00069909 File Offset: 0x00067B09
	// (set) Token: 0x060040D0 RID: 16592 RVA: 0x000698EE File Offset: 0x00067AEE
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005EF RID: 1519
	// (get) Token: 0x060040D3 RID: 16595 RVA: 0x0006993E File Offset: 0x00067B3E
	// (set) Token: 0x060040D2 RID: 16594 RVA: 0x00069923 File Offset: 0x00067B23
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTrackRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F0 RID: 1520
	// (get) Token: 0x060040D5 RID: 16597 RVA: 0x00069973 File Offset: 0x00067B73
	// (set) Token: 0x060040D4 RID: 16596 RVA: 0x00069958 File Offset: 0x00067B58
	public int maximum
	{
		get
		{
			int result = MothershipApiPINVOKE.UpdateProgressionTrackRequest_maximum_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTrackRequest_maximum_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060040D6 RID: 16598 RVA: 0x0006998D File Offset: 0x00067B8D
	public UpdateProgressionTrackRequest() : this(MothershipApiPINVOKE.new_UpdateProgressionTrackRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005C2 RID: 1474
	private HandleRef swigCPtr;
}
