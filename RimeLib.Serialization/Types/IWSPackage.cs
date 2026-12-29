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
	/// WSPackage, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWSPackage :
		IWSNodeBase
	{
		/// <summary>
		/// The type of WSPackage.Weight, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca, Kingston.<br/>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// </remarks>
		public union WeightUnion(float, ITweakableFloat);

		/// <remarks>
		/// Weight: 'Float32' in Casablanca, Kingston, 'TweakableFloat' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Kingston, { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier.<br/>
		/// </remarks>
		WeightUnion Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeatherStates: 'WSPackageMember[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IWSPackageMember> WeatherStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerWeightOverride: 'TweakableFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: -1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		ITweakableFloat ServerWeightOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightTweakableSetting: 'PackedEnumerationInt' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Item: null } in Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt WeightTweakableSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
