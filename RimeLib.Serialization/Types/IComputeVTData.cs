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
	/// ComputeVTData, declared in Beyond, Excalibur, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IComputeVTData
	{
		/// <remarks>
		/// Output: 'ComputeVTShaderDependencies' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { TextureSetId: 0, Writes: 0, Reads: 0, OpaqueReads: 0, TransparentWrites: 0, CullingMode: 0 } in Beyond, Excalibur, Kingston, { Writes: 0, TextureSetId: 0, OpaqueReads: 0, TransparentWrites: 0, Reads: 0, CullingMode: 0 } in Morrison.<br/>
		/// </remarks>
		IComputeVTShaderDependencies Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderKeys: 'UInt64[]' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IList<ulong> ShaderKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layers: 'ComputeVTShaderDependencies[]' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IList<IComputeVTShaderDependencies> Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceShaderWithHolesRootName: 'CString' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: "" in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		string SurfaceShaderWithHolesRootName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceShaderRootName: 'CString' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: "" in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		string SurfaceShaderRootName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceShaderRootName: 'CString' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: "" in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		string SourceShaderRootName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderLayerMasks: 'UInt64[]' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IList<ulong> ShaderLayerMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerCount: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint LayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerResultCount: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint LayerResultCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicMaskEnable: 'Boolean' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		bool DynamicMaskEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x66e14502: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x66e14502
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
