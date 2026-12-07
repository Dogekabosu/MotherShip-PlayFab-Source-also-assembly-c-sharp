using System;
using System.Runtime.InteropServices;

// Token: 0x02000184 RID: 388
public class MothershipAnalyticsEvent : IDisposable
{
	// Token: 0x060012BA RID: 4794 RVA: 0x0003995F File Offset: 0x00037B5F
	internal MothershipAnalyticsEvent(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x0003997B File Offset: 0x00037B7B
	internal static HandleRef getCPtr(MothershipAnalyticsEvent obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x00039992 File Offset: 0x00037B92
	internal static HandleRef swigRelease(MothershipAnalyticsEvent obj)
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

	// Token: 0x060012BD RID: 4797 RVA: 0x000399CC File Offset: 0x00037BCC
	~MothershipAnalyticsEvent()
	{
		this.Dispose(false);
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x000399FC File Offset: 0x00037BFC
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x00039A0C File Offset: 0x00037C0C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipAnalyticsEvent(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x060012C1 RID: 4801 RVA: 0x00039A9F File Offset: 0x00037C9F
	// (set) Token: 0x060012C0 RID: 4800 RVA: 0x00039A84 File Offset: 0x00037C84
	public string event_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAnalyticsEvent_event_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsEvent_event_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x060012C3 RID: 4803 RVA: 0x00039AD4 File Offset: 0x00037CD4
	// (set) Token: 0x060012C2 RID: 4802 RVA: 0x00039AB9 File Offset: 0x00037CB9
	public string body
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAnalyticsEvent_body_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsEvent_body_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x060012C5 RID: 4805 RVA: 0x00039B09 File Offset: 0x00037D09
	// (set) Token: 0x060012C4 RID: 4804 RVA: 0x00039AEE File Offset: 0x00037CEE
	public string custom_tags
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAnalyticsEvent_custom_tags_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsEvent_custom_tags_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x060012C7 RID: 4807 RVA: 0x00039B3E File Offset: 0x00037D3E
	// (set) Token: 0x060012C6 RID: 4806 RVA: 0x00039B23 File Offset: 0x00037D23
	public string event_timestamp
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAnalyticsEvent_event_timestamp_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsEvent_event_timestamp_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x060012C9 RID: 4809 RVA: 0x00039B73 File Offset: 0x00037D73
	// (set) Token: 0x060012C8 RID: 4808 RVA: 0x00039B58 File Offset: 0x00037D58
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipAnalyticsEvent_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipAnalyticsEvent_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x00039B8D File Offset: 0x00037D8D
	public MothershipAnalyticsEvent() : this(MothershipApiPINVOKE.new_MothershipAnalyticsEvent(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000385 RID: 901
	private HandleRef swigCPtr;

	// Token: 0x04000386 RID: 902
	protected bool swigCMemOwn;
}
