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

/// <summary>EntityRecordingData, in Venice.</summary>
public interface IEntityRecordingData : IDataContainer
{
	/// <summary>In Venice.</summary>
	RefArray<IPropertyRecordingData> Data { get; set; }
	/// <summary>In Venice.</summary>
	GUID EntityGuid { get; set; }
}
