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

/// <summary>ZiplineBinding, in Havana.</summary>
public interface IZiplineBinding : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IAntRef OnZipLine { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ZiplineCatch { get; set; }
}
