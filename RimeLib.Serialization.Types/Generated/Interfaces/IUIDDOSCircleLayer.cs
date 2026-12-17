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

/// <summary>UIDDOSCircleLayer, in Havana.</summary>
public interface IUIDDOSCircleLayer : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IUIDDOSDistortionParams DistortionParams { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LineStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIDDOSMask Mask { get; set; }
}
