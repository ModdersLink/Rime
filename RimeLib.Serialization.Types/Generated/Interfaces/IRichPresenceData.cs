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

/// <summary>RichPresenceData, in Havana, Venice, Warsaw.</summary>
public interface IRichPresenceData : IAsset
{
	RefArray<IRichPresenceContext> Contexts { get; set; }
	CtrRef<IRichPresencePresenceString> DefaultMode { get; set; }
	CtrRef<IRichPresencePresenceString> InactiveMode { get; set; }
	RefArray<IRichPresencePresenceString> PresenceModes { get; set; }
	List<IRichPresenceProperty> Properties { get; set; }
}
