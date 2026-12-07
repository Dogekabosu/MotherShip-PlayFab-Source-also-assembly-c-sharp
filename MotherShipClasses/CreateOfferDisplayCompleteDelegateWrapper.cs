using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000050 RID: 80
public class CreateOfferDisplayCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600043F RID: 1087 RVA: 0x0000E2D5 File Offset: 0x0000C4D5
	internal CreateOfferDisplayCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateOfferDisplayCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x0000E2F1 File Offset: 0x0000C4F1
	internal static HandleRef getCPtr(CreateOfferDisplayCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x0000E308 File Offset: 0x0000C508
	internal static HandleRef swigRelease(CreateOfferDisplayCompleteDelegateWrapper obj)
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

	// Token: 0x06000442 RID: 1090 RVA: 0x0000E340 File Offset: 0x0000C540
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateOfferDisplayCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x0000E3C0 File Offset: 0x0000C5C0
	public CreateOfferDisplayCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateOfferDisplayCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x0000E3E1 File Offset: 0x0000C5E1
	private void SwigDirectorConnect()
	{
		CreateOfferDisplayCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateOfferDisplayCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateOfferDisplayCompleteDelegateWrapper.SwigDelegateCreateOfferDisplayCompleteDelegateWrapper_0(CreateOfferDisplayCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateOfferDisplayCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x0000E420 File Offset: 0x0000C620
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateOfferDisplayCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x0000E4ED File Offset: 0x0000C6ED
	[MonoPInvokeCallback(typeof(CreateOfferDisplayCompleteDelegateWrapper.SwigDelegateCreateOfferDisplayCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateOfferDisplayCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000CC RID: 204
	private HandleRef swigCPtr;

	// Token: 0x040000CD RID: 205
	protected static CreateOfferDisplayCompleteDelegateWrapper selfInstance;

	// Token: 0x040000CE RID: 206
	private CreateOfferDisplayCompleteDelegateWrapper.SwigDelegateCreateOfferDisplayCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000CF RID: 207
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000315 RID: 789
	// (Invoke) Token: 0x06004554 RID: 17748
	public delegate void SwigDelegateCreateOfferDisplayCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
