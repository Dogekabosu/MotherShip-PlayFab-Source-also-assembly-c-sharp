using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200003C RID: 60
public class CreateDeploymentCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000341 RID: 833 RVA: 0x0000B567 File Offset: 0x00009767
	internal CreateDeploymentCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateDeploymentCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0000B583 File Offset: 0x00009783
	internal static HandleRef getCPtr(CreateDeploymentCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0000B59A File Offset: 0x0000979A
	internal static HandleRef swigRelease(CreateDeploymentCompleteDelegateWrapper obj)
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

	// Token: 0x06000344 RID: 836 RVA: 0x0000B5D4 File Offset: 0x000097D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateDeploymentCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0000B654 File Offset: 0x00009854
	public CreateDeploymentCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateDeploymentCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000346 RID: 838 RVA: 0x0000B675 File Offset: 0x00009875
	private void SwigDirectorConnect()
	{
		CreateDeploymentCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateDeploymentCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateDeploymentCompleteDelegateWrapper.SwigDelegateCreateDeploymentCompleteDelegateWrapper_0(CreateDeploymentCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateDeploymentCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0000B6B4 File Offset: 0x000098B4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateDeploymentCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000348 RID: 840 RVA: 0x0000B781 File Offset: 0x00009981
	[MonoPInvokeCallback(typeof(CreateDeploymentCompleteDelegateWrapper.SwigDelegateCreateDeploymentCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateDeploymentCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400008C RID: 140
	private HandleRef swigCPtr;

	// Token: 0x0400008D RID: 141
	protected static CreateDeploymentCompleteDelegateWrapper selfInstance;

	// Token: 0x0400008E RID: 142
	private CreateDeploymentCompleteDelegateWrapper.SwigDelegateCreateDeploymentCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400008F RID: 143
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200030F RID: 783
	// (Invoke) Token: 0x0600453C RID: 17724
	public delegate void SwigDelegateCreateDeploymentCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
