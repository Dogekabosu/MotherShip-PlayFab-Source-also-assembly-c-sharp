using System;
using System.Runtime.InteropServices;

// Token: 0x02000149 RID: 329
public class ListOffersDisplayRequest : MothershipRequest
{
	// Token: 0x06000F9C RID: 3996 RVA: 0x00030C90 File Offset: 0x0002EE90
	internal ListOffersDisplayRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListOffersDisplayRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x00030CAC File Offset: 0x0002EEAC
	internal static HandleRef getCPtr(ListOffersDisplayRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00030CC3 File Offset: 0x0002EEC3
	internal static HandleRef swigRelease(ListOffersDisplayRequest obj)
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

	// Token: 0x06000F9F RID: 3999 RVA: 0x00030CFC File Offset: 0x0002EEFC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListOffersDisplayRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00030D7C File Offset: 0x0002EF7C
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListOffersDisplayRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x00030DB7 File Offset: 0x0002EFB7
	// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x00030D9C File Offset: 0x0002EF9C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListOffersDisplayRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOffersDisplayRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00030DEC File Offset: 0x0002EFEC
	// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x00030DD1 File Offset: 0x0002EFD1
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListOffersDisplayRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListOffersDisplayRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x00030E06 File Offset: 0x0002F006
	public ListOffersDisplayRequest() : this(MothershipApiPINVOKE.new_ListOffersDisplayRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002FC RID: 764
	private HandleRef swigCPtr;
}
