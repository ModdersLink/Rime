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
	/// ModifyStaminaInfo, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IModifyStaminaInfo :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// StaminaCurveTime: 'DylanDynamicFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Provider: null, DefaultValue: 7.0 } in Morrison.<br/>
		/// </remarks>
		IDylanDynamicFloat StaminaCurveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaminaUsageCurve: 'Vec3[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IVec3> StaminaUsageCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stamina: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? Stamina
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaminaRatePerSecond: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? StaminaRatePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaminaEvaluation: 'EvaluationType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		EvaluationType StaminaEvaluation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
