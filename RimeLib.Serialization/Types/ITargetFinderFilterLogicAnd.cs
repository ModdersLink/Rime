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
	/// TargetFinderFilterLogicAnd, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ITargetFinderFilterLogicAnd :
		ITargetFinderFilter
	{
		/// <remarks>
		/// Filters: 'TargetFinderFilter[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ITargetFinderFilter?> Filters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
