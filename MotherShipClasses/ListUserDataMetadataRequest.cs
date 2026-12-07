using System;
using System.Runtime.InteropServices;

// Token: 0x02000166 RID: 358
public class ListUserDataMetadataRequest : MothershipRequest
{
	// Token: 0x06001100 RID: 4352 RVA: 0x000351B0 File Offset: 0x000333B0
	internal ListUserDataMetadataRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataMetadataRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x000351CC File Offset: 0x000333CC
	internal static HandleRef getCPtr(ListUserDataMetadataRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x000351E3 File Offset: 0x000333E3
	internal static HandleRef swigRelease(ListUserDataMetadataRequest obj)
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

	// Token: 0x06001103 RID: 4355 RVA: 0x0003521C File Offset: 0x0003341C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataMetadataRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0003529C File Offset: 0x0003349C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListUserDataMetadataRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06001106 RID: 4358 RVA: 0x000352D7 File Offset: 0x000334D7
	// (set) Token: 0x06001105 RID: 4357 RVA: 0x000352BC File Offset: 0x000334BC
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUserDataMetadataRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUserDataMetadataRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06001108 RID: 4360 RVA: 0x0003530C File Offset: 0x0003350C
	// (set) Token: 0x06001107 RID: 4359 RVA: 0x000352F1 File Offset: 0x000334F1
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ListUserDataMetadataRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListUserDataMetadataRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x00035326 File Offset: 0x00033526
	public ListUserDataMetadataRequest() : this(MothershipApiPINVOKE.new_ListUserDataMetadataRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400033F RID: 831
	private HandleRef swigCPtr;
}
