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
	/// DefPlayCallAdjustment, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden26.<br/>
	/// </remarks>
	public interface IDefPlayCallAdjustment
	{
		/// <remarks>
		/// Filters: 'DefPlayFilters' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: { PlayType: -1, FrontType: 0, FormClass: -1, QBScrambleStop: false, OptionStop: false } in Madden26.<br/>
		/// </remarks>
		IDefPlayFilters Filters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightOverride: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 100 in Madden26.<br/>
		/// </remarks>
		int WeightOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Chance: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 100 in Madden26.<br/>
		/// </remarks>
		int Chance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideFilter: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool OverrideFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
