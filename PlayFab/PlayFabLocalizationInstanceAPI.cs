using System;
using System.Collections.Generic;
using PlayFab.Internal;
using PlayFab.LocalizationModels;
using PlayFab.SharedModels;

namespace PlayFab
{
	// Token: 0x02000032 RID: 50
	public class PlayFabLocalizationInstanceAPI : IPlayFabInstanceApi
	{
		// Token: 0x06000340 RID: 832 RVA: 0x00015889 File Offset: 0x00013A89
		public PlayFabLocalizationInstanceAPI(PlayFabAuthenticationContext context)
		{
			if (context == null)
			{
				throw new PlayFabException(PlayFabExceptionCode.AuthContextRequired, "Context cannot be null, create a PlayFabAuthenticationContext for each player in advance, or call <PlayFabClientInstanceAPI>.GetAuthenticationContext()");
			}
			this.authenticationContext = context;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000158A7 File Offset: 0x00013AA7
		public PlayFabLocalizationInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context)
		{
			if (context == null)
			{
				throw new PlayFabException(PlayFabExceptionCode.AuthContextRequired, "Context cannot be null, create a PlayFabAuthenticationContext for each player in advance, or call <PlayFabClientInstanceAPI>.GetAuthenticationContext()");
			}
			this.apiSettings = settings;
			this.authenticationContext = context;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000158CC File Offset: 0x00013ACC
		public bool IsEntityLoggedIn()
		{
			return this.authenticationContext != null && this.authenticationContext.IsEntityLoggedIn();
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000158E3 File Offset: 0x00013AE3
		public void ForgetAllCredentials()
		{
			if (this.authenticationContext != null)
			{
				this.authenticationContext.ForgetAllCredentials();
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000158F8 File Offset: 0x00013AF8
		public void GetLanguageList(GetLanguageListRequest request, Action<GetLanguageListResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
		{
			PlayFabAuthenticationContext playFabAuthenticationContext = ((request == null) ? null : request.AuthenticationContext) ?? this.authenticationContext;
			PlayFabApiSettings playFabApiSettings = this.apiSettings ?? PlayFabSettings.staticSettings;
			if (!playFabAuthenticationContext.IsEntityLoggedIn())
			{
				throw new PlayFabException(PlayFabExceptionCode.NotLoggedIn, "Must be logged in to call this method");
			}
			PlayFabHttp.MakeApiCall<GetLanguageListResponse>("/Locale/GetLanguageList", request, AuthType.EntityToken, resultCallback, errorCallback, customData, extraHeaders, playFabAuthenticationContext, playFabApiSettings, this);
		}

		// Token: 0x04000175 RID: 373
		public readonly PlayFabApiSettings apiSettings;

		// Token: 0x04000176 RID: 374
		public readonly PlayFabAuthenticationContext authenticationContext;
	}
}
