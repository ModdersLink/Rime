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
	/// RibbonVolumeTemplateData, declared in Contact, Excalibur, Genesis, Havana, Jupiter, NFS12, Roboto, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Excalibur, Genesis, Havana, Jupiter, NFS12, Roboto, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IRibbonVolumeTemplateData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// Shader: 'SurfaceShaderBaseAsset' in Contact, Excalibur, Genesis, Havana, Jupiter, NFS12, Roboto, Tunguska, Warsaw.<br/>
		/// Flags: none in Contact, Excalibur, Genesis, Havana, Jupiter, NFS12, Roboto, Tunguska, Warsaw.<br/>
		/// </remarks>
		ISurfaceShaderBaseAsset? Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeShader: 'SurfaceShaderBaseAsset' in Contact, Tunguska.<br/>
		/// Flags: none in Contact, Tunguska.<br/>
		/// </remarks>
		ISurfaceShaderBaseAsset? VolumeShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectedTrailDistance: 'Float32' in Contact, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Tunguska.<br/>
		/// Default: 40.0 in Contact, Tunguska.<br/>
		/// </remarks>
		float ProjectedTrailDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RibbonMappingLength: 'Float32' in Contact, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Tunguska.<br/>
		/// Default: 8.0 in Contact, Tunguska.<br/>
		/// </remarks>
		float RibbonMappingLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RibbonSegmentDelta: 'Float32' in Contact, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Tunguska.<br/>
		/// Default: 0.5 in Contact, Tunguska.<br/>
		/// </remarks>
		float RibbonSegmentDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeInLength: 'Float32' in Contact, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Tunguska.<br/>
		/// Default: 0.5 in Contact, Tunguska.<br/>
		/// </remarks>
		float FadeInLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
