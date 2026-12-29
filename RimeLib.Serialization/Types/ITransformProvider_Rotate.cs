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
	/// TransformProvider_Rotate, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ITransformProvider_Rotate :
		ITransformProvider
	{
		/// <remarks>
		/// Rotation: 'FloatProvider' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFloatProvider? Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'TransformProvider' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ITransformProvider? Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Axis: 'TransformProvider_Rotate_Axis' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		TransformProvider_Rotate_Axis Axis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Space: 'TransformProviderOperationSpace' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		TransformProviderOperationSpace Space
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
