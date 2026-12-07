using System;
using System.Runtime.InteropServices;

// Token: 0x02000047 RID: 71
public class CreateEnvironmentResponse : MothershipResponse
{
	// Token: 0x060003AD RID: 941 RVA: 0x0000CA3E File Offset: 0x0000AC3E
	internal CreateEnvironmentResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEnvironmentResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060003AE RID: 942 RVA: 0x0000CA5A File Offset: 0x0000AC5A
	internal static HandleRef getCPtr(CreateEnvironmentResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060003AF RID: 943 RVA: 0x0000CA71 File Offset: 0x0000AC71
	internal static HandleRef swigRelease(CreateEnvironmentResponse obj)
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

	// Token: 0x060003B0 RID: 944 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEnvironmentResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x0000CB28 File Offset: 0x0000AD28
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.CreateEnvironmentResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x0000CB44 File Offset: 0x0000AD44
	public static CreateEnvironmentResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.CreateEnvironmentResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		CreateEnvironmentResponse result = (intPtr == IntPtr.Zero) ? null : new CreateEnvironmentResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
	// (set) Token: 0x060003B3 RID: 947 RVA: 0x0000CB81 File Offset: 0x0000AD81
	public MothershipTitleEnvironment env
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateEnvironmentResponse_env_get(this.swigCPtr);
			MothershipTitleEnvironment result = (intPtr == IntPtr.Zero) ? null : new MothershipTitleEnvironment(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateEnvironmentResponse_env_set(this.swigCPtr, MothershipTitleEnvironment.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x0000CBE1 File Offset: 0x0000ADE1
	public CreateEnvironmentResponse() : this(MothershipApiPINVOKE.new_CreateEnvironmentResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000A0 RID: 160
	private HandleRef swigCPtr;
}
