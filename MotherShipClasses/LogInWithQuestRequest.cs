using System;
using System.Runtime.InteropServices;

// Token: 0x02000178 RID: 376
public class LogInWithQuestRequest : LoginRequest
{
	// Token: 0x060011C8 RID: 4552 RVA: 0x00037554 File Offset: 0x00035754
	internal LogInWithQuestRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.LogInWithQuestRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x00037570 File Offset: 0x00035770
	internal static HandleRef getCPtr(LogInWithQuestRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x00037587 File Offset: 0x00035787
	internal static HandleRef swigRelease(LogInWithQuestRequest obj)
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

	// Token: 0x060011CB RID: 4555 RVA: 0x000375C0 File Offset: 0x000357C0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_LogInWithQuestRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x1700027D RID: 637
	// (get) Token: 0x060011CD RID: 4557 RVA: 0x0003765B File Offset: 0x0003585B
	// (set) Token: 0x060011CC RID: 4556 RVA: 0x00037640 File Offset: 0x00035840
	public string nonce
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithQuestRequest_nonce_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithQuestRequest_nonce_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700027E RID: 638
	// (get) Token: 0x060011CF RID: 4559 RVA: 0x00037690 File Offset: 0x00035890
	// (set) Token: 0x060011CE RID: 4558 RVA: 0x00037675 File Offset: 0x00035875
	public string userId
	{
		get
		{
			string result = MothershipApiPINVOKE.LogInWithQuestRequest_userId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.LogInWithQuestRequest_userId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x000376AA File Offset: 0x000358AA
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.LogInWithQuestRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x000376CA File Offset: 0x000358CA
	public LogInWithQuestRequest() : this(MothershipApiPINVOKE.new_LogInWithQuestRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400035D RID: 861
	private HandleRef swigCPtr;
}
