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
	/// CraniumRandomizationFilterConfig, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25.<br/>
	/// </remarks>
	public interface ICraniumRandomizationFilterConfig
	{
		/// <remarks>
		/// Filters: 'CraniumRandomizationFilter[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<ICraniumRandomizationFilter> Filters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationType: 'CraniumRandomizationType' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 1 in FC25.<br/>
		/// </remarks>
		CraniumRandomizationType RandomizationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
