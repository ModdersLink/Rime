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

/// <summary>InputRecorderData, in Venice, Warsaw.</summary>
public interface IInputRecorderData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AutoIncrementFileName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string FileName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string FileNamePrefix { get; set; }
}
