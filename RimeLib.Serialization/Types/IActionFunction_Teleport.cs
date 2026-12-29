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
	/// ActionFunction_Teleport, declared in Beyond, Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IActionFunction_Teleport :
		IActionFunctionEvent
	{
		/// <summary>
		/// The type of ActionFunction_Teleport.Transform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformProvider?: 'TransformProvider' from Beyond.<br/>
		/// IActionFunctionTransformProvider: 'ActionFunctionTransformProvider' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union TransformUnion(ITransformProvider?, IActionFunctionTransformProvider);

		/// <remarks>
		/// Transform: 'TransformProvider' in Beyond, 'ActionFunctionTransformProvider' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { FixedValue: { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } }, ExpressionValue: null } in Dingo, { FixedValue: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ExpressionValue: null } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		TransformUnion Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
