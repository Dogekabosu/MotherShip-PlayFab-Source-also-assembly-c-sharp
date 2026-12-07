using System;
using System.Runtime.InteropServices;

// Token: 0x02000058 RID: 88
public class CreateProgressionTreeBindingsRequest : MothershipRequest
{
	// Token: 0x0600049E RID: 1182 RVA: 0x0000F53C File Offset: 0x0000D73C
	internal CreateProgressionTreeBindingsRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x0000F558 File Offset: 0x0000D758
	internal static HandleRef getCPtr(CreateProgressionTreeBindingsRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x0000F56F File Offset: 0x0000D76F
	internal static HandleRef swigRelease(CreateProgressionTreeBindingsRequest obj)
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

	// Token: 0x060004A1 RID: 1185 RVA: 0x0000F5A8 File Offset: 0x0000D7A8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateProgressionTreeBindingsRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0000F628 File Offset: 0x0000D828
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0000F663 File Offset: 0x0000D863
	// (set) Token: 0x060004A3 RID: 1187 RVA: 0x0000F648 File Offset: 0x0000D848
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0000F698 File Offset: 0x0000D898
	// (set) Token: 0x060004A5 RID: 1189 RVA: 0x0000F67D File Offset: 0x0000D87D
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0000F6CD File Offset: 0x0000D8CD
	// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0000F6B2 File Offset: 0x0000D8B2
	public string deploymentId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_deploymentId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_deploymentId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x060004AA RID: 1194 RVA: 0x0000F702 File Offset: 0x0000D902
	// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0000F6E7 File Offset: 0x0000D8E7
	public string treeId
	{
		get
		{
			string result = MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_treeId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_treeId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000F737 File Offset: 0x0000D937
	// (set) Token: 0x060004AB RID: 1195 RVA: 0x0000F71C File Offset: 0x0000D91C
	public bool visible
	{
		get
		{
			bool result = MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_visible_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.CreateProgressionTreeBindingsRequest_visible_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x0000F751 File Offset: 0x0000D951
	public CreateProgressionTreeBindingsRequest() : this(MothershipApiPINVOKE.new_CreateProgressionTreeBindingsRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000E5 RID: 229
	private HandleRef swigCPtr;
}
