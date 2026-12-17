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

/// <summary>UICurrentCommanderWidgetData, in Havana, Warsaw.</summary>
public interface IUICurrentCommanderWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	string ApplyForEnemyCommanderElementName { get; set; }
	/// <summary>In Havana.</summary>
	string ApplyForEnemyCommanderSID { get; set; }
	/// <summary>In Havana.</summary>
	string CommanderEmblemElementName { get; set; }
	/// <summary>In Havana.</summary>
	string EnemyCommanderEmblemElementName { get; set; }
	/// <summary>In Havana.</summary>
	string NoRatingLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string RatingLayerName { get; set; }
	/// <summary>In Havana.</summary>
	string RatingPendingLayerName { get; set; }
}
