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

/// <summary>SoundPatchPublicNode, in Venice, Warsaw.</summary>
public interface ISoundPatchPublicNode : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	uint Id { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAudioGraphNodeData> Node { get; set; }
}
