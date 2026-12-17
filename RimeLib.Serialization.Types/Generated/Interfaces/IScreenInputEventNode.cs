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

/// <summary>ScreenInputEventNode, in Warsaw.</summary>
public interface IScreenInputEventNode : IUINodeData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IUINodePort> In { get; set; }
}
