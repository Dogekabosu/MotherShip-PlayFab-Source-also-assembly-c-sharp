using System;
using System.Runtime.InteropServices;

// Token: 0x0200013B RID: 315
public class ListGameSessionsServerRequest : MothershipRequest
{
	// Token: 0x06000F08 RID: 3848 RVA: 0x0002EE53 File Offset: 0x0002D053
	internal ListGameSessionsServerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsServerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x0002EE6F File Offset: 0x0002D06F
	internal static HandleRef getCPtr(ListGameSessionsServerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x0002EE86 File Offset: 0x0002D086
	internal static HandleRef swigRelease(ListGameSessionsServerRequest obj)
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

	// Token: 0x06000F0B RID: 3851 RVA: 0x0002EEC0 File Offset: 0x0002D0C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsServerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0002EF5B File Offset: 0x0002D15B
	// (set) Token: 0x06000F0C RID: 3852 RVA: 0x0002EF40 File Offset: 0x0002D140
	public int page_size
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsServerRequest_page_size_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerRequest_page_size_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0002EF90 File Offset: 0x0002D190
	// (set) Token: 0x06000F0E RID: 3854 RVA: 0x0002EF75 File Offset: 0x0002D175
	public int page_offset
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsServerRequest_page_offset_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerRequest_page_offset_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0002EFC5 File Offset: 0x0002D1C5
	// (set) Token: 0x06000F10 RID: 3856 RVA: 0x0002EFAA File Offset: 0x0002D1AA
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsServerRequest_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerRequest_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0002EFFA File Offset: 0x0002D1FA
	// (set) Token: 0x06000F12 RID: 3858 RVA: 0x0002EFDF File Offset: 0x0002D1DF
	public string partition
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsServerRequest_partition_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerRequest_partition_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000F15 RID: 3861 RVA: 0x0002F02F File Offset: 0x0002D22F
	// (set) Token: 0x06000F14 RID: 3860 RVA: 0x0002F014 File Offset: 0x0002D214
	public int min_empty_slots
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsServerRequest_min_empty_slots_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerRequest_min_empty_slots_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000F17 RID: 3863 RVA: 0x0002F064 File Offset: 0x0002D264
	// (set) Token: 0x06000F16 RID: 3862 RVA: 0x0002F049 File Offset: 0x0002D249
	public int max_empty_slots
	{
		get
		{
			int result = MothershipApiPINVOKE.ListGameSessionsServerRequest_max_empty_slots_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerRequest_max_empty_slots_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0002F099 File Offset: 0x0002D299
	// (set) Token: 0x06000F18 RID: 3864 RVA: 0x0002F07E File Offset: 0x0002D27E
	public string session_name_search
	{
		get
		{
			string result = MothershipApiPINVOKE.ListGameSessionsServerRequest_session_name_search_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListGameSessionsServerRequest_session_name_search_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x0002F0B3 File Offset: 0x0002D2B3
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListGameSessionsServerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x0002F0D3 File Offset: 0x0002D2D3
	public ListGameSessionsServerRequest() : this(MothershipApiPINVOKE.new_ListGameSessionsServerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002DA RID: 730
	private HandleRef swigCPtr;
}
