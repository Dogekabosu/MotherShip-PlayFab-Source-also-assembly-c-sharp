using System;
using System.Runtime.InteropServices;

// Token: 0x02000156 RID: 342
public class ListReportsRequest : MothershipRequest
{
	// Token: 0x0600101D RID: 4125 RVA: 0x000326C0 File Offset: 0x000308C0
	internal ListReportsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListReportsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x000326DC File Offset: 0x000308DC
	internal static HandleRef getCPtr(ListReportsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x000326F3 File Offset: 0x000308F3
	internal static HandleRef swigRelease(ListReportsRequest obj)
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

	// Token: 0x06001020 RID: 4128 RVA: 0x0003272C File Offset: 0x0003092C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListReportsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x000327AC File Offset: 0x000309AC
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListReportsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06001023 RID: 4131 RVA: 0x000327E7 File Offset: 0x000309E7
	// (set) Token: 0x06001022 RID: 4130 RVA: 0x000327CC File Offset: 0x000309CC
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListReportsRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListReportsRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06001025 RID: 4133 RVA: 0x0003281C File Offset: 0x00030A1C
	// (set) Token: 0x06001024 RID: 4132 RVA: 0x00032801 File Offset: 0x00030A01
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListReportsRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListReportsRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06001027 RID: 4135 RVA: 0x00032858 File Offset: 0x00030A58
	// (set) Token: 0x06001026 RID: 4134 RVA: 0x00032836 File Offset: 0x00030A36
	public StringVector reports_by
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListReportsRequest_reports_by_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListReportsRequest_reports_by_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06001029 RID: 4137 RVA: 0x000328B8 File Offset: 0x00030AB8
	// (set) Token: 0x06001028 RID: 4136 RVA: 0x00032895 File Offset: 0x00030A95
	public StringVector reports_against
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListReportsRequest_reports_against_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListReportsRequest_reports_against_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x0600102B RID: 4139 RVA: 0x00032910 File Offset: 0x00030B10
	// (set) Token: 0x0600102A RID: 4138 RVA: 0x000328F5 File Offset: 0x00030AF5
	public int category
	{
		get
		{
			int result = MothershipApiPINVOKE.ListReportsRequest_category_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListReportsRequest_category_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x0003292A File Offset: 0x00030B2A
	public ListReportsRequest() : this(MothershipApiPINVOKE.new_ListReportsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400031B RID: 795
	private HandleRef swigCPtr;
}
