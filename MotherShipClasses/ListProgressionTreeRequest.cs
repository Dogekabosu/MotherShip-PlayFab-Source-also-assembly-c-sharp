using System;
using System.Runtime.InteropServices;

// Token: 0x02000152 RID: 338
public class ListProgressionTreeRequest : MothershipRequest
{
	// Token: 0x06000FF7 RID: 4087 RVA: 0x00031E5E File Offset: 0x0003005E
	internal ListProgressionTreeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTreeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x00031E7A File Offset: 0x0003007A
	internal static HandleRef getCPtr(ListProgressionTreeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x00031E91 File Offset: 0x00030091
	internal static HandleRef swigRelease(ListProgressionTreeRequest obj)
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

	// Token: 0x06000FFA RID: 4090 RVA: 0x00031EC8 File Offset: 0x000300C8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTreeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x00031F48 File Offset: 0x00030148
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.ListProgressionTreeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06000FFD RID: 4093 RVA: 0x00031F83 File Offset: 0x00030183
	// (set) Token: 0x06000FFC RID: 4092 RVA: 0x00031F68 File Offset: 0x00030168
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTreeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTreeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x06000FFF RID: 4095 RVA: 0x00031FB8 File Offset: 0x000301B8
	// (set) Token: 0x06000FFE RID: 4094 RVA: 0x00031F9D File Offset: 0x0003019D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.ListProgressionTreeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTreeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x00031FD2 File Offset: 0x000301D2
	public ListProgressionTreeRequest() : this(MothershipApiPINVOKE.new_ListProgressionTreeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000310 RID: 784
	private HandleRef swigCPtr;
}
