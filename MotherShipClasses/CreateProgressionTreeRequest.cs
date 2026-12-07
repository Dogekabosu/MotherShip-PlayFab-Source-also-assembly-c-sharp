using System;
using System.Runtime.InteropServices;

// Token: 0x0200005C RID: 92
public class CreateProgressionTreeRequest : MothershipRequest
{
	// Token: 0x060004CE RID: 1230 RVA: 0x0000FE98 File Offset: 0x0000E098
	internal CreateProgressionTreeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
	internal static HandleRef getCPtr(CreateProgressionTreeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0000FECB File Offset: 0x0000E0CB
	internal static HandleRef swigRelease(CreateProgressionTreeRequest obj)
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

	// Token: 0x060004D1 RID: 1233 RVA: 0x0000FF04 File Offset: 0x0000E104
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x0000FF84 File Offset: 0x0000E184
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateProgressionTreeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0000FFBF File Offset: 0x0000E1BF
	// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0000FFA4 File Offset: 0x0000E1A4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0000FFF4 File Offset: 0x0000E1F4
	// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0000FFD9 File Offset: 0x0000E1D9
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00010029 File Offset: 0x0000E229
	// (set) Token: 0x060004D7 RID: 1239 RVA: 0x0001000E File Offset: 0x0000E20E
	public string name
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeRequest_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeRequest_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x00010043 File Offset: 0x0000E243
	public CreateProgressionTreeRequest() : this(MothershipApiPINVOKE.new_CreateProgressionTreeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000EF RID: 239
	private HandleRef swigCPtr;
}
