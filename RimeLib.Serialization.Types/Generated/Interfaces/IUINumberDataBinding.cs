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

/// <summary>UINumberDataBinding, in Venice, Warsaw.</summary>
public interface IUINumberDataBinding : IUIDataBinding
{
	/// <summary>In Venice, Warsaw.</summary>
	int NumValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Refresh { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IUIDataSourceInfo Value { get; set; }
}
