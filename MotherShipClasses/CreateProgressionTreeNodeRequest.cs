using System;
using System.Runtime.InteropServices;

// Token: 0x0200005B RID: 91
public class CreateProgressionTreeNodeRequest : MothershipRequest
{
	// Token: 0x060004C0 RID: 1216 RVA: 0x0000FC74 File Offset: 0x0000DE74
	internal CreateProgressionTreeNodeRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x0000FC90 File Offset: 0x0000DE90
	internal static HandleRef getCPtr(CreateProgressionTreeNodeRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0000FCA7 File Offset: 0x0000DEA7
	internal static HandleRef swigRelease(CreateProgressionTreeNodeRequest obj)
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

	// Token: 0x060004C3 RID: 1219 RVA: 0x0000FCE0 File Offset: 0x0000DEE0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeNodeRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x0000FD60 File Offset: 0x0000DF60
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0000FD9B File Offset: 0x0000DF9B
	// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0000FD80 File Offset: 0x0000DF80
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0000FDD0 File Offset: 0x0000DFD0
	// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0000FDB5 File Offset: 0x0000DFB5
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x060004CA RID: 1226 RVA: 0x0000FE05 File Offset: 0x0000E005
	// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0000FDEA File Offset: 0x0000DFEA
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x060004CC RID: 1228 RVA: 0x0000FE40 File Offset: 0x0000E040
	// (set) Token: 0x060004CB RID: 1227 RVA: 0x0000FE1F File Offset: 0x0000E01F
	public TreeNodeDefinition nodeDefinition
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_nodeDefinition_get(this.swigCPtr);
			TreeNodeDefinition result = (intPtr == IntPtr.Zero) ? null : new TreeNodeDefinition(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeNodeRequest_nodeDefinition_set(this.swigCPtr, TreeNodeDefinition.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0000FE7D File Offset: 0x0000E07D
	public CreateProgressionTreeNodeRequest() : this(MothershipApiPINVOKE.new_CreateProgressionTreeNodeRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000EE RID: 238
	private HandleRef swigCPtr;
}
