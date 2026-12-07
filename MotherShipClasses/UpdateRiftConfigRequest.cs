using System;
using System.Runtime.InteropServices;

// Token: 0x020002A6 RID: 678
public class UpdateRiftConfigRequest : MothershipRequest
{
	// Token: 0x06004152 RID: 16722 RVA: 0x0006B1F8 File Offset: 0x000693F8
	internal UpdateRiftConfigRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateRiftConfigRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x0006B214 File Offset: 0x00069414
	internal static HandleRef getCPtr(UpdateRiftConfigRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004154 RID: 16724 RVA: 0x0006B22B File Offset: 0x0006942B
	internal static HandleRef swigRelease(UpdateRiftConfigRequest obj)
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

	// Token: 0x06004155 RID: 16725 RVA: 0x0006B264 File Offset: 0x00069464
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateRiftConfigRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004156 RID: 16726 RVA: 0x0006B2E4 File Offset: 0x000694E4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateRiftConfigRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000605 RID: 1541
	// (get) Token: 0x06004158 RID: 16728 RVA: 0x0006B31F File Offset: 0x0006951F
	// (set) Token: 0x06004157 RID: 16727 RVA: 0x0006B304 File Offset: 0x00069504
	public bool enabled
	{
		get
		{
			bool result = MothershipApiPINVOKE.UpdateRiftConfigRequest_enabled_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateRiftConfigRequest_enabled_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x0600415A RID: 16730 RVA: 0x0006B354 File Offset: 0x00069554
	// (set) Token: 0x06004159 RID: 16729 RVA: 0x0006B339 File Offset: 0x00069539
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateRiftConfigRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateRiftConfigRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000607 RID: 1543
	// (get) Token: 0x0600415C RID: 16732 RVA: 0x0006B389 File Offset: 0x00069589
	// (set) Token: 0x0600415B RID: 16731 RVA: 0x0006B36E File Offset: 0x0006956E
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateRiftConfigRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateRiftConfigRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000608 RID: 1544
	// (get) Token: 0x0600415E RID: 16734 RVA: 0x0006B3BE File Offset: 0x000695BE
	// (set) Token: 0x0600415D RID: 16733 RVA: 0x0006B3A3 File Offset: 0x000695A3
	public string appId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateRiftConfigRequest_appId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateRiftConfigRequest_appId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000609 RID: 1545
	// (get) Token: 0x06004160 RID: 16736 RVA: 0x0006B3F3 File Offset: 0x000695F3
	// (set) Token: 0x0600415F RID: 16735 RVA: 0x0006B3D8 File Offset: 0x000695D8
	public string appSecret
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateRiftConfigRequest_appSecret_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateRiftConfigRequest_appSecret_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004161 RID: 16737 RVA: 0x0006B40D File Offset: 0x0006960D
	public UpdateRiftConfigRequest() : this(MothershipApiPINVOKE.new_UpdateRiftConfigRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005DD RID: 1501
	private HandleRef swigCPtr;
}
