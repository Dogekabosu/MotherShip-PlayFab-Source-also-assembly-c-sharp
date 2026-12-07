using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000209 RID: 521
public class RequestJoinGameSessionCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600391A RID: 14618 RVA: 0x000544E7 File Offset: 0x000526E7
	internal RequestJoinGameSessionCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RequestJoinGameSessionCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600391B RID: 14619 RVA: 0x00054503 File Offset: 0x00052703
	internal static HandleRef getCPtr(RequestJoinGameSessionCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600391C RID: 14620 RVA: 0x0005451A File Offset: 0x0005271A
	internal static HandleRef swigRelease(RequestJoinGameSessionCompleteClientDelegateWrapper obj)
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

	// Token: 0x0600391D RID: 14621 RVA: 0x00054554 File Offset: 0x00052754
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RequestJoinGameSessionCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600391E RID: 14622 RVA: 0x000545D4 File Offset: 0x000527D4
	public RequestJoinGameSessionCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_RequestJoinGameSessionCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600391F RID: 14623 RVA: 0x000545F5 File Offset: 0x000527F5
	private void SwigDirectorConnect()
	{
		RequestJoinGameSessionCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RequestJoinGameSessionCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RequestJoinGameSessionCompleteClientDelegateWrapper.SwigDelegateRequestJoinGameSessionCompleteClientDelegateWrapper_0(RequestJoinGameSessionCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RequestJoinGameSessionCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003920 RID: 14624 RVA: 0x00054634 File Offset: 0x00052834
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RequestJoinGameSessionCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003921 RID: 14625 RVA: 0x00054701 File Offset: 0x00052901
	[MonoPInvokeCallback(typeof(RequestJoinGameSessionCompleteClientDelegateWrapper.SwigDelegateRequestJoinGameSessionCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RequestJoinGameSessionCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004AD RID: 1197
	private HandleRef swigCPtr;

	// Token: 0x040004AE RID: 1198
	protected static RequestJoinGameSessionCompleteClientDelegateWrapper selfInstance;

	// Token: 0x040004AF RID: 1199
	private RequestJoinGameSessionCompleteClientDelegateWrapper.SwigDelegateRequestJoinGameSessionCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004B0 RID: 1200
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B1 RID: 945
	// (Invoke) Token: 0x06004825 RID: 18469
	public delegate void SwigDelegateRequestJoinGameSessionCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
