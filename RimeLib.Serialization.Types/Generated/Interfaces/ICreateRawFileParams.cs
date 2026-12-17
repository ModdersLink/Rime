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

/// <summary>CreateRawFileParams, in Venice.</summary>
public interface ICreateRawFileParams : IDataContainer
{
	/// <summary>In Venice.</summary>
	string AssetName { get; set; }
	/// <summary>In Venice.</summary>
	bool CreateResource { get; set; }
	/// <summary>In Venice.</summary>
	string SourceFile { get; set; }
}
