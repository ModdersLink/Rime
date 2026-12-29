///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SpawnConstraint_TotalSpawnTagLimit, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ISpawnConstraint_TotalSpawnTagLimit :
		ISpawnConstraintBase
	{
		/// <remarks>
		/// TotalTagLimits: 'SpawnTagLimit[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ISpawnTagLimit> TotalTagLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
