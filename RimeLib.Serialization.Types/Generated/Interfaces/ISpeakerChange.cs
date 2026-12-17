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

/// <summary>SpeakerChange, in Warsaw.</summary>
public interface ISpeakerChange : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string OnlineId { get; set; }
	/// <summary>In Warsaw.</summary>
	string SpeakerId { get; set; }
	/// <summary>In Warsaw.</summary>
	int Status { get; set; }
}
