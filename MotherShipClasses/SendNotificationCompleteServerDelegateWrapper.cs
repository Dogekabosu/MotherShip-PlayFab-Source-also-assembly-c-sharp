using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000213 RID: 531
public class SendNotificationCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600397E RID: 14718 RVA: 0x000559DF File Offset: 0x00053BDF
	internal SendNotificationCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SendNotificationCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600397F RID: 14719 RVA: 0x000559FB File Offset: 0x00053BFB
	internal static HandleRef getCPtr(SendNotificationCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003980 RID: 14720 RVA: 0x00055A12 File Offset: 0x00053C12
	internal static HandleRef swigRelease(SendNotificationCompleteServerDelegateWrapper obj)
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

	// Token: 0x06003981 RID: 14721 RVA: 0x00055A4C File Offset: 0x00053C4C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SendNotificationCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003982 RID: 14722 RVA: 0x00055ACC File Offset: 0x00053CCC
	public SendNotificationCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_SendNotificationCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003983 RID: 14723 RVA: 0x00055AED File Offset: 0x00053CED
	private void SwigDirectorConnect()
	{
		SendNotificationCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", SendNotificationCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new SendNotificationCompleteServerDelegateWrapper.SwigDelegateSendNotificationCompleteServerDelegateWrapper_0(SendNotificationCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.SendNotificationCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003984 RID: 14724 RVA: 0x00055B2C File Offset: 0x00053D2C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(SendNotificationCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003985 RID: 14725 RVA: 0x00055BF9 File Offset: 0x00053DF9
	[MonoPInvokeCallback(typeof(SendNotificationCompleteServerDelegateWrapper.SwigDelegateSendNotificationCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		SendNotificationCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004C7 RID: 1223
	private HandleRef swigCPtr;

	// Token: 0x040004C8 RID: 1224
	protected static SendNotificationCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040004C9 RID: 1225
	private SendNotificationCompleteServerDelegateWrapper.SwigDelegateSendNotificationCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004CA RID: 1226
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B6 RID: 950
	// (Invoke) Token: 0x06004839 RID: 18489
	public delegate void SwigDelegateSendNotificationCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
