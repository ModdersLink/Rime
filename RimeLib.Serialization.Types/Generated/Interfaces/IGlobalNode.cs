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

/// <summary>GlobalNode, in Venice, Warsaw.</summary>
public interface IGlobalNode : IUINodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IUINodePort> Outputs { get; set; }
}
