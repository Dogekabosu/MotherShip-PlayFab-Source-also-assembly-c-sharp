using System;
using System.Runtime.InteropServices;

// Token: 0x02000208 RID: 520
public class RequestJoinGameSessionClientResponse : MothershipResponse
{
	// Token: 0x0600390D RID: 14605 RVA: 0x000542E8 File Offset: 0x000524E8
	internal RequestJoinGameSessionClientResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600390E RID: 14606 RVA: 0x00054304 File Offset: 0x00052504
	internal static HandleRef getCPtr(RequestJoinGameSessionClientResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600390F RID: 14607 RVA: 0x0005431B File Offset: 0x0005251B
	internal static HandleRef swigRelease(RequestJoinGameSessionClientResponse obj)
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

	// Token: 0x06003910 RID: 14608 RVA: 0x00054354 File Offset: 0x00052554
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RequestJoinGameSessionClientResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003911 RID: 14609 RVA: 0x000543D4 File Offset: 0x000525D4
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003912 RID: 14610 RVA: 0x000543F0 File Offset: 0x000525F0
	public static RequestJoinGameSessionClientResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		RequestJoinGameSessionClientResponse result = (intPtr == IntPtr.Zero) ? null : new RequestJoinGameSessionClientResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x06003914 RID: 14612 RVA: 0x00054448 File Offset: 0x00052648
	// (set) Token: 0x06003913 RID: 14611 RVA: 0x0005442D File Offset: 0x0005262D
	public string Id
	{
		get
		{
			string result = MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_Id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_Id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x06003916 RID: 14614 RVA: 0x0005447D File Offset: 0x0005267D
	// (set) Token: 0x06003915 RID: 14613 RVA: 0x00054462 File Offset: 0x00052662
	public string Ip
	{
		get
		{
			string result = MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_Ip_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_Ip_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x06003918 RID: 14616 RVA: 0x000544B2 File Offset: 0x000526B2
	// (set) Token: 0x06003917 RID: 14615 RVA: 0x00054497 File Offset: 0x00052697
	public int Port
	{
		get
		{
			int result = MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_Port_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RequestJoinGameSessionClientResponse_Port_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003919 RID: 14617 RVA: 0x000544CC File Offset: 0x000526CC
	public RequestJoinGameSessionClientResponse() : this(MothershipApiPINVOKE.new_RequestJoinGameSessionClientResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004AC RID: 1196
	private HandleRef swigCPtr;
}
