using System;
using System.Runtime.InteropServices;

// Token: 0x02000046 RID: 70
public class CreateEnvironmentRequest : MothershipRequest
{
	// Token: 0x060003A1 RID: 929 RVA: 0x0000C877 File Offset: 0x0000AA77
	internal CreateEnvironmentRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEnvironmentRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x0000C893 File Offset: 0x0000AA93
	internal static HandleRef getCPtr(CreateEnvironmentRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x0000C8AA File Offset: 0x0000AAAA
	internal static HandleRef swigRelease(CreateEnvironmentRequest obj)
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

	// Token: 0x060003A4 RID: 932 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEnvironmentRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x0000C964 File Offset: 0x0000AB64
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateEnvironmentRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060003A7 RID: 935 RVA: 0x0000C99F File Offset: 0x0000AB9F
	// (set) Token: 0x060003A6 RID: 934 RVA: 0x0000C984 File Offset: 0x0000AB84
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEnvironmentRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEnvironmentRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000C9D4 File Offset: 0x0000ABD4
	// (set) Token: 0x060003A8 RID: 936 RVA: 0x0000C9B9 File Offset: 0x0000ABB9
	public string envName
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEnvironmentRequest_envName_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEnvironmentRequest_envName_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x060003AB RID: 939 RVA: 0x0000CA09 File Offset: 0x0000AC09
	// (set) Token: 0x060003AA RID: 938 RVA: 0x0000C9EE File Offset: 0x0000ABEE
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateEnvironmentRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEnvironmentRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060003AC RID: 940 RVA: 0x0000CA23 File Offset: 0x0000AC23
	public CreateEnvironmentRequest() : this(MothershipApiPINVOKE.new_CreateEnvironmentRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400009F RID: 159
	private HandleRef swigCPtr;
}
