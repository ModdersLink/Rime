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
	/// ActivityAward, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IActivityAward
	{
		/// <remarks>
		/// AwardStat: 'StatsCategoryBaseData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStatsCategoryBaseData? AwardStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Activity: 'ActivityDefinition' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IActivityDefinition? Activity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivityFilter: 'ActivityAttribute' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Key: "", Value: "" } in Contact.<br/>
		/// </remarks>
		IActivityAttribute ActivityFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
