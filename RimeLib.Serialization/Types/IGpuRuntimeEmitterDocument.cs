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
	/// GpuRuntimeEmitterDocument, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IGpuRuntimeEmitterDocument :
		IGpuEmitterDocument
	{
		/// <remarks>
		/// TemplateData: 'GpuEmitterTemplateData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IGpuEmitterTemplateData? TemplateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuffByPipeline: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float StuffByPipeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
