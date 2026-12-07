using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002D0 RID: 720
public class WriteEventsCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004432 RID: 17458 RVA: 0x00072DD0 File Offset: 0x00070FD0
	internal WriteEventsCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.WriteEventsCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004433 RID: 17459 RVA: 0x00072DEC File Offset: 0x00070FEC
	internal static HandleRef getCPtr(WriteEventsCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004434 RID: 17460 RVA: 0x00072E03 File Offset: 0x00071003
	internal static HandleRef swigRelease(WriteEventsCompleteServerDelegateWrapper obj)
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

	// Token: 0x06004435 RID: 17461 RVA: 0x00072E3C File Offset: 0x0007103C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_WriteEventsCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004436 RID: 17462 RVA: 0x00072EBC File Offset: 0x000710BC
	public WriteEventsCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_WriteEventsCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004437 RID: 17463 RVA: 0x00072EDD File Offset: 0x000710DD
	private void SwigDirectorConnect()
	{
		WriteEventsCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", WriteEventsCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new WriteEventsCompleteServerDelegateWrapper.SwigDelegateWriteEventsCompleteServerDelegateWrapper_0(WriteEventsCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.WriteEventsCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004438 RID: 17464 RVA: 0x00072F1C File Offset: 0x0007111C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(WriteEventsCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004439 RID: 17465 RVA: 0x00072FE9 File Offset: 0x000711E9
	[MonoPInvokeCallback(typeof(WriteEventsCompleteServerDelegateWrapper.SwigDelegateWriteEventsCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		WriteEventsCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400062C RID: 1580
	private HandleRef swigCPtr;

	// Token: 0x0400062D RID: 1581
	protected static WriteEventsCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400062E RID: 1582
	private WriteEventsCompleteServerDelegateWrapper.SwigDelegateWriteEventsCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400062F RID: 1583
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003F9 RID: 1017
	// (Invoke) Token: 0x0600496F RID: 18799
	public delegate void SwigDelegateWriteEventsCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
