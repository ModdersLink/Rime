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

/// <summary>VoiceOverStructureConnection, in Venice, Warsaw.</summary>
public interface IVoiceOverStructureConnection : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IVoiceOverRelationshipInput> TargetInput { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IVoiceOverStructureNode> TargetNode { get; set; }
}
