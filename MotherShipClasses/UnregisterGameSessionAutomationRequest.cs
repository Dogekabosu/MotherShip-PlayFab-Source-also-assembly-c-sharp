using System;
using System.Runtime.InteropServices;

// Token: 0x02000272 RID: 626
public class UnregisterGameSessionAutomationRequest : MothershipRequest
{
	// Token: 0x06003F30 RID: 16176 RVA: 0x000647A1 File Offset: 0x000629A1
	internal UnregisterGameSessionAutomationRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F31 RID: 16177 RVA: 0x000647BD File Offset: 0x000629BD
	internal static HandleRef getCPtr(UnregisterGameSessionAutomationRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F32 RID: 16178 RVA: 0x000647D4 File Offset: 0x000629D4
	internal static HandleRef swigRelease(UnregisterGameSessionAutomationRequest obj)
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

	// Token: 0x06003F33 RID: 16179 RVA: 0x0006480C File Offset: 0x00062A0C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnregisterGameSessionAutomationRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170005B3 RID: 1459
	// (get) Token: 0x06003F35 RID: 16181 RVA: 0x000648A7 File Offset: 0x00062AA7
	// (set) Token: 0x06003F34 RID: 16180 RVA: 0x0006488C File Offset: 0x00062A8C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005B4 RID: 1460
	// (get) Token: 0x06003F37 RID: 16183 RVA: 0x000648DC File Offset: 0x00062ADC
	// (set) Token: 0x06003F36 RID: 16182 RVA: 0x000648C1 File Offset: 0x00062AC1
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005B5 RID: 1461
	// (get) Token: 0x06003F39 RID: 16185 RVA: 0x00064911 File Offset: 0x00062B11
	// (set) Token: 0x06003F38 RID: 16184 RVA: 0x000648F6 File Offset: 0x00062AF6
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F3A RID: 16186 RVA: 0x0006492B File Offset: 0x00062B2B
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UnregisterGameSessionAutomationRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003F3B RID: 16187 RVA: 0x0006494B File Offset: 0x00062B4B
	public UnregisterGameSessionAutomationRequest() : this(MothershipApiPINVOKE.new_UnregisterGameSessionAutomationRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000576 RID: 1398
	private HandleRef swigCPtr;
}
