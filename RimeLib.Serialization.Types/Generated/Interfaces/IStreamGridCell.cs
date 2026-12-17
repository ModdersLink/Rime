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

/// <summary>StreamGridCell, in Venice.</summary>
public interface IStreamGridCell : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	CtrRef<IReferenceObjectData> ReferenceData { get; set; }
	/// <summary>In Venice.</summary>
	int X { get; set; }
	/// <summary>In Venice.</summary>
	int Z { get; set; }
}
