using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000124 RID: 292
public class ListDeploymentsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000DAB RID: 3499 RVA: 0x0002B10C File Offset: 0x0002930C
	internal ListDeploymentsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListDeploymentsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x0002B128 File Offset: 0x00029328
	internal static HandleRef getCPtr(ListDeploymentsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x0002B13F File Offset: 0x0002933F
	internal static HandleRef swigRelease(ListDeploymentsCompleteDelegateWrapper obj)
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

	// Token: 0x06000DAE RID: 3502 RVA: 0x0002B178 File Offset: 0x00029378
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListDeploymentsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x0002B1F8 File Offset: 0x000293F8
	public ListDeploymentsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListDeploymentsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x0002B219 File Offset: 0x00029419
	private void SwigDirectorConnect()
	{
		ListDeploymentsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListDeploymentsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListDeploymentsCompleteDelegateWrapper.SwigDelegateListDeploymentsCompleteDelegateWrapper_0(ListDeploymentsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListDeploymentsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x0002B258 File Offset: 0x00029458
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListDeploymentsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x0002B325 File Offset: 0x00029525
	[MonoPInvokeCallback(typeof(ListDeploymentsCompleteDelegateWrapper.SwigDelegateListDeploymentsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListDeploymentsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002AE RID: 686
	private HandleRef swigCPtr;

	// Token: 0x040002AF RID: 687
	protected static ListDeploymentsCompleteDelegateWrapper selfInstance;

	// Token: 0x040002B0 RID: 688
	private ListDeploymentsCompleteDelegateWrapper.SwigDelegateListDeploymentsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002B1 RID: 689
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000365 RID: 869
	// (Invoke) Token: 0x060046A0 RID: 18080
	public delegate void SwigDelegateListDeploymentsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
