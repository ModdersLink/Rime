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

/// <summary>PointLightEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPointLightEntityData : ILocalLightEntityData
{
	float TranslucencyAmbient { get; set; }
	float TranslucencyDistortion { get; set; }
	float TranslucencyScale { get; set; }
	float Width { get; set; }
}
