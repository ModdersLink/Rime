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
	/// SenseVisionData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISenseVisionData :
		ISenseData
	{
		/// <remarks>
		/// ForceGroundLKPUpdateDuration: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float ForceGroundLKPUpdateDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseTransformAdjustment: 'TransformProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITransformProvider? SenseTransformAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
