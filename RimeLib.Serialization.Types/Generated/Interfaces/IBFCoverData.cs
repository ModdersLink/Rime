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

/// <summary>BFCoverData, in Havana, Warsaw.</summary>
public interface IBFCoverData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 DirectionAndExtra1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 PosAndExtra0 { get; set; }
}
