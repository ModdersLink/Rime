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
	/// DecalRibbonEntityData, declared in Contact, Genesis, Havana, Jupiter, NFS12, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Genesis, Havana, Jupiter, NFS12, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IDecalRibbonEntityData :
		IRenderVolumeEntityData
	{
		/// <remarks>
		/// RibbonWidth: 'Float32' in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// Default: 0.3 in Contact, Havana, Tunguska, Warsaw, 0.2 in Genesis, Jupiter.<br/>
		/// </remarks>
		new float RibbonWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RibbonHeight: 'Float32' in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// Default: 0.06 in Contact, Tunguska, Warsaw, 0.02 in Genesis, Havana, Jupiter.<br/>
		/// </remarks>
		new float RibbonHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Points: 'Vec3[]' in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// Flags: none in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// </remarks>
		new IList<IVec3> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RibbonOffset: 'Float32' in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Contact, Genesis, Havana, Jupiter, Tunguska, Warsaw.<br/>
		/// </remarks>
		new float RibbonOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeShader: 'SurfaceShaderInstanceDataStruct' in Contact, Tunguska.<br/>
		/// Flags: none in Contact, Tunguska.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Contact, Tunguska.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct VolumeShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
