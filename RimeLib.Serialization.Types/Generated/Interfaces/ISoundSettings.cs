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

/// <summary>SoundSettings, in Havana, Venice, Warsaw.</summary>
public interface ISoundSettings : ISystemSettings
{
	string AudioSystemUri { get; set; }
	bool Enable { get; set; }
	string VOCommon { get; set; }
	string VOEnglish { get; set; }
	string VOFrench { get; set; }
	string VOGerman { get; set; }
	string VOItalian { get; set; }
	string VOSpanish { get; set; }
}
