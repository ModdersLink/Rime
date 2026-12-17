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

/// <summary>SlotRange, in Havana, Warsaw.</summary>
public interface ISlotRange : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int Max { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Min { get; set; }
}
