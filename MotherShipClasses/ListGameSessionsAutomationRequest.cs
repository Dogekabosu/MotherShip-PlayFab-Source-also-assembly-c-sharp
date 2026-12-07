using System;
using System.Runtime.InteropServices;

// Token: 0x02000133 RID: 307
public class ListGameSessionsAutomationRequest : MothershipRequest
{
	// Token: 0x06000EA8 RID: 3752 RVA: 0x0002DC63 File Offset: 0x0002BE63
	internal ListGameSessionsAutomationRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsAutomationRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x0002DC7F File Offset: 0x0002BE7F
	internal static HandleRef getCPtr(ListGameSessionsAutomationRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x0002DC96 File Offset: 0x0002BE96
	internal static HandleRef swigRelease(ListGameSessionsAutomationRequest obj)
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

	// Token: 0x06000EAB RID: 3755 RVA: 0x0002DCD0 File Offset: 0x0002BED0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsAutomationRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000EAD RID: 3757 RVA: 0x0002DD6B File Offset: 0x0002BF6B
	// (set) Token: 0x06000EAC RID: 3756 RVA: 0x0002DD50 File Offset: 0x0002BF50
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0002DDA0 File Offset: 0x0002BFA0
	// (set) Token: 0x06000EAE RID: 3758 RVA: 0x0002DD85 File Offset: 0x0002BF85
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x0002DDD5 File Offset: 0x0002BFD5
	// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x0002DDBA File Offset: 0x0002BFBA
	public int page_size
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_page_size_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_page_size_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x0002DE0A File Offset: 0x0002C00A
	// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x0002DDEF File Offset: 0x0002BFEF
	public int page_offset
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_page_offset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_page_offset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0002DE3F File Offset: 0x0002C03F
	// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x0002DE24 File Offset: 0x0002C024
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0002DE74 File Offset: 0x0002C074
	// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x0002DE59 File Offset: 0x0002C059
	public string partition
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_partition_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_partition_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0002DEA9 File Offset: 0x0002C0A9
	// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x0002DE8E File Offset: 0x0002C08E
	public int min_empty_slots
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_min_empty_slots_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_min_empty_slots_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x06000EBB RID: 3771 RVA: 0x0002DEDE File Offset: 0x0002C0DE
	// (set) Token: 0x06000EBA RID: 3770 RVA: 0x0002DEC3 File Offset: 0x0002C0C3
	public int max_empty_slots
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_max_empty_slots_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_max_empty_slots_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0002DF13 File Offset: 0x0002C113
	// (set) Token: 0x06000EBC RID: 3772 RVA: 0x0002DEF8 File Offset: 0x0002C0F8
	public string session_name_search
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsAutomationRequest_session_name_search_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsAutomationRequest_session_name_search_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0002DF2D File Offset: 0x0002C12D
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListGameSessionsAutomationRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x0002DF4D File Offset: 0x0002C14D
	public ListGameSessionsAutomationRequest() : this(MothershipApiPINVOKE.new_ListGameSessionsAutomationRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002C9 RID: 713
	private HandleRef swigCPtr;
}
