using System;
using System.Runtime.InteropServices;

// Token: 0x02000135 RID: 309
public class ListGameSessionsClientRequest : MothershipRequest
{
	// Token: 0x06000EC9 RID: 3785 RVA: 0x0002E128 File Offset: 0x0002C328
	internal ListGameSessionsClientRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsClientRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x0002E144 File Offset: 0x0002C344
	internal static HandleRef getCPtr(ListGameSessionsClientRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x0002E15B File Offset: 0x0002C35B
	internal static HandleRef swigRelease(ListGameSessionsClientRequest obj)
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

	// Token: 0x06000ECC RID: 3788 RVA: 0x0002E194 File Offset: 0x0002C394
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsClientRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0002E22F File Offset: 0x0002C42F
	// (set) Token: 0x06000ECD RID: 3789 RVA: 0x0002E214 File Offset: 0x0002C414
	public int page_size
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsClientRequest_page_size_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientRequest_page_size_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x0002E264 File Offset: 0x0002C464
	// (set) Token: 0x06000ECF RID: 3791 RVA: 0x0002E249 File Offset: 0x0002C449
	public int page_offset
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsClientRequest_page_offset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientRequest_page_offset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0002E299 File Offset: 0x0002C499
	// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x0002E27E File Offset: 0x0002C47E
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsClientRequest_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientRequest_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0002E2CE File Offset: 0x0002C4CE
	// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x0002E2B3 File Offset: 0x0002C4B3
	public string partition
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsClientRequest_partition_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientRequest_partition_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0002E303 File Offset: 0x0002C503
	// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x0002E2E8 File Offset: 0x0002C4E8
	public int min_empty_slots
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsClientRequest_min_empty_slots_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientRequest_min_empty_slots_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0002E338 File Offset: 0x0002C538
	// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0002E31D File Offset: 0x0002C51D
	public int max_empty_slots
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsClientRequest_max_empty_slots_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientRequest_max_empty_slots_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x06000EDA RID: 3802 RVA: 0x0002E36D File Offset: 0x0002C56D
	// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x0002E352 File Offset: 0x0002C552
	public string session_name_search
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsClientRequest_session_name_search_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsClientRequest_session_name_search_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x0002E387 File Offset: 0x0002C587
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListGameSessionsClientRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x0002E3A7 File Offset: 0x0002C5A7
	public ListGameSessionsClientRequest() : this(MothershipApiPINVOKE.new_ListGameSessionsClientRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002CB RID: 715
	private HandleRef swigCPtr;
}
