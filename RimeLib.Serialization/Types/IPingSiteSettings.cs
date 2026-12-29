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
	/// PingSiteSettings, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW2, ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IPingSiteSettings
	{
		/// <remarks>
		/// GoodPingThreshold: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 50 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int GoodPingThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OkayPingThreshold: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 100 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int OkayPingThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PingSiteNamePairs: 'PingSiteNamePair[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IPingSiteNamePair> PingSiteNamePairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
