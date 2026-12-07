using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000077 RID: 119
public class CreateUserDataMetadataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060005E6 RID: 1510 RVA: 0x00013490 File Offset: 0x00011690
	internal CreateUserDataMetadataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateUserDataMetadataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x000134AC File Offset: 0x000116AC
	internal static HandleRef getCPtr(CreateUserDataMetadataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x000134C3 File Offset: 0x000116C3
	internal static HandleRef swigRelease(CreateUserDataMetadataCompleteDelegateWrapper obj)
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

	// Token: 0x060005E9 RID: 1513 RVA: 0x000134FC File Offset: 0x000116FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateUserDataMetadataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x0001357C File Offset: 0x0001177C
	public CreateUserDataMetadataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateUserDataMetadataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x0001359D File Offset: 0x0001179D
	private void SwigDirectorConnect()
	{
		CreateUserDataMetadataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateUserDataMetadataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateUserDataMetadataCompleteDelegateWrapper.SwigDelegateCreateUserDataMetadataCompleteDelegateWrapper_0(CreateUserDataMetadataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateUserDataMetadataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x000135DC File Offset: 0x000117DC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateUserDataMetadataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x000136A9 File Offset: 0x000118A9
	[MonoPInvokeCallback(typeof(CreateUserDataMetadataCompleteDelegateWrapper.SwigDelegateCreateUserDataMetadataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateUserDataMetadataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000125 RID: 293
	private HandleRef swigCPtr;

	// Token: 0x04000126 RID: 294
	protected static CreateUserDataMetadataCompleteDelegateWrapper selfInstance;

	// Token: 0x04000127 RID: 295
	private CreateUserDataMetadataCompleteDelegateWrapper.SwigDelegateCreateUserDataMetadataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000128 RID: 296
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000324 RID: 804
	// (Invoke) Token: 0x06004590 RID: 17808
	public delegate void SwigDelegateCreateUserDataMetadataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
