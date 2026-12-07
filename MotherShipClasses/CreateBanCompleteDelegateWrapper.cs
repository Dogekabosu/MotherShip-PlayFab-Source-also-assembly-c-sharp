using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200003A RID: 58
public class CreateBanCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000322 RID: 802 RVA: 0x0000B014 File Offset: 0x00009214
	internal CreateBanCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateBanCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000323 RID: 803 RVA: 0x0000B030 File Offset: 0x00009230
	internal static HandleRef getCPtr(CreateBanCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000324 RID: 804 RVA: 0x0000B047 File Offset: 0x00009247
	internal static HandleRef swigRelease(CreateBanCompleteDelegateWrapper obj)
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

	// Token: 0x06000325 RID: 805 RVA: 0x0000B080 File Offset: 0x00009280
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateBanCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000326 RID: 806 RVA: 0x0000B100 File Offset: 0x00009300
	public CreateBanCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateBanCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000327 RID: 807 RVA: 0x0000B121 File Offset: 0x00009321
	private void SwigDirectorConnect()
	{
		CreateBanCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateBanCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateBanCompleteDelegateWrapper.SwigDelegateCreateBanCompleteDelegateWrapper_0(CreateBanCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateBanCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000328 RID: 808 RVA: 0x0000B160 File Offset: 0x00009360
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateBanCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000329 RID: 809 RVA: 0x0000B22D File Offset: 0x0000942D
	[MonoPInvokeCallback(typeof(CreateBanCompleteDelegateWrapper.SwigDelegateCreateBanCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateBanCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000087 RID: 135
	private HandleRef swigCPtr;

	// Token: 0x04000088 RID: 136
	protected static CreateBanCompleteDelegateWrapper selfInstance;

	// Token: 0x04000089 RID: 137
	private CreateBanCompleteDelegateWrapper.SwigDelegateCreateBanCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400008A RID: 138
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200030E RID: 782
	// (Invoke) Token: 0x06004538 RID: 17720
	public delegate void SwigDelegateCreateBanCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
