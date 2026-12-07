using System;
using System.Runtime.InteropServices;

// Token: 0x020002AF RID: 687
public class UpdateTrackLevelRequest : MothershipRequest
{
	// Token: 0x060041AB RID: 16811 RVA: 0x0006C414 File Offset: 0x0006A614
	internal UpdateTrackLevelRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTrackLevelRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060041AC RID: 16812 RVA: 0x0006C430 File Offset: 0x0006A630
	internal static HandleRef getCPtr(UpdateTrackLevelRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060041AD RID: 16813 RVA: 0x0006C447 File Offset: 0x0006A647
	internal static HandleRef swigRelease(UpdateTrackLevelRequest obj)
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

	// Token: 0x060041AE RID: 16814 RVA: 0x0006C480 File Offset: 0x0006A680
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTrackLevelRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060041AF RID: 16815 RVA: 0x0006C500 File Offset: 0x0006A700
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateTrackLevelRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000610 RID: 1552
	// (get) Token: 0x060041B1 RID: 16817 RVA: 0x0006C53B File Offset: 0x0006A73B
	// (set) Token: 0x060041B0 RID: 16816 RVA: 0x0006C520 File Offset: 0x0006A720
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackLevelRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackLevelRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000611 RID: 1553
	// (get) Token: 0x060041B3 RID: 16819 RVA: 0x0006C570 File Offset: 0x0006A770
	// (set) Token: 0x060041B2 RID: 16818 RVA: 0x0006C555 File Offset: 0x0006A755
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackLevelRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackLevelRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000612 RID: 1554
	// (get) Token: 0x060041B5 RID: 16821 RVA: 0x0006C5A5 File Offset: 0x0006A7A5
	// (set) Token: 0x060041B4 RID: 16820 RVA: 0x0006C58A File Offset: 0x0006A78A
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackLevelRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackLevelRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000613 RID: 1555
	// (get) Token: 0x060041B7 RID: 16823 RVA: 0x0006C5DA File Offset: 0x0006A7DA
	// (set) Token: 0x060041B6 RID: 16822 RVA: 0x0006C5BF File Offset: 0x0006A7BF
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackLevelRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackLevelRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000614 RID: 1556
	// (get) Token: 0x060041B9 RID: 16825 RVA: 0x0006C60F File Offset: 0x0006A80F
	// (set) Token: 0x060041B8 RID: 16824 RVA: 0x0006C5F4 File Offset: 0x0006A7F4
	public string levelId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateTrackLevelRequest_levelId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackLevelRequest_levelId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000615 RID: 1557
	// (get) Token: 0x060041BB RID: 16827 RVA: 0x0006C644 File Offset: 0x0006A844
	// (set) Token: 0x060041BA RID: 16826 RVA: 0x0006C629 File Offset: 0x0006A829
	public int progressionAmount
	{
		get
		{
			int result = MothershipApiPINVOKE.UpdateTrackLevelRequest_progressionAmount_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateTrackLevelRequest_progressionAmount_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060041BC RID: 16828 RVA: 0x0006C65E File Offset: 0x0006A85E
	public UpdateTrackLevelRequest() : this(MothershipApiPINVOKE.new_UpdateTrackLevelRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005EF RID: 1519
	private HandleRef swigCPtr;
}
