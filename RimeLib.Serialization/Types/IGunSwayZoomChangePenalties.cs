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
	/// GunSwayZoomChangePenalties, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IGunSwayZoomChangePenalties
	{
		/// <remarks>
		/// ToZoom: 'GunSwayStanceChangePenalty' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IGunSwayStanceChangePenalty ToZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FromZoom: 'GunSwayStanceChangePenalty' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IGunSwayStanceChangePenalty FromZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayZoomChangePenaltiesAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayZoomChangePenaltiesAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
