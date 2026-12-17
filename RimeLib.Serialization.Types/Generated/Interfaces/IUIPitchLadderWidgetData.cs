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

/// <summary>UIPitchLadderWidgetData, in Havana, Warsaw.</summary>
public interface IUIPitchLadderWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	string AboveZeroTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string BelowZeroTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LineSpacingDegrees { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LineSpacingPixels { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LinesRotationFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MultiLine { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NumbersOffsetXPixels { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NumbersOffsetYPixels { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int OffsetXHorizontalLines { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int OffsetYHorizontalNegative { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int OffsetYHorizontalZeroAbove { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SideLexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseLeftSide { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseRightSide { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseVelocityVector { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VelocityVectorScaleX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VelocityVectorScaleY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string VelocityVectorTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VirtualHorizon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Width { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ZeroTexture { get; set; }
}
