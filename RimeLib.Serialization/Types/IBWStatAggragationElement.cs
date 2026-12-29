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
	/// BWStatAggragationElement, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IBWStatAggragationElement
	{
		/// <remarks>
		/// StatLookup: 'BWAggregatedStatLookup' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { StatReference: null, AggregatedStatKey: "" } in Contact.<br/>
		/// </remarks>
		IBWAggregatedStatLookup StatLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatValue: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? StatValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
