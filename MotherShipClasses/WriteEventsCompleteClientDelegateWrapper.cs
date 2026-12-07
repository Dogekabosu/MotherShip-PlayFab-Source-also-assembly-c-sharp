using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002CF RID: 719
public class WriteEventsCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004429 RID: 17449 RVA: 0x00072B4C File Offset: 0x00070D4C
	internal WriteEventsCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.WriteEventsCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600442A RID: 17450 RVA: 0x00072B68 File Offset: 0x00070D68
	internal static HandleRef getCPtr(WriteEventsCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600442B RID: 17451 RVA: 0x00072B7F File Offset: 0x00070D7F
	internal static HandleRef swigRelease(WriteEventsCompleteClientDelegateWrapper obj)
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

	// Token: 0x0600442C RID: 17452 RVA: 0x00072BB8 File Offset: 0x00070DB8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_WriteEventsCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600442D RID: 17453 RVA: 0x00072C38 File Offset: 0x00070E38
	public WriteEventsCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_WriteEventsCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600442E RID: 17454 RVA: 0x00072C59 File Offset: 0x00070E59
	private void SwigDirectorConnect()
	{
		WriteEventsCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", WriteEventsCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new WriteEventsCompleteClientDelegateWrapper.SwigDelegateWriteEventsCompleteClientDelegateWrapper_0(WriteEventsCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.WriteEventsCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600442F RID: 17455 RVA: 0x00072C98 File Offset: 0x00070E98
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(WriteEventsCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004430 RID: 17456 RVA: 0x00072D65 File Offset: 0x00070F65
	[MonoPInvokeCallback(typeof(WriteEventsCompleteClientDelegateWrapper.SwigDelegateWriteEventsCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		WriteEventsCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000628 RID: 1576
	private HandleRef swigCPtr;

	// Token: 0x04000629 RID: 1577
	protected static WriteEventsCompleteClientDelegateWrapper selfInstance;

	// Token: 0x0400062A RID: 1578
	private WriteEventsCompleteClientDelegateWrapper.SwigDelegateWriteEventsCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400062B RID: 1579
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003F8 RID: 1016
	// (Invoke) Token: 0x0600496B RID: 18795
	public delegate void SwigDelegateWriteEventsCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
