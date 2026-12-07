using System;
using System.Runtime.InteropServices;

// Token: 0x02000151 RID: 337
public class ListProgressionTreeBindingsRequest : MothershipRequest
{
	// Token: 0x06000FEB RID: 4075 RVA: 0x00031C98 File Offset: 0x0002FE98
	internal ListProgressionTreeBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00031CB4 File Offset: 0x0002FEB4
	internal static HandleRef getCPtr(ListProgressionTreeBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00031CCB File Offset: 0x0002FECB
	internal static HandleRef swigRelease(ListProgressionTreeBindingsRequest obj)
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

	// Token: 0x06000FEE RID: 4078 RVA: 0x00031D04 File Offset: 0x0002FF04
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTreeBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00031D84 File Offset: 0x0002FF84
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x00031DBF File Offset: 0x0002FFBF
	// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x00031DA4 File Offset: 0x0002FFA4
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00031DF4 File Offset: 0x0002FFF4
	// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x00031DD9 File Offset: 0x0002FFD9
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x00031E29 File Offset: 0x00030029
	// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x00031E0E File Offset: 0x0003000E
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTreeBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x00031E43 File Offset: 0x00030043
	public ListProgressionTreeBindingsRequest() : this(MothershipApiPINVOKE.new_ListProgressionTreeBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400030F RID: 783
	private HandleRef swigCPtr;
}
