using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000066 RID: 102
public class CreateSharedGroupCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000536 RID: 1334 RVA: 0x00011240 File Offset: 0x0000F440
	internal CreateSharedGroupCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateSharedGroupCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x0001125C File Offset: 0x0000F45C
	internal static HandleRef getCPtr(CreateSharedGroupCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x00011273 File Offset: 0x0000F473
	internal static HandleRef swigRelease(CreateSharedGroupCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000539 RID: 1337 RVA: 0x000112AC File Offset: 0x0000F4AC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateSharedGroupCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x0001132C File Offset: 0x0000F52C
	public CreateSharedGroupCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateSharedGroupCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x0001134D File Offset: 0x0000F54D
	private void SwigDirectorConnect()
	{
		CreateSharedGroupCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateSharedGroupCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateSharedGroupCompleteClientDelegateWrapper.SwigDelegateCreateSharedGroupCompleteClientDelegateWrapper_0(CreateSharedGroupCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateSharedGroupCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x0001138C File Offset: 0x0000F58C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateSharedGroupCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x00011459 File Offset: 0x0000F659
	[MonoPInvokeCallback(typeof(CreateSharedGroupCompleteClientDelegateWrapper.SwigDelegateCreateSharedGroupCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateSharedGroupCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000102 RID: 258
	private HandleRef swigCPtr;

	// Token: 0x04000103 RID: 259
	protected static CreateSharedGroupCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000104 RID: 260
	private CreateSharedGroupCompleteClientDelegateWrapper.SwigDelegateCreateSharedGroupCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000105 RID: 261
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200031E RID: 798
	// (Invoke) Token: 0x06004578 RID: 17784
	public delegate void SwigDelegateCreateSharedGroupCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
