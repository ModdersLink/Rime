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

/// <summary>BreakablePartToStaticEntityPart, in Warsaw.</summary>
public interface IBreakablePartToStaticEntityPart : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint BreakablePartIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	uint StaticModelPartIndex { get; set; }
}
