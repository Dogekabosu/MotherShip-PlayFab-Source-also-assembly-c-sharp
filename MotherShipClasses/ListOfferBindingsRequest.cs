using System;
using System.Runtime.InteropServices;

// Token: 0x02000143 RID: 323
public class ListOfferBindingsRequest : MothershipRequest
{
	// Token: 0x06000F60 RID: 3936 RVA: 0x0003009C File Offset: 0x0002E29C
	internal ListOfferBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOfferBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x000300B8 File Offset: 0x0002E2B8
	internal static HandleRef getCPtr(ListOfferBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x000300CF File Offset: 0x0002E2CF
	internal static HandleRef swigRelease(ListOfferBindingsRequest obj)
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

	// Token: 0x06000F63 RID: 3939 RVA: 0x00030108 File Offset: 0x0002E308
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOfferBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x00030188 File Offset: 0x0002E388
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListOfferBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000F66 RID: 3942 RVA: 0x000301C3 File Offset: 0x0002E3C3
	// (set) Token: 0x06000F65 RID: 3941 RVA: 0x000301A8 File Offset: 0x0002E3A8
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListOfferBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOfferBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06000F68 RID: 3944 RVA: 0x000301F8 File Offset: 0x0002E3F8
	// (set) Token: 0x06000F67 RID: 3943 RVA: 0x000301DD File Offset: 0x0002E3DD
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListOfferBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOfferBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06000F6A RID: 3946 RVA: 0x0003022D File Offset: 0x0002E42D
	// (set) Token: 0x06000F69 RID: 3945 RVA: 0x00030212 File Offset: 0x0002E412
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListOfferBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOfferBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x00030247 File Offset: 0x0002E447
	public ListOfferBindingsRequest() : this(MothershipApiPINVOKE.new_ListOfferBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002EE RID: 750
	private HandleRef swigCPtr;
}
