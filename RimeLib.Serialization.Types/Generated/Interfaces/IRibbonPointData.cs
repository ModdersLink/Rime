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

/// <summary>RibbonPointData, in Venice, Warsaw.</summary>
public interface IRibbonPointData : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float Left { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Right { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 UserMaskLeft { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 UserMaskRight { get; set; }
}
