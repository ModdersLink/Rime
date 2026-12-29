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
	/// GrassSurfaceStaticState, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassSurfaceStaticState
	{
		/// <summary>
		/// The type of GrassSurfaceStaticState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Beyond, FC25, Madden25, Madden26, Talladega.<br/>
		/// ushort: 'UInt16' from FC26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(byte, ushort);

		/// <remarks>
		/// SurfaceData: 'GrassSurfaceData' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IGrassSurfaceData? SurfaceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionalFilterMaterials: 'CString[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<string> OptionalFilterMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlicesXZRMMeshes: 'MeshBaseAsset[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IMeshBaseAsset?> SlicesXZRMMeshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UID: 'UInt32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		uint UID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHeight: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		float DefaultHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectLayers: 'Int32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		int ObjectLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, FC25, Madden25, Madden26, Talladega, 'UInt16' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrassTransformData: 'Vec4' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in FC26.<br/>
		/// </remarks>
		IVec4 GrassTransformData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrassEntityUID: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int GrassEntityUID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreTerrain: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IgnoreTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchWidthScale: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float PatchWidthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightOverride: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float HeightOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
