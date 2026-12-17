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

/// <summary>SpectatorViewData, in Havana, Warsaw.</summary>
public interface ISpectatorViewData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowSpectatorCameraInput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Priority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ISpectatorViewComponentData> ViewComponents { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ViewIndex { get; set; }
}
