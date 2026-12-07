using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000281 RID: 641
public class UpdateEnvRequiredTagsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003FC1 RID: 16321 RVA: 0x00066430 File Offset: 0x00064630
	internal UpdateEnvRequiredTagsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEnvRequiredTagsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FC2 RID: 16322 RVA: 0x0006644C File Offset: 0x0006464C
	internal static HandleRef getCPtr(UpdateEnvRequiredTagsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FC3 RID: 16323 RVA: 0x00066463 File Offset: 0x00064663
	internal static HandleRef swigRelease(UpdateEnvRequiredTagsCompleteDelegateWrapper obj)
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

	// Token: 0x06003FC4 RID: 16324 RVA: 0x0006649C File Offset: 0x0006469C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEnvRequiredTagsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003FC5 RID: 16325 RVA: 0x0006651C File Offset: 0x0006471C
	public UpdateEnvRequiredTagsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateEnvRequiredTagsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003FC6 RID: 16326 RVA: 0x0006653D File Offset: 0x0006473D
	private void SwigDirectorConnect()
	{
		UpdateEnvRequiredTagsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateEnvRequiredTagsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateEnvRequiredTagsCompleteDelegateWrapper.SwigDelegateUpdateEnvRequiredTagsCompleteDelegateWrapper_0(UpdateEnvRequiredTagsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateEnvRequiredTagsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003FC7 RID: 16327 RVA: 0x0006657C File Offset: 0x0006477C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateEnvRequiredTagsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003FC8 RID: 16328 RVA: 0x00066649 File Offset: 0x00064849
	[MonoPInvokeCallback(typeof(UpdateEnvRequiredTagsCompleteDelegateWrapper.SwigDelegateUpdateEnvRequiredTagsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateEnvRequiredTagsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000591 RID: 1425
	private HandleRef swigCPtr;

	// Token: 0x04000592 RID: 1426
	protected static UpdateEnvRequiredTagsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000593 RID: 1427
	private UpdateEnvRequiredTagsCompleteDelegateWrapper.SwigDelegateUpdateEnvRequiredTagsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000594 RID: 1428
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003DB RID: 987
	// (Invoke) Token: 0x060048E9 RID: 18665
	public delegate void SwigDelegateUpdateEnvRequiredTagsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
