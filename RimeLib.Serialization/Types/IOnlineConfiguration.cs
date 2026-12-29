///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// OnlineConfiguration, declared in Contact, MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IOnlineConfiguration :
		IAsset
	{
		/// <summary>
		/// The type of OnlineConfiguration.Provider, which differs between games.
		/// </summary>
		/// <remarks>
		/// IOnlineProviderAsset?: 'OnlineProviderAsset' from Contact, Venice.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ProviderUnion(IOnlineProviderAsset?, IDataContainer?);

		/// <summary>
		/// The type of OnlineConfiguration.RichPresence, which differs between games.
		/// </summary>
		/// <remarks>
		/// IOnlineRichPresenceData?: 'OnlineRichPresenceData' from Contact.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IRichPresenceData?: 'RichPresenceData' from NFS12, Venice.<br/>
		/// </remarks>
		public union RichPresenceUnion(IOnlineRichPresenceData?, IDataContainer?, IRichPresenceData?);

		/// <summary>
		/// The type of OnlineConfiguration.Chat, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IChatSettings?: 'ChatSettings' from Venice.<br/>
		/// </remarks>
		public union ChatUnion(IDataContainer?, IChatSettings?);

		/// <remarks>
		/// Backend: 'BackendType' in Contact, MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Contact, NFS12, Venice.<br/>
		/// </remarks>
		BackendType Backend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Provider: 'OnlineProviderAsset' in Contact, Venice, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, MOHW, Venice.<br/>
		/// </remarks>
		ProviderUnion Provider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RichPresence: 'OnlineRichPresenceData' in Contact, 'DataContainer' in MOHW, 'RichPresenceData' in NFS12, Venice.<br/>
		/// Flags: none in Contact, MOHW, NFS12, Venice.<br/>
		/// </remarks>
		RichPresenceUnion RichPresence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platforms: 'OnlinePlatformConfiguration[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IOnlinePlatformConfiguration> Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmailPrefix: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string EmailPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersonaPrefix: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string PersonaPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFallback: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool UseFallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Chat: 'DataContainer' in MOHW, 'ChatSettings' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		ChatUnion Chat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
