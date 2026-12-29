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
	/// CombatPositionLeapEvaluationScoreData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICombatPositionLeapEvaluationScoreData :
		ICombatPositionBooleanScoreData
	{
		/// <remarks>
		/// MinDistFromNavMeshForZeroGIntercept: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? MinDistFromNavMeshForZeroGIntercept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeapVariantParams: 'LeapVariantParams' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ILeapVariantParams? LeapVariantParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvaluateLeapTo: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool EvaluateLeapTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
