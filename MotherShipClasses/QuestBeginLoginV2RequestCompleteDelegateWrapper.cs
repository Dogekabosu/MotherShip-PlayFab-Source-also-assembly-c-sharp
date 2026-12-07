using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020001FA RID: 506
public class QuestBeginLoginV2RequestCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600386F RID: 14447 RVA: 0x0005249B File Offset: 0x0005069B
	internal QuestBeginLoginV2RequestCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.QuestBeginLoginV2RequestCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003870 RID: 14448 RVA: 0x000524B7 File Offset: 0x000506B7
	internal static HandleRef getCPtr(QuestBeginLoginV2RequestCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003871 RID: 14449 RVA: 0x000524CE File Offset: 0x000506CE
	internal static HandleRef swigRelease(QuestBeginLoginV2RequestCompleteDelegateWrapper obj)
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

	// Token: 0x06003872 RID: 14450 RVA: 0x00052508 File Offset: 0x00050708
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_QuestBeginLoginV2RequestCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003873 RID: 14451 RVA: 0x00052588 File Offset: 0x00050788
	public QuestBeginLoginV2RequestCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_QuestBeginLoginV2RequestCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003874 RID: 14452 RVA: 0x000525A9 File Offset: 0x000507A9
	private void SwigDirectorConnect()
	{
		QuestBeginLoginV2RequestCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", QuestBeginLoginV2RequestCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new QuestBeginLoginV2RequestCompleteDelegateWrapper.SwigDelegateQuestBeginLoginV2RequestCompleteDelegateWrapper_0(QuestBeginLoginV2RequestCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.QuestBeginLoginV2RequestCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003875 RID: 14453 RVA: 0x000525E8 File Offset: 0x000507E8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(QuestBeginLoginV2RequestCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003876 RID: 14454 RVA: 0x000526B5 File Offset: 0x000508B5
	[MonoPInvokeCallback(typeof(QuestBeginLoginV2RequestCompleteDelegateWrapper.SwigDelegateQuestBeginLoginV2RequestCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		QuestBeginLoginV2RequestCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400048F RID: 1167
	private HandleRef swigCPtr;

	// Token: 0x04000490 RID: 1168
	protected static QuestBeginLoginV2RequestCompleteDelegateWrapper selfInstance;

	// Token: 0x04000491 RID: 1169
	private QuestBeginLoginV2RequestCompleteDelegateWrapper.SwigDelegateQuestBeginLoginV2RequestCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000492 RID: 1170
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003AC RID: 940
	// (Invoke) Token: 0x06004811 RID: 18449
	public delegate void SwigDelegateQuestBeginLoginV2RequestCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
