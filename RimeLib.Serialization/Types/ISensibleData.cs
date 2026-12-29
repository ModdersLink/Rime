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
	/// SensibleData, declared in Beyond, Contact, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISensibleData :
		IDataContainerPolicyAsset,
		IDataContainer
	{
		/// <summary>
		/// The type of SensibleData.AdjustedPositionProvider, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISensingPositionAdjustement?: 'SensingPositionAdjustement' from Beyond, Morrison.<br/>
		/// IVector3Provider?: 'Vector3Provider' from Glacier.<br/>
		/// </remarks>
		public union AdjustedPositionProviderUnion(ISensingPositionAdjustement?, IVector3Provider?);

		/// <remarks>
		/// AdjustedPositionProvider: 'SensingPositionAdjustement' in Beyond, Morrison, 'Vector3Provider' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		AdjustedPositionProviderUnion AdjustedPositionProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseType: 'SenseType' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// </remarks>
		SenseType SenseType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumDistanceMultiplier: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// </remarks>
		float MaximumDistanceMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
