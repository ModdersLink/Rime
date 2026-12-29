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
	/// TransformProvider_GetLeviathanThrustImpactDirectionTransform, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ITransformProvider_GetLeviathanThrustImpactDirectionTransform :
		ITransformProvider_GetBossStraightImpactDirection
	{
		/// <remarks>
		/// ArenaCenterReferenceTransform: 'TransformProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITransformProvider? ArenaCenterReferenceTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToSendTowardsCenter: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? DistanceToSendTowardsCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
