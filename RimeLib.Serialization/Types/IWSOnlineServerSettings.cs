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
	/// WSOnlineServerSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IWSOnlineServerSettings :
		ISystemSettings
	{
		/// <remarks>
		/// EndOfRoundMatchmakingType: 'EndOfRoundMatchmakingConfig' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 2 in Incom, Walrus.<br/>
		/// </remarks>
		EndOfRoundMatchmakingConfig EndOfRoundMatchmakingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FBLayerPlayerConnectivityTimeout: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 25.0 in Incom, 180.0 in Walrus.<br/>
		/// </remarks>
		float FBLayerPlayerConnectivityTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedMaintenanceTimeout: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1800.0 in Incom.<br/>
		/// </remarks>
		float ForcedMaintenanceTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseMatchMakingWhenLeavingLobby: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool CloseMatchMakingWhenLeavingLobby
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
