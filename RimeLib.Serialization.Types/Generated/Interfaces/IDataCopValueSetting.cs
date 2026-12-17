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

/// <summary>DataCopValueSetting, in Venice.</summary>
public interface IDataCopValueSetting : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	int DataKey { get; set; }
	/// <summary>In Venice.</summary>
	int FrameSpacing { get; set; }
	/// <summary>In Venice.</summary>
	int Offset { get; set; }
}
