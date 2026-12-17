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

/// <summary>ConditionalVisualUnlock, in Havana.</summary>
public interface IConditionalVisualUnlock : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ConditionalUnlock { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> VisualUnlock { get; set; }
}
