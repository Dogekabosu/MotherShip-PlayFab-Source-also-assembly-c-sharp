using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000279 RID: 633
public class UpdateDeploymentRequiredTagsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003F6F RID: 16239 RVA: 0x00065490 File Offset: 0x00063690
	internal UpdateDeploymentRequiredTagsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateDeploymentRequiredTagsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F70 RID: 16240 RVA: 0x000654AC File Offset: 0x000636AC
	internal static HandleRef getCPtr(UpdateDeploymentRequiredTagsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F71 RID: 16241 RVA: 0x000654C3 File Offset: 0x000636C3
	internal static HandleRef swigRelease(UpdateDeploymentRequiredTagsCompleteDelegateWrapper obj)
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

	// Token: 0x06003F72 RID: 16242 RVA: 0x000654FC File Offset: 0x000636FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateDeploymentRequiredTagsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F73 RID: 16243 RVA: 0x0006557C File Offset: 0x0006377C
	public UpdateDeploymentRequiredTagsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateDeploymentRequiredTagsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003F74 RID: 16244 RVA: 0x0006559D File Offset: 0x0006379D
	private void SwigDirectorConnect()
	{
		UpdateDeploymentRequiredTagsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateDeploymentRequiredTagsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateDeploymentRequiredTagsCompleteDelegateWrapper.SwigDelegateUpdateDeploymentRequiredTagsCompleteDelegateWrapper_0(UpdateDeploymentRequiredTagsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateDeploymentRequiredTagsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003F75 RID: 16245 RVA: 0x000655DC File Offset: 0x000637DC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateDeploymentRequiredTagsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003F76 RID: 16246 RVA: 0x000656A9 File Offset: 0x000638A9
	[MonoPInvokeCallback(typeof(UpdateDeploymentRequiredTagsCompleteDelegateWrapper.SwigDelegateUpdateDeploymentRequiredTagsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateDeploymentRequiredTagsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000583 RID: 1411
	private HandleRef swigCPtr;

	// Token: 0x04000584 RID: 1412
	protected static UpdateDeploymentRequiredTagsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000585 RID: 1413
	private UpdateDeploymentRequiredTagsCompleteDelegateWrapper.SwigDelegateUpdateDeploymentRequiredTagsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000586 RID: 1414
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003D9 RID: 985
	// (Invoke) Token: 0x060048E1 RID: 18657
	public delegate void SwigDelegateUpdateDeploymentRequiredTagsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
