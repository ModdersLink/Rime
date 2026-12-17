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

/// <summary>ProceduralAwarenessComponentBinding, in Warsaw.</summary>
public interface IProceduralAwarenessComponentBinding : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	IAntRef DoRandomBlendOut { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef NewTargetChosen { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef StrengthScale { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef TargetOverride { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef UseTargetOverride { get; set; }
}
