using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200006B RID: 107
public class CreateTitleCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000560 RID: 1376 RVA: 0x00011B81 File Offset: 0x0000FD81
	internal CreateTitleCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTitleCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x00011B9D File Offset: 0x0000FD9D
	internal static HandleRef getCPtr(CreateTitleCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x00011BB4 File Offset: 0x0000FDB4
	internal static HandleRef swigRelease(CreateTitleCompleteDelegateWrapper obj)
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

	// Token: 0x06000563 RID: 1379 RVA: 0x00011BEC File Offset: 0x0000FDEC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTitleCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00011C6C File Offset: 0x0000FE6C
	public CreateTitleCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateTitleCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x00011C8D File Offset: 0x0000FE8D
	private void SwigDirectorConnect()
	{
		CreateTitleCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateTitleCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateTitleCompleteDelegateWrapper.SwigDelegateCreateTitleCompleteDelegateWrapper_0(CreateTitleCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateTitleCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x00011CCC File Offset: 0x0000FECC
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateTitleCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00011D99 File Offset: 0x0000FF99
	[MonoPInvokeCallback(typeof(CreateTitleCompleteDelegateWrapper.SwigDelegateCreateTitleCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateTitleCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400010D RID: 269
	private HandleRef swigCPtr;

	// Token: 0x0400010E RID: 270
	protected static CreateTitleCompleteDelegateWrapper selfInstance;

	// Token: 0x0400010F RID: 271
	private CreateTitleCompleteDelegateWrapper.SwigDelegateCreateTitleCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000110 RID: 272
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000320 RID: 800
	// (Invoke) Token: 0x06004580 RID: 17792
	public delegate void SwigDelegateCreateTitleCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
