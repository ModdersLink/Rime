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

/// <summary>XdpStatCodeData, in Warsaw.</summary>
public interface IXdpStatCodeData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string StorageCode { get; set; }
	/// <summary>In Warsaw.</summary>
	string XdpCode { get; set; }
}
