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
	/// BWCSMAction_SetLinearTransformCameraVariable, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetLinearTransformCameraVariable :
		IBWCSMAction
	{
		/// <remarks>
		/// Value: 'TransformProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITransformProvider? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variable: 'CameraLinearTransformAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICameraLinearTransformAsset? Variable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerId: 'LocalPlayerId' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		LocalPlayerId LocalPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContinuousUpdateInterval: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1.0 in Morrison.<br/>
		/// </remarks>
		float ContinuousUpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
