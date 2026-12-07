using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000290 RID: 656
public class UpdateInsecure2ConfigCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004060 RID: 16480 RVA: 0x00068288 File Offset: 0x00066488
	internal UpdateInsecure2ConfigCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure2ConfigCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004061 RID: 16481 RVA: 0x000682A4 File Offset: 0x000664A4
	internal static HandleRef getCPtr(UpdateInsecure2ConfigCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004062 RID: 16482 RVA: 0x000682BB File Offset: 0x000664BB
	internal static HandleRef swigRelease(UpdateInsecure2ConfigCompleteDelegateWrapper obj)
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

	// Token: 0x06004063 RID: 16483 RVA: 0x000682F4 File Offset: 0x000664F4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure2ConfigCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004064 RID: 16484 RVA: 0x00068374 File Offset: 0x00066574
	public UpdateInsecure2ConfigCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateInsecure2ConfigCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004065 RID: 16485 RVA: 0x00068395 File Offset: 0x00066595
	private void SwigDirectorConnect()
	{
		UpdateInsecure2ConfigCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateInsecure2ConfigCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateInsecure2ConfigCompleteDelegateWrapper.SwigDelegateUpdateInsecure2ConfigCompleteDelegateWrapper_0(UpdateInsecure2ConfigCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateInsecure2ConfigCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004066 RID: 16486 RVA: 0x000683D4 File Offset: 0x000665D4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateInsecure2ConfigCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004067 RID: 16487 RVA: 0x000684A1 File Offset: 0x000666A1
	[MonoPInvokeCallback(typeof(UpdateInsecure2ConfigCompleteDelegateWrapper.SwigDelegateUpdateInsecure2ConfigCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateInsecure2ConfigCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005AC RID: 1452
	private HandleRef swigCPtr;

	// Token: 0x040005AD RID: 1453
	protected static UpdateInsecure2ConfigCompleteDelegateWrapper selfInstance;

	// Token: 0x040005AE RID: 1454
	private UpdateInsecure2ConfigCompleteDelegateWrapper.SwigDelegateUpdateInsecure2ConfigCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005AF RID: 1455
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003DF RID: 991
	// (Invoke) Token: 0x060048F9 RID: 18681
	public delegate void SwigDelegateUpdateInsecure2ConfigCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
