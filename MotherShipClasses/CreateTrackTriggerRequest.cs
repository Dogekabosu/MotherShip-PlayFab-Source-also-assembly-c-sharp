using System;
using System.Runtime.InteropServices;

// Token: 0x02000072 RID: 114
public class CreateTrackTriggerRequest : MothershipRequest
{
	// Token: 0x060005A7 RID: 1447 RVA: 0x000129DC File Offset: 0x00010BDC
	internal CreateTrackTriggerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTrackTriggerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x000129F8 File Offset: 0x00010BF8
	internal static HandleRef getCPtr(CreateTrackTriggerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00012A0F File Offset: 0x00010C0F
	internal static HandleRef swigRelease(CreateTrackTriggerRequest obj)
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

	// Token: 0x060005AA RID: 1450 RVA: 0x00012A48 File Offset: 0x00010C48
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTrackTriggerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00012AC8 File Offset: 0x00010CC8
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateTrackTriggerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x060005AD RID: 1453 RVA: 0x00012B03 File Offset: 0x00010D03
	// (set) Token: 0x060005AC RID: 1452 RVA: 0x00012AE8 File Offset: 0x00010CE8
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackTriggerRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackTriggerRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x060005AF RID: 1455 RVA: 0x00012B38 File Offset: 0x00010D38
	// (set) Token: 0x060005AE RID: 1454 RVA: 0x00012B1D File Offset: 0x00010D1D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackTriggerRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackTriggerRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00012B6D File Offset: 0x00010D6D
	// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00012B52 File Offset: 0x00010D52
	public string trackId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackTriggerRequest_trackId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackTriggerRequest_trackId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00012BA2 File Offset: 0x00010DA2
	// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00012B87 File Offset: 0x00010D87
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackTriggerRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackTriggerRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00012BD7 File Offset: 0x00010DD7
	// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00012BBC File Offset: 0x00010DBC
	public string transactionId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackTriggerRequest_transactionId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackTriggerRequest_transactionId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00012C0C File Offset: 0x00010E0C
	// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00012BF1 File Offset: 0x00010DF1
	public int progressionAmount
	{
		get
		{
			int result = MothershipApiPINVOKE.CreateTrackTriggerRequest_progressionAmount_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackTriggerRequest_progressionAmount_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00012C41 File Offset: 0x00010E41
	// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00012C26 File Offset: 0x00010E26
	public string prerequisiteEntitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateTrackTriggerRequest_prerequisiteEntitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateTrackTriggerRequest_prerequisiteEntitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x00012C5B File Offset: 0x00010E5B
	public CreateTrackTriggerRequest() : this(MothershipApiPINVOKE.new_CreateTrackTriggerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400011D RID: 285
	private HandleRef swigCPtr;
}
