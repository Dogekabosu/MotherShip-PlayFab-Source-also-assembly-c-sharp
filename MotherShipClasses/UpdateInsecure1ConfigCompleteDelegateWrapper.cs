using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200028C RID: 652
public class UpdateInsecure1ConfigCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600403B RID: 16443 RVA: 0x00067B38 File Offset: 0x00065D38
	internal UpdateInsecure1ConfigCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure1ConfigCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600403C RID: 16444 RVA: 0x00067B54 File Offset: 0x00065D54
	internal static HandleRef getCPtr(UpdateInsecure1ConfigCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600403D RID: 16445 RVA: 0x00067B6B File Offset: 0x00065D6B
	internal static HandleRef swigRelease(UpdateInsecure1ConfigCompleteDelegateWrapper obj)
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

	// Token: 0x0600403E RID: 16446 RVA: 0x00067BA4 File Offset: 0x00065DA4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure1ConfigCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600403F RID: 16447 RVA: 0x00067C24 File Offset: 0x00065E24
	public UpdateInsecure1ConfigCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateInsecure1ConfigCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004040 RID: 16448 RVA: 0x00067C45 File Offset: 0x00065E45
	private void SwigDirectorConnect()
	{
		UpdateInsecure1ConfigCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateInsecure1ConfigCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateInsecure1ConfigCompleteDelegateWrapper.SwigDelegateUpdateInsecure1ConfigCompleteDelegateWrapper_0(UpdateInsecure1ConfigCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateInsecure1ConfigCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004041 RID: 16449 RVA: 0x00067C84 File Offset: 0x00065E84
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateInsecure1ConfigCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004042 RID: 16450 RVA: 0x00067D51 File Offset: 0x00065F51
	[MonoPInvokeCallback(typeof(UpdateInsecure1ConfigCompleteDelegateWrapper.SwigDelegateUpdateInsecure1ConfigCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateInsecure1ConfigCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005A5 RID: 1445
	private HandleRef swigCPtr;

	// Token: 0x040005A6 RID: 1446
	protected static UpdateInsecure1ConfigCompleteDelegateWrapper selfInstance;

	// Token: 0x040005A7 RID: 1447
	private UpdateInsecure1ConfigCompleteDelegateWrapper.SwigDelegateUpdateInsecure1ConfigCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005A8 RID: 1448
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003DE RID: 990
	// (Invoke) Token: 0x060048F5 RID: 18677
	public delegate void SwigDelegateUpdateInsecure1ConfigCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
