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
	/// CoverDamageMultiplierAsset, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICoverDamageMultiplierAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ShouldTestInCoverCondition: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? ShouldTestInCoverCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InCoverDamageMultipliers: 'InCoverDamageMultiplier[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IInCoverDamageMultiplier?> InCoverDamageMultipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InCoverMinimumDistanceToDamage: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float InCoverMinimumDistanceToDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutCoverDamageMultiplier: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? OutCoverDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
