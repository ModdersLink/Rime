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
	/// PamNamedChallengeStatsData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IPamNamedChallengeStatsData
	{
		/// <remarks>
		/// Main: 'PamStat' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { Code: "", StatUpdateMethod: 0, PropertyType: 0, DefaultValue: 0 } in Pamplona.<br/>
		/// </remarks>
		IPamStat Main
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalStars: 'PamStat' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { Code: "", StatUpdateMethod: 0, PropertyType: 0, DefaultValue: 0 } in Pamplona.<br/>
		/// </remarks>
		IPamStat TotalStars
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalStats: 'PamStat[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamStat> AdditionalStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasStars: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool HasStars
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainStatHigherIsBetter: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool MainStatHigherIsBetter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
