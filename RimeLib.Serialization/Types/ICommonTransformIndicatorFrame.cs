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
	/// CommonTransformIndicatorFrame, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26.<br/>
	/// </remarks>
	public interface ICommonTransformIndicatorFrame
	{
		/// <remarks>
		/// IndicatorWorldTransform: 'LinearTransform' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC26.<br/>
		/// </remarks>
		ILinearTransform IndicatorWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: -1 in FC26.<br/>
		/// </remarks>
		int PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAll: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool EnableAll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
