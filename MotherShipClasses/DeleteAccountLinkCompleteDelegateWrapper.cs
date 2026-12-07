using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200007D RID: 125
public class DeleteAccountLinkCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000628 RID: 1576 RVA: 0x000140EC File Offset: 0x000122EC
	internal DeleteAccountLinkCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteAccountLinkCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x00014108 File Offset: 0x00012308
	internal static HandleRef getCPtr(DeleteAccountLinkCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x0001411F File Offset: 0x0001231F
	internal static HandleRef swigRelease(DeleteAccountLinkCompleteDelegateWrapper obj)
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

	// Token: 0x0600062B RID: 1579 RVA: 0x00014158 File Offset: 0x00012358
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteAccountLinkCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x000141D8 File Offset: 0x000123D8
	public DeleteAccountLinkCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteAccountLinkCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x000141F9 File Offset: 0x000123F9
	private void SwigDirectorConnect()
	{
		DeleteAccountLinkCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteAccountLinkCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteAccountLinkCompleteDelegateWrapper.SwigDelegateDeleteAccountLinkCompleteDelegateWrapper_0(DeleteAccountLinkCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteAccountLinkCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x00014238 File Offset: 0x00012438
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteAccountLinkCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x00014305 File Offset: 0x00012505
	[MonoPInvokeCallback(typeof(DeleteAccountLinkCompleteDelegateWrapper.SwigDelegateDeleteAccountLinkCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteAccountLinkCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000131 RID: 305
	private HandleRef swigCPtr;

	// Token: 0x04000132 RID: 306
	protected static DeleteAccountLinkCompleteDelegateWrapper selfInstance;

	// Token: 0x04000133 RID: 307
	private DeleteAccountLinkCompleteDelegateWrapper.SwigDelegateDeleteAccountLinkCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000134 RID: 308
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000326 RID: 806
	// (Invoke) Token: 0x06004598 RID: 17816
	public delegate void SwigDelegateDeleteAccountLinkCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
