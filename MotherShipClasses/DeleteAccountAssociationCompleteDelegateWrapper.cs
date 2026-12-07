using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200007A RID: 122
public class DeleteAccountAssociationCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x0600060A RID: 1546 RVA: 0x00013B0E File Offset: 0x00011D0E
	internal DeleteAccountAssociationCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteAccountAssociationCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x00013B2A File Offset: 0x00011D2A
	internal static HandleRef getCPtr(DeleteAccountAssociationCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x00013B41 File Offset: 0x00011D41
	internal static HandleRef swigRelease(DeleteAccountAssociationCompleteDelegateWrapper obj)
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

	// Token: 0x0600060D RID: 1549 RVA: 0x00013B78 File Offset: 0x00011D78
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteAccountAssociationCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x00013BF8 File Offset: 0x00011DF8
	public DeleteAccountAssociationCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_DeleteAccountAssociationCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x00013C19 File Offset: 0x00011E19
	private void SwigDirectorConnect()
	{
		DeleteAccountAssociationCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", DeleteAccountAssociationCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new DeleteAccountAssociationCompleteDelegateWrapper.SwigDelegateDeleteAccountAssociationCompleteDelegateWrapper_0(DeleteAccountAssociationCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.DeleteAccountAssociationCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x00013C58 File Offset: 0x00011E58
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(DeleteAccountAssociationCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x00013D25 File Offset: 0x00011F25
	[MonoPInvokeCallback(typeof(DeleteAccountAssociationCompleteDelegateWrapper.SwigDelegateDeleteAccountAssociationCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		DeleteAccountAssociationCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400012B RID: 299
	private HandleRef swigCPtr;

	// Token: 0x0400012C RID: 300
	protected static DeleteAccountAssociationCompleteDelegateWrapper selfInstance;

	// Token: 0x0400012D RID: 301
	private DeleteAccountAssociationCompleteDelegateWrapper.SwigDelegateDeleteAccountAssociationCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400012E RID: 302
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000325 RID: 805
	// (Invoke) Token: 0x06004594 RID: 17812
	public delegate void SwigDelegateDeleteAccountAssociationCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}
