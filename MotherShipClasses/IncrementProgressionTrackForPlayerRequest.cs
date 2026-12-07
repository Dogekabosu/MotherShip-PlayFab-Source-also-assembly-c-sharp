using System;
using System.Runtime.InteropServices;

// Token: 0x0200010C RID: 268
public class IncrementProgressionTrackForPlayerRequest : MothershipRequest
{
	// Token: 0x06000C47 RID: 3143 RVA: 0x00027534 File Offset: 0x00025734
	internal IncrementProgressionTrackForPlayerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x00027550 File Offset: 0x00025750
	internal static HandleRef getCPtr(IncrementProgressionTrackForPlayerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x00027567 File Offset: 0x00025767
	internal static HandleRef swigRelease(IncrementProgressionTrackForPlayerRequest obj)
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

	// Token: 0x06000C4A RID: 3146 RVA: 0x000275A0 File Offset: 0x000257A0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_IncrementProgressionTrackForPlayerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C4B RID: 3147 RVA: 0x00027620 File Offset: 0x00025820
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x06000C4D RID: 3149 RVA: 0x0002765B File Offset: 0x0002585B
	// (set) Token: 0x06000C4C RID: 3148 RVA: 0x00027640 File Offset: 0x00025840
	public int AdditionalProgress
	{
		get
		{
			int result = MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_AdditionalProgress_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_AdditionalProgress_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00027690 File Offset: 0x00025890
	// (set) Token: 0x06000C4E RID: 3150 RVA: 0x00027675 File Offset: 0x00025875
	public string PlayerId
	{
		get
		{
			string result = MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_PlayerId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_PlayerId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x06000C51 RID: 3153 RVA: 0x000276C5 File Offset: 0x000258C5
	// (set) Token: 0x06000C50 RID: 3152 RVA: 0x000276AA File Offset: 0x000258AA
	public string TrackId
	{
		get
		{
			string result = MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_TrackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_TrackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x06000C53 RID: 3155 RVA: 0x000276FA File Offset: 0x000258FA
	// (set) Token: 0x06000C52 RID: 3154 RVA: 0x000276DF File Offset: 0x000258DF
	public string TitleId
	{
		get
		{
			string result = MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_TitleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_TitleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x06000C55 RID: 3157 RVA: 0x0002772F File Offset: 0x0002592F
	// (set) Token: 0x06000C54 RID: 3156 RVA: 0x00027714 File Offset: 0x00025914
	public string EnvId
	{
		get
		{
			string result = MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_EnvId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.IncrementProgressionTrackForPlayerRequest_EnvId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x00027749 File Offset: 0x00025949
	public IncrementProgressionTrackForPlayerRequest() : this(MothershipApiPINVOKE.new_IncrementProgressionTrackForPlayerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400027A RID: 634
	private HandleRef swigCPtr;
}
