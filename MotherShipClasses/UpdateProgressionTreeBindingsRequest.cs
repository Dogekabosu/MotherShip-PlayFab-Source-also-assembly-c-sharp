using System;
using System.Runtime.InteropServices;

// Token: 0x0200029C RID: 668
public class UpdateProgressionTreeBindingsRequest : MothershipRequest
{
	// Token: 0x060040E0 RID: 16608 RVA: 0x00069C2C File Offset: 0x00067E2C
	internal UpdateProgressionTreeBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060040E1 RID: 16609 RVA: 0x00069C48 File Offset: 0x00067E48
	internal static HandleRef getCPtr(UpdateProgressionTreeBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060040E2 RID: 16610 RVA: 0x00069C5F File Offset: 0x00067E5F
	internal static HandleRef swigRelease(UpdateProgressionTreeBindingsRequest obj)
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

	// Token: 0x060040E3 RID: 16611 RVA: 0x00069C98 File Offset: 0x00067E98
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateProgressionTreeBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060040E4 RID: 16612 RVA: 0x00069D18 File Offset: 0x00067F18
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005F1 RID: 1521
	// (get) Token: 0x060040E6 RID: 16614 RVA: 0x00069D53 File Offset: 0x00067F53
	// (set) Token: 0x060040E5 RID: 16613 RVA: 0x00069D38 File Offset: 0x00067F38
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F2 RID: 1522
	// (get) Token: 0x060040E8 RID: 16616 RVA: 0x00069D88 File Offset: 0x00067F88
	// (set) Token: 0x060040E7 RID: 16615 RVA: 0x00069D6D File Offset: 0x00067F6D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F3 RID: 1523
	// (get) Token: 0x060040EA RID: 16618 RVA: 0x00069DBD File Offset: 0x00067FBD
	// (set) Token: 0x060040E9 RID: 16617 RVA: 0x00069DA2 File Offset: 0x00067FA2
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F4 RID: 1524
	// (get) Token: 0x060040EC RID: 16620 RVA: 0x00069DF2 File Offset: 0x00067FF2
	// (set) Token: 0x060040EB RID: 16619 RVA: 0x00069DD7 File Offset: 0x00067FD7
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F5 RID: 1525
	// (get) Token: 0x060040EE RID: 16622 RVA: 0x00069E27 File Offset: 0x00068027
	// (set) Token: 0x060040ED RID: 16621 RVA: 0x00069E0C File Offset: 0x0006800C
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005F6 RID: 1526
	// (get) Token: 0x060040F0 RID: 16624 RVA: 0x00069E5C File Offset: 0x0006805C
	// (set) Token: 0x060040EF RID: 16623 RVA: 0x00069E41 File Offset: 0x00068041
	public bool visible
	{
		get
		{
			bool result = MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_visible_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateProgressionTreeBindingsRequest_visible_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060040F1 RID: 16625 RVA: 0x00069E76 File Offset: 0x00068076
	public UpdateProgressionTreeBindingsRequest() : this(MothershipApiPINVOKE.new_UpdateProgressionTreeBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005C7 RID: 1479
	private HandleRef swigCPtr;
}
