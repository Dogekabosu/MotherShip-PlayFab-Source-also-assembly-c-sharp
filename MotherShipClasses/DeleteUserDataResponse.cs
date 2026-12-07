using System;
using System.Runtime.InteropServices;

// Token: 0x020000A0 RID: 160
public class DeleteUserDataResponse : MothershipUserDataShort
{
	// Token: 0x06000795 RID: 1941 RVA: 0x00018A28 File Offset: 0x00016C28
	internal DeleteUserDataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x00018A44 File Offset: 0x00016C44
	internal static HandleRef getCPtr(DeleteUserDataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x00018A5B File Offset: 0x00016C5B
	internal static HandleRef swigRelease(DeleteUserDataResponse obj)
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

	// Token: 0x06000798 RID: 1944 RVA: 0x00018A94 File Offset: 0x00016C94
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x00018B14 File Offset: 0x00016D14
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.DeleteUserDataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x00018B30 File Offset: 0x00016D30
	public static DeleteUserDataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.DeleteUserDataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		DeleteUserDataResponse result = (intPtr == IntPtr.Zero) ? null : new DeleteUserDataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x0600079C RID: 1948 RVA: 0x00018B88 File Offset: 0x00016D88
	// (set) Token: 0x0600079B RID: 1947 RVA: 0x00018B6D File Offset: 0x00016D6D
	public bool success
	{
		get
		{
			bool result = MothershipApiPINVOKE.DeleteUserDataResponse_success_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataResponse_success_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00018BA2 File Offset: 0x00016DA2
	public DeleteUserDataResponse() : this(MothershipApiPINVOKE.new_DeleteUserDataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000182 RID: 386
	private HandleRef swigCPtr;
}
