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
	/// UVDistortionScaleData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// Default of ProcessorData.EvaluatorInput: 1 in Jupiter.<br/>
	/// </remarks>
	public interface IUVDistortionScaleData :
		IProcessorData
	{
		/// <remarks>
		/// Scale: 'Vec2' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 1.0, y: 1.0 } in Jupiter.<br/>
		/// </remarks>
		IVec2 Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
