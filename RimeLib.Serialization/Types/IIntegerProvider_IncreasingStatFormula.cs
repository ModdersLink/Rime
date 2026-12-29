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
	/// IntegerProvider_IncreasingStatFormula, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IIntegerProvider_IncreasingStatFormula :
		IIntegerProvider
	{
		/// <remarks>
		/// BaseStat: 'BWBaseStat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWBaseStat? BaseStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierStat: 'BWAggregatedStat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWAggregatedStat? ModifierStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalModifiers: 'FloatProvider[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IFloatProvider?> AdditionalModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionalSource: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? OptionalSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundUp: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool RoundUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
