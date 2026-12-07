using System;
using System.Runtime.InteropServices;

// Token: 0x02000190 RID: 400
public class MothershipConsumeConsumableRequest : MothershipRequest
{
	// Token: 0x06002FDF RID: 12255 RVA: 0x0003DE30 File Offset: 0x0003C030
	internal MothershipConsumeConsumableRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipConsumeConsumableRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002FE0 RID: 12256 RVA: 0x0003DE4C File Offset: 0x0003C04C
	internal static HandleRef getCPtr(MothershipConsumeConsumableRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002FE1 RID: 12257 RVA: 0x0003DE63 File Offset: 0x0003C063
	internal static HandleRef swigRelease(MothershipConsumeConsumableRequest obj)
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

	// Token: 0x06002FE2 RID: 12258 RVA: 0x0003DE9C File Offset: 0x0003C09C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipConsumeConsumableRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170002EB RID: 747
	// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x0003DF37 File Offset: 0x0003C137
	// (set) Token: 0x06002FE3 RID: 12259 RVA: 0x0003DF1C File Offset: 0x0003C11C
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipConsumeConsumableRequest_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipConsumeConsumableRequest_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x0003DF6C File Offset: 0x0003C16C
	// (set) Token: 0x06002FE5 RID: 12261 RVA: 0x0003DF51 File Offset: 0x0003C151
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipConsumeConsumableRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipConsumeConsumableRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x0003DFA1 File Offset: 0x0003C1A1
	// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x0003DF86 File Offset: 0x0003C186
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipConsumeConsumableRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipConsumeConsumableRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x06002FEA RID: 12266 RVA: 0x0003DFD6 File Offset: 0x0003C1D6
	// (set) Token: 0x06002FE9 RID: 12265 RVA: 0x0003DFBB File Offset: 0x0003C1BB
	public string EntitlementId
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipConsumeConsumableRequest_EntitlementId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipConsumeConsumableRequest_EntitlementId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x0003DFF0 File Offset: 0x0003C1F0
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipConsumeConsumableRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x0003E010 File Offset: 0x0003C210
	public MothershipConsumeConsumableRequest() : this(MothershipApiPINVOKE.new_MothershipConsumeConsumableRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000399 RID: 921
	private HandleRef swigCPtr;
}
