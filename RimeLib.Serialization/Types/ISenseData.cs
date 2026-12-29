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
	/// SenseData, declared in Beyond, Contact, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISenseData :
		IDataContainerPolicyAsset,
		IDataContainer
	{
		/// <summary>
		/// The type of SenseData.SenseStartPositionAdjustment, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISensingPositionAdjustement?: 'SensingPositionAdjustement' from Beyond, Morrison.<br/>
		/// IVector3Provider?: 'Vector3Provider' from Glacier.<br/>
		/// </remarks>
		public union SenseStartPositionAdjustmentUnion(ISensingPositionAdjustement?, IVector3Provider?);

		/// <remarks>
		/// ParametersOverrides: 'SenseParametersOverride[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<ISenseParametersOverride?> ParametersOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseStartPositionAdjustment: 'SensingPositionAdjustement' in Beyond, Morrison, 'Vector3Provider' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		SenseStartPositionAdjustmentUnion SenseStartPositionAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultParameters: 'SenseParametersData' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ISenseParametersData? DefaultParameters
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
		/// QueryCost: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		float QueryCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateDelay: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		float UpdateDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x72e32eff: '_type_0x6db5ae6d' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x6db5ae6d? _field_0x72e32eff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1d750697: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		bool _field_0x1d750697
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
