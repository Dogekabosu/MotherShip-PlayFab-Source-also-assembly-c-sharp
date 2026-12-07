using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000067 RID: 103
public class CreateSharedGroupCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600053F RID: 1343 RVA: 0x000114C4 File Offset: 0x0000F6C4
	internal CreateSharedGroupCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateSharedGroupCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x000114E0 File Offset: 0x0000F6E0
	internal static HandleRef getCPtr(CreateSharedGroupCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x000114F7 File Offset: 0x0000F6F7
	internal static HandleRef swigRelease(CreateSharedGroupCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000542 RID: 1346 RVA: 0x00011530 File Offset: 0x0000F730
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateSharedGroupCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x000115B0 File Offset: 0x0000F7B0
	public CreateSharedGroupCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateSharedGroupCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000544 RID: 1348 RVA: 0x000115D1 File Offset: 0x0000F7D1
	private void SwigDirectorConnect()
	{
		CreateSharedGroupCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateSharedGroupCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateSharedGroupCompleteServerDelegateWrapper.SwigDelegateCreateSharedGroupCompleteServerDelegateWrapper_0(CreateSharedGroupCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateSharedGroupCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x00011610 File Offset: 0x0000F810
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateSharedGroupCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x000116DD File Offset: 0x0000F8DD
	[MonoPInvokeCallback(typeof(CreateSharedGroupCompleteServerDelegateWrapper.SwigDelegateCreateSharedGroupCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateSharedGroupCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000106 RID: 262
	private HandleRef swigCPtr;

	// Token: 0x04000107 RID: 263
	protected static CreateSharedGroupCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000108 RID: 264
	private CreateSharedGroupCompleteServerDelegateWrapper.SwigDelegateCreateSharedGroupCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000109 RID: 265
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200031F RID: 799
	// (Invoke) Token: 0x0600457C RID: 17788
	public delegate void SwigDelegateCreateSharedGroupCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
