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
	/// EulaTextProviderEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IEulaTextProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// PrivacyPolicies: 'EulaData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IEulaData> PrivacyPolicies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionMappings: 'EulaRegionMapping[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IEulaRegionMapping> RegionMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserAgreements: 'EulaData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IEulaData> UserAgreements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextSource: 'EulaTextSource' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 2 in Excalibur, Roboto.<br/>
		/// </remarks>
		EulaTextSource TextSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
