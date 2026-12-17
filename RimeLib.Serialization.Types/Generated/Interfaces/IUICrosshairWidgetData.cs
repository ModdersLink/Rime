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

/// <summary>UICrosshairWidgetData, in Havana, Warsaw.</summary>
public interface IUICrosshairWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	string DashId { get; set; }
	/// <summary>In Warsaw.</summary>
	string DotId { get; set; }
	/// <summary>In Warsaw.</summary>
	string DuckbillId { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceAlwaysShowCrosshair { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 GrenadeDrawCenter { get; set; }
	/// <summary>In Warsaw.</summary>
	string GrenadeId { get; set; }
	/// <summary>In Warsaw.</summary>
	string ShotgunId { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> TextureIds { get; set; }
}
