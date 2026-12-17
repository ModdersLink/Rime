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

/// <summary>TargetCameraData, in Havana, Venice, Warsaw.</summary>
public interface ITargetCameraData : ICameraData
{
	IHudData Hud { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUIPartData> UIParts { get; set; }
}
