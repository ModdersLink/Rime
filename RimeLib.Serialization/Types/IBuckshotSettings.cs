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
	/// BuckshotSettings, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBuckshotSettings :
		IDataContainer
	{
		/// <summary>
		/// The type of BuckshotSettings.MultiShotSpread, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPelletSpreadBase?: 'PelletSpreadBase' from Beyond.<br/>
		/// IDylanPelletSpreadBase?: 'DylanPelletSpreadBase' from Morrison.<br/>
		/// </remarks>
		public union MultiShotSpreadUnion(IPelletSpreadBase?, IDylanPelletSpreadBase?);

		/// <remarks>
		/// FullChargeSpreadScale: 'StatFloat' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 1.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IStatFloat FullChargeSpreadScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartChargeSpreadScale: 'StatFloat' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 1.0 } in Beyond, Morrison.<br/>
		/// </remarks>
		IStatFloat StartChargeSpreadScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinChargedShotPellets: 'StatInt' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Formula: null, DefaultValue: 1 } in Beyond, Morrison.<br/>
		/// </remarks>
		IStatInt MinChargedShotPellets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumPellets: 'StatInt' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Formula: null, DefaultValue: -1 } in Beyond, { Formula: null, DefaultValue: 6 } in Morrison.<br/>
		/// </remarks>
		IStatInt NumPellets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialProjectile: 'BWProjectileBlueprint' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWProjectileBlueprint? SpecialProjectile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiShotSpread: 'PelletSpreadBase' in Beyond, 'DylanPelletSpreadBase' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		MultiShotSpreadUnion MultiShotSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpecialProjectileFromPellet: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: -1 in Beyond.<br/>
		/// </remarks>
		int UseSpecialProjectileFromPellet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PelletSpreadModulatedByCharge: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool PelletSpreadModulatedByCharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PelletCountModulatedByCharge: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool PelletCountModulatedByCharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
