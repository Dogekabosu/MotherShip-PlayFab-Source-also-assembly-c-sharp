using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000044 RID: 68
public class CreateEnvironmentCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000391 RID: 913 RVA: 0x0000C4AC File Offset: 0x0000A6AC
	internal CreateEnvironmentCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEnvironmentCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000392 RID: 914 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
	internal static HandleRef getCPtr(CreateEnvironmentCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0000C4DF File Offset: 0x0000A6DF
	internal static HandleRef swigRelease(CreateEnvironmentCompleteDelegateWrapper obj)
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

	// Token: 0x06000394 RID: 916 RVA: 0x0000C518 File Offset: 0x0000A718
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEnvironmentCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000395 RID: 917 RVA: 0x0000C598 File Offset: 0x0000A798
	public CreateEnvironmentCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateEnvironmentCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000396 RID: 918 RVA: 0x0000C5B9 File Offset: 0x0000A7B9
	private void SwigDirectorConnect()
	{
		CreateEnvironmentCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateEnvironmentCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateEnvironmentCompleteDelegateWrapper.SwigDelegateCreateEnvironmentCompleteDelegateWrapper_0(CreateEnvironmentCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateEnvironmentCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000397 RID: 919 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateEnvironmentCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000398 RID: 920 RVA: 0x0000C6C5 File Offset: 0x0000A8C5
	[MonoPInvokeCallback(typeof(CreateEnvironmentCompleteDelegateWrapper.SwigDelegateCreateEnvironmentCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateEnvironmentCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400009A RID: 154
	private HandleRef swigCPtr;

	// Token: 0x0400009B RID: 155
	protected static CreateEnvironmentCompleteDelegateWrapper selfInstance;

	// Token: 0x0400009C RID: 156
	private CreateEnvironmentCompleteDelegateWrapper.SwigDelegateCreateEnvironmentCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400009D RID: 157
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000311 RID: 785
	// (Invoke) Token: 0x06004544 RID: 17732
	public delegate void SwigDelegateCreateEnvironmentCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
