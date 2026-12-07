using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200020B RID: 523
public class RevokeBanCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600392A RID: 14634 RVA: 0x000548B3 File Offset: 0x00052AB3
	internal RevokeBanCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RevokeBanCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600392B RID: 14635 RVA: 0x000548CF File Offset: 0x00052ACF
	internal static HandleRef getCPtr(RevokeBanCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600392C RID: 14636 RVA: 0x000548E6 File Offset: 0x00052AE6
	internal static HandleRef swigRelease(RevokeBanCompleteDelegateWrapper obj)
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

	// Token: 0x0600392D RID: 14637 RVA: 0x00054920 File Offset: 0x00052B20
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RevokeBanCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600392E RID: 14638 RVA: 0x000549A0 File Offset: 0x00052BA0
	public RevokeBanCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_RevokeBanCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600392F RID: 14639 RVA: 0x000549C1 File Offset: 0x00052BC1
	private void SwigDirectorConnect()
	{
		RevokeBanCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RevokeBanCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RevokeBanCompleteDelegateWrapper.SwigDelegateRevokeBanCompleteDelegateWrapper_0(RevokeBanCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RevokeBanCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003930 RID: 14640 RVA: 0x00054A00 File Offset: 0x00052C00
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RevokeBanCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003931 RID: 14641 RVA: 0x00054ACD File Offset: 0x00052CCD
	[MonoPInvokeCallback(typeof(RevokeBanCompleteDelegateWrapper.SwigDelegateRevokeBanCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RevokeBanCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004B2 RID: 1202
	private HandleRef swigCPtr;

	// Token: 0x040004B3 RID: 1203
	protected static RevokeBanCompleteDelegateWrapper selfInstance;

	// Token: 0x040004B4 RID: 1204
	private RevokeBanCompleteDelegateWrapper.SwigDelegateRevokeBanCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004B5 RID: 1205
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B2 RID: 946
	// (Invoke) Token: 0x06004829 RID: 18473
	public delegate void SwigDelegateRevokeBanCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
