using System;
using System.Runtime.InteropServices;

// Token: 0x02000032 RID: 50
public class ClientGetPermissionsResponse : MothershipResponse
{
	// Token: 0x060002A5 RID: 677 RVA: 0x00009A47 File Offset: 0x00007C47
	internal ClientGetPermissionsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ClientGetPermissionsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00009A63 File Offset: 0x00007C63
	internal static HandleRef getCPtr(ClientGetPermissionsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00009A7A File Offset: 0x00007C7A
	internal static HandleRef swigRelease(ClientGetPermissionsResponse obj)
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

	// Token: 0x060002A8 RID: 680 RVA: 0x00009AB4 File Offset: 0x00007CB4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ClientGetPermissionsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00009B34 File Offset: 0x00007D34
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ClientGetPermissionsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060002AA RID: 682 RVA: 0x00009B50 File Offset: 0x00007D50
	public static ClientGetPermissionsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ClientGetPermissionsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ClientGetPermissionsResponse result = (intPtr == IntPtr.Zero) ? null : new ClientGetPermissionsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060002AC RID: 684 RVA: 0x00009BB0 File Offset: 0x00007DB0
	// (set) Token: 0x060002AB RID: 683 RVA: 0x00009B8D File Offset: 0x00007D8D
	public StringVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ClientGetPermissionsResponse_Results_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ClientGetPermissionsResponse_Results_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x060002AE RID: 686 RVA: 0x00009C08 File Offset: 0x00007E08
	// (set) Token: 0x060002AD RID: 685 RVA: 0x00009BED File Offset: 0x00007DED
	public string Warnings
	{
		get
		{
			string result = MothershipApiPINVOKE.ClientGetPermissionsResponse_Warnings_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ClientGetPermissionsResponse_Warnings_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060002AF RID: 687 RVA: 0x00009C22 File Offset: 0x00007E22
	public ClientGetPermissionsResponse() : this(MothershipApiPINVOKE.new_ClientGetPermissionsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000077 RID: 119
	private HandleRef swigCPtr;
}
