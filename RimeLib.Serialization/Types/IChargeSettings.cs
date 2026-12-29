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
	/// ChargeSettings, declared in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IChargeSettings :
		IDataContainer
	{
		/// <remarks>
		/// MoveSettings: 'MoveSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IMoveSettings? MoveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeCoverQuery: 'CoverQueryData' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICoverQueryData? ChargeCoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedToChargeDistance: 'Float32' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 40.0 in Havana, 20.0 in Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AllowedToChargeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LostVisibilityTimeout: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 10.0 in Havana.<br/>
		/// </remarks>
		float LostVisibilityTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCoverTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 10.0 in Havana.<br/>
		/// </remarks>
		float MinCoverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
