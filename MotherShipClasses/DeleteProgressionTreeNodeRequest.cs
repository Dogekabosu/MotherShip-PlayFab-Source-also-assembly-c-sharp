using System;
using System.Runtime.InteropServices;

// Token: 0x0200008B RID: 139
public class DeleteProgressionTreeNodeRequest : MothershipRequest
{
	// Token: 0x060006BE RID: 1726 RVA: 0x00015FC4 File Offset: 0x000141C4
	internal DeleteProgressionTreeNodeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x00015FE0 File Offset: 0x000141E0
	internal static HandleRef getCPtr(DeleteProgressionTreeNodeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x00015FF7 File Offset: 0x000141F7
	internal static HandleRef swigRelease(DeleteProgressionTreeNodeRequest obj)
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

	// Token: 0x060006C1 RID: 1729 RVA: 0x00016030 File Offset: 0x00014230
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteProgressionTreeNodeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x000160B0 File Offset: 0x000142B0
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x060006C4 RID: 1732 RVA: 0x000160EB File Offset: 0x000142EB
	// (set) Token: 0x060006C3 RID: 1731 RVA: 0x000160D0 File Offset: 0x000142D0
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00016120 File Offset: 0x00014320
	// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00016105 File Offset: 0x00014305
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00016155 File Offset: 0x00014355
	// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0001613A File Offset: 0x0001433A
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060006CA RID: 1738 RVA: 0x0001618A File Offset: 0x0001438A
	// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0001616F File Offset: 0x0001436F
	public string nodeId
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_nodeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteProgressionTreeNodeRequest_nodeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x000161A4 File Offset: 0x000143A4
	public DeleteProgressionTreeNodeRequest() : this(MothershipApiPINVOKE.new_DeleteProgressionTreeNodeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000155 RID: 341
	private HandleRef swigCPtr;
}
