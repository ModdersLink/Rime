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

/// <summary>InputRecorderTrackData, in Venice, Warsaw.</summary>
public interface IInputRecorderTrackData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	int InputAction { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IFloatPropertyTrackData> PropertyTrack { get; set; }
}
