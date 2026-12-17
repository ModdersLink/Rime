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

/// <summary>StaticModelToBreakableParts, in Warsaw.</summary>
public interface IStaticModelToBreakableParts : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint BreakablePartCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint BreakablePartStartIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	uint StaticModelIndex { get; set; }
}
