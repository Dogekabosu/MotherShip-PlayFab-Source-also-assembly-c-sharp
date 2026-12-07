using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000B9 RID: 185
public class GetDeploymentCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060008C0 RID: 2240 RVA: 0x0001BF82 File Offset: 0x0001A182
	internal GetDeploymentCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetDeploymentCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x0001BF9E File Offset: 0x0001A19E
	internal static HandleRef getCPtr(GetDeploymentCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x0001BFB5 File Offset: 0x0001A1B5
	internal static HandleRef swigRelease(GetDeploymentCompleteDelegateWrapper obj)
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

	// Token: 0x060008C3 RID: 2243 RVA: 0x0001BFEC File Offset: 0x0001A1EC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetDeploymentCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0001C06C File Offset: 0x0001A26C
	public GetDeploymentCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_GetDeploymentCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0001C08D File Offset: 0x0001A28D
	private void SwigDirectorConnect()
	{
		GetDeploymentCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetDeploymentCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetDeploymentCompleteDelegateWrapper.SwigDelegateGetDeploymentCompleteDelegateWrapper_0(GetDeploymentCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetDeploymentCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0001C0CC File Offset: 0x0001A2CC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetDeploymentCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0001C199 File Offset: 0x0001A399
	[MonoPInvokeCallback(typeof(GetDeploymentCompleteDelegateWrapper.SwigDelegateGetDeploymentCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetDeploymentCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040001BD RID: 445
	private HandleRef swigCPtr;

	// Token: 0x040001BE RID: 446
	protected static GetDeploymentCompleteDelegateWrapper selfInstance;

	// Token: 0x040001BF RID: 447
	private GetDeploymentCompleteDelegateWrapper.SwigDelegateGetDeploymentCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040001C0 RID: 448
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200033B RID: 827
	// (Invoke) Token: 0x060045EE RID: 17902
	public delegate void SwigDelegateGetDeploymentCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
