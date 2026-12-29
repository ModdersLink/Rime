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
	/// VRCharacterCinebitRotationInputStrategyData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IVRCharacterCinebitRotationInputStrategyData :
		ICinebitRotationInputStrategyData
	{
		/// <remarks>
		/// Yaw: 'VRCharacterCinebitRotationInputStrategyAxisData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Input: null, Minimum: 0.0, Maximum: 0.0 } in Incom.<br/>
		/// </remarks>
		IVRCharacterCinebitRotationInputStrategyAxisData Yaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementSize: 'VRCharacterCinebitRotationInputStrategyMovementSizeData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { MovementSizeIncrements: null } in Incom.<br/>
		/// </remarks>
		IVRCharacterCinebitRotationInputStrategyMovementSizeData MovementSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackInputStrategy: 'CinebitRotationInputStrategyData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitRotationInputStrategyData? FallbackInputStrategy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
