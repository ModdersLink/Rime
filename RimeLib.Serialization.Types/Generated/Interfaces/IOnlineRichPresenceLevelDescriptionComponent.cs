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

/// <summary>OnlineRichPresenceLevelDescriptionComponent, in Havana, Warsaw.</summary>
public interface IOnlineRichPresenceLevelDescriptionComponent : ILevelDescriptionComponent
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IRichPresenceContextSetting> ContextValues { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IRichPresencePresenceString> PresenceMode { get; set; }
}
