///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>OnlineConfiguration, in Venice.</summary>
public interface IOnlineConfiguration : IAsset
{
	/// <summary>In Venice.</summary>
	BackendType Backend { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IChatSettings> Chat { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IOnlineProviderAsset> Provider { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IRichPresenceData> RichPresence { get; set; }
}
