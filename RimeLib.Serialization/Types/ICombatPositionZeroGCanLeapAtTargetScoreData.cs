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
	/// CombatPositionZeroGCanLeapAtTargetScoreData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICombatPositionZeroGCanLeapAtTargetScoreData :
		ICombatPositionBooleanScoreData
	{
		/// <remarks>
		/// DisableZeroGAimInnacuracy: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? DisableZeroGAimInnacuracy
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
		/// TargetAimPosOverride: 'Vector3Provider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVector3Provider? TargetAimPosOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistFromNavMeshForZeroGIntercept: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? MinDistFromNavMeshForZeroGIntercept
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
