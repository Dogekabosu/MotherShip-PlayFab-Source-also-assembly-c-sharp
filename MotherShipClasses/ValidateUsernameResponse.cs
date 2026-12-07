using System;
using System.Runtime.InteropServices;

// Token: 0x020002CA RID: 714
public class ValidateUsernameResponse : MothershipResponse
{
	// Token: 0x060043EF RID: 17391 RVA: 0x00072100 File Offset: 0x00070300
	internal ValidateUsernameResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ValidateUsernameResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060043F0 RID: 17392 RVA: 0x0007211C File Offset: 0x0007031C
	internal static HandleRef getCPtr(ValidateUsernameResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060043F1 RID: 17393 RVA: 0x00072133 File Offset: 0x00070333
	internal static HandleRef swigRelease(ValidateUsernameResponse obj)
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

	// Token: 0x060043F2 RID: 17394 RVA: 0x0007216C File Offset: 0x0007036C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ValidateUsernameResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000672 RID: 1650
	// (get) Token: 0x060043F4 RID: 17396 RVA: 0x00072207 File Offset: 0x00070407
	// (set) Token: 0x060043F3 RID: 17395 RVA: 0x000721EC File Offset: 0x000703EC
	public string username
	{
		get
		{
			string result = MothershipApiPINVOKE.ValidateUsernameResponse_username_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ValidateUsernameResponse_username_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000673 RID: 1651
	// (get) Token: 0x060043F6 RID: 17398 RVA: 0x0007223C File Offset: 0x0007043C
	// (set) Token: 0x060043F5 RID: 17397 RVA: 0x00072221 File Offset: 0x00070421
	public string user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ValidateUsernameResponse_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ValidateUsernameResponse_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000674 RID: 1652
	// (get) Token: 0x060043F8 RID: 17400 RVA: 0x00072278 File Offset: 0x00070478
	// (set) Token: 0x060043F7 RID: 17399 RVA: 0x00072256 File Offset: 0x00070456
	public StringVector recent_flagged_usernames
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ValidateUsernameResponse_recent_flagged_usernames_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ValidateUsernameResponse_recent_flagged_usernames_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060043F9 RID: 17401 RVA: 0x000722B5 File Offset: 0x000704B5
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ValidateUsernameResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043FA RID: 17402 RVA: 0x000722D0 File Offset: 0x000704D0
	public static ValidateUsernameResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ValidateUsernameResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ValidateUsernameResponse result = (intPtr == IntPtr.Zero) ? null : new ValidateUsernameResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060043FB RID: 17403 RVA: 0x0007230D File Offset: 0x0007050D
	public ValidateUsernameResponse() : this(MothershipApiPINVOKE.new_ValidateUsernameResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000620 RID: 1568
	private HandleRef swigCPtr;
}
