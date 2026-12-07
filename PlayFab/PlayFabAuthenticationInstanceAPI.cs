using System;
using System.Collections.Generic;
using PlayFab.AuthenticationModels;
using PlayFab.Internal;
using PlayFab.SharedModels;

namespace PlayFab
{
	// Token: 0x02000022 RID: 34
	public class PlayFabAuthenticationInstanceAPI : IPlayFabInstanceApi
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0000B409 File Offset: 0x00009609
		public PlayFabAuthenticationInstanceAPI()
		{
			this.authenticationContext = new PlayFabAuthenticationContext();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000B41C File Offset: 0x0000961C
		public PlayFabAuthenticationInstanceAPI(PlayFabApiSettings settings)
		{
			this.apiSettings = settings;
			this.authenticationContext = new PlayFabAuthenticationContext();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000B436 File Offset: 0x00009636
		public PlayFabAuthenticationInstanceAPI(PlayFabAuthenticationContext context)
		{
			this.authenticationContext = (context ?? new PlayFabAuthenticationContext());
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000B44E File Offset: 0x0000964E
		public PlayFabAuthenticationInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context)
		{
			this.apiSettings = settings;
			this.authenticationContext = (context ?? new PlayFabAuthenticationContext());
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000B46D File Offset: 0x0000966D
		public bool IsEntityLoggedIn()
		{
			return this.authenticationContext != null && this.authenticationContext.IsEntityLoggedIn();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000B484 File Offset: 0x00009684
		public void ForgetAllCredentials()
		{
			if (this.authenticationContext != null)
			{
				this.authenticationContext.ForgetAllCredentials();
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000B49C File Offset: 0x0000969C
		public void GetEntityToken(GetEntityTokenRequest request, Action<GetEntityTokenResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
		{
			PlayFabAuthenticationContext playFabAuthenticationContext = ((request == null) ? null : request.AuthenticationContext) ?? this.authenticationContext;
			PlayFabApiSettings playFabApiSettings = this.apiSettings ?? PlayFabSettings.staticSettings;
			AuthType authType = AuthType.None;
			if (playFabAuthenticationContext.IsClientLoggedIn())
			{
				authType = AuthType.LoginSession;
			}
			if (playFabAuthenticationContext.IsEntityLoggedIn())
			{
				authType = AuthType.EntityToken;
			}
			PlayFabHttp.MakeApiCall<GetEntityTokenResponse>("/Authentication/GetEntityToken", request, authType, resultCallback, errorCallback, customData, extraHeaders, playFabAuthenticationContext, playFabApiSettings, this);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000B4FC File Offset: 0x000096FC
		public void ValidateEntityToken(ValidateEntityTokenRequest request, Action<ValidateEntityTokenResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
		{
			PlayFabAuthenticationContext playFabAuthenticationContext = ((request == null) ? null : request.AuthenticationContext) ?? this.authenticationContext;
			PlayFabApiSettings playFabApiSettings = this.apiSettings ?? PlayFabSettings.staticSettings;
			if (!playFabAuthenticationContext.IsEntityLoggedIn())
			{
				throw new PlayFabException(PlayFabExceptionCode.NotLoggedIn, "Must be logged in to call this method");
			}
			PlayFabHttp.MakeApiCall<ValidateEntityTokenResponse>("/Authentication/ValidateEntityToken", request, AuthType.EntityToken, resultCallback, errorCallback, customData, extraHeaders, playFabAuthenticationContext, playFabApiSettings, this);
		}

		// Token: 0x04000165 RID: 357
		public readonly PlayFabApiSettings apiSettings;

		// Token: 0x04000166 RID: 358
		public readonly PlayFabAuthenticationContext authenticationContext;
	}
}
